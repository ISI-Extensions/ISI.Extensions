#region Copyright & License
/*
Copyright (c) 2026, Integrated Solutions, Inc.
All rights reserved.

Redistribution and use in source and binary forms, with or without modification, are permitted provided that the following conditions are met:

		* Redistributions of source code must retain the above copyright notice, this list of conditions and the following disclaimer.
		* Redistributions in binary form must reproduce the above copyright notice, this list of conditions and the following disclaimer in the documentation and/or other materials provided with the distribution.
		* Neither the name of the Integrated Solutions, Inc. nor the names of its contributors may be used to endorse or promote products derived from this software without specific prior written permission.

THIS SOFTWARE IS PROVIDED BY THE COPYRIGHT HOLDERS AND CONTRIBUTORS "AS IS" AND ANY EXPRESS OR IMPLIED WARRANTIES, INCLUDING, BUT NOT LIMITED TO, THE IMPLIED WARRANTIES OF MERCHANTABILITY AND FITNESS FOR A PARTICULAR PURPOSE ARE DISCLAIMED. IN NO EVENT SHALL THE COPYRIGHT OWNER OR CONTRIBUTORS BE LIABLE FOR ANY DIRECT, INDIRECT, INCIDENTAL, SPECIAL, EXEMPLARY, OR CONSEQUENTIAL DAMAGES (INCLUDING, BUT NOT LIMITED TO, PROCUREMENT OF SUBSTITUTE GOODS OR SERVICES; LOSS OF USE, DATA, OR PROFITS; OR BUSINESS INTERRUPTION) HOWEVER CAUSED AND ON ANY THEORY OF LIABILITY, WHETHER IN CONTRACT, STRICT LIABILITY, OR TORT (INCLUDING NEGLIGENCE OR OTHERWISE) ARISING IN ANY WAY OUT OF THE USE OF THIS SOFTWARE, EVEN IF ADVISED OF THE POSSIBILITY OF SUCH DAMAGE.
*/
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using ISI.Extensions.Extensions;
using ISI.Extensions.PostgreSQL.Extensions;
using ISI.Extensions.Repository.Extensions;
using ISI.Extensions.Repository.PostgreSQL.Extensions;
using Microsoft.Extensions.Configuration;

namespace ISI.Extensions.Repository.PostgreSQL
{
	public abstract partial class RecordManager<TRecord>
	{
		public override void CreateTable(CreateTableMode createTableMode = CreateTableMode.ErrorIfExists)
		{
			using (var connection = GetSqlConnection())
			{
				CreateTable(connection, createTableMode, false);
			}
		}

		public virtual void CreateTable(Npgsql.NpgsqlConnection connection, CreateTableMode createTableMode = CreateTableMode.ErrorIfExists)
		{
			CreateTable(connection, createTableMode, false);
		}

		internal class HasLocalClusteringIndexRecord
		{
			[ISI.Extensions.Repository.PrimaryKey, ISI.Extensions.Repository.Identity]
			[ISI.Extensions.Repository.RecordProperty(ColumnName = "LocalClusteringIndexId")]
			public int LocalClusteringIndexId { get; set; }
		}

		private IRecordDescription<TRecord> GetRecordDescription()
		{
			var recordDescription = RecordDescription.GetRecordDescription<TRecord>();

			if (recordDescription.HasLocalClusteringIndex)
			{
				var recordDescriptionIndexes = recordDescription.Indexes.ToList();
				var recordDescriptionPropertyDescriptions = recordDescription.PropertyDescriptions.ToList();

				System.Attribute[] GetAttributes(IRecordPropertyDescription recordPropertyDescription, bool includePrimaryKeyAttribute = true)
				{
					var attributes = new List<System.Attribute>();
					if (recordPropertyDescription.DataMemberAttribute != null)
					{
						attributes.Add(recordPropertyDescription.DataMemberAttribute);
					}
					if (recordPropertyDescription.RecordPropertyAttribute != null)
					{
						attributes.Add(recordPropertyDescription.RecordPropertyAttribute);
					}
					if (includePrimaryKeyAttribute && (recordPropertyDescription.PrimaryKeyAttribute != null))
					{
						attributes.Add(recordPropertyDescription.PrimaryKeyAttribute);
					}
					if (recordPropertyDescription.RepositoryAssignedValueAttribute != null)
					{
						attributes.Add(recordPropertyDescription.RepositoryAssignedValueAttribute);
					}

					return attributes.ToNullCheckedArray(NullCheckCollectionResult.Empty);
				}

				if (recordDescription.PrimaryKeyPropertyDescriptions.NullCheckedAny())
				{
					var recordIndexColumns = new ISI.Extensions.Repository.RecordIndexColumnCollection<TRecord>();

					foreach (var primaryKeyPropertyDescription in recordDescription.PrimaryKeyPropertyDescriptions.OrderBy(propertyDescription => propertyDescription.PrimaryKeyAttribute.Order).Cast<IRecordPropertyDescription>())
					{
						recordIndexColumns.Add(new()
						{
							RecordPropertyDescription = new RecordPropertyDescription<TRecord>(primaryKeyPropertyDescription.PropertyInfo, GetAttributes(primaryKeyPropertyDescription), primaryKeyPropertyDescription.CanBeSerialized),
							AscendingOrder = true,
						});
					}

					recordDescriptionIndexes.Insert(0, new()
					{
						Columns = recordIndexColumns.ToNullCheckedArray(NullCheckCollectionResult.Empty),
						Name = "PrimaryKeyIndex",
						Unique = true,
					});

					for (var propertyDescriptionIndex = 0; propertyDescriptionIndex < recordDescriptionPropertyDescriptions.Count; propertyDescriptionIndex++)
					{
						var recordDescriptionPropertyDescription = recordDescriptionPropertyDescriptions[propertyDescriptionIndex];

						if (recordDescriptionPropertyDescription.PrimaryKeyAttribute != null)
						{
							recordDescriptionPropertyDescriptions[propertyDescriptionIndex] = new RecordPropertyDescription<TRecord>(recordDescriptionPropertyDescription.PropertyInfo, GetAttributes(recordDescriptionPropertyDescription, false), recordDescriptionPropertyDescription.CanBeSerialized);
						}
					}
				}

				var localClusteringIndexIdPropertyDescription = RecordDescription.GetRecordDescription<HasLocalClusteringIndexRecord>().PropertyDescriptions.FirstOrDefault() as IRecordPropertyDescription;
				recordDescriptionPropertyDescriptions.Insert(0, new RecordPropertyDescription<TRecord>(localClusteringIndexIdPropertyDescription.PropertyInfo, GetAttributes(localClusteringIndexIdPropertyDescription), localClusteringIndexIdPropertyDescription.CanBeSerialized));

				recordDescription = new RecordDescription<TRecord>(recordDescription.Schema, recordDescription.TableName, recordDescription.HasLocalClusteringIndex, recordDescriptionPropertyDescriptions.ToNullCheckedArray(NullCheckCollectionResult.Empty), recordDescriptionIndexes.ToNullCheckedArray(NullCheckCollectionResult.Empty));
			}

			return recordDescription;
		}

		public virtual void CreateTable(Npgsql.NpgsqlConnection connection, CreateTableMode createTableMode, bool hasArchiveTable, DateTime? snapShotDateTimeUtc = null)
		{
			snapShotDateTimeUtc ??= DateTimeStamper.CurrentDateTimeUtc();

			var sql = new StringBuilder();

			sql.Clear();
			sql.Append("SELECT COUNT(1) FROM pg_tables WHERE schemaname = @SchemaName AND tablename = @TableName\n");
			var tableExists = connection.ExecuteScalarAsync<int>(sql.ToString(), [
				new KeyValuePair<string, object>("SchemaName", Schema),
				new KeyValuePair<string, object>("TableName", TableName)
			]).GetAwaiter().GetResult() != 0;

			var recordDescription = GetRecordDescription();

			var tableName = FormatTableName(TableName, null, false);
			var shortSnapShotTableName = $"{TableName}_{snapShotDateTimeUtc.Value.Formatted(DateTimeExtensions.DateTimeFormat.DateTimeSortable).Replace(".", "_")}";
			var snapShotTableName = FormatTableName(shortSnapShotTableName, null, false);

			var primaryKeyName = $"\"pk_{TableName}\"";
			var snapShotPrimaryKeyName = $"\"pk_{TableName}_{snapShotDateTimeUtc.Value.Formatted(DateTimeExtensions.DateTimeFormat.DateTimeSortable).Replace(".", "_")}\"";

			if (!recordDescription.PrimaryKeyPropertyDescriptions.NullCheckedAny())
			{
				primaryKeyName = null;
				snapShotPrimaryKeyName = null;
			}
			else
			{
				var primaryKeyColumnsWithPrimaryKeyAttributes = recordDescription.PrimaryKeyPropertyDescriptions.Where(column => column.PrimaryKeyAttribute != null).ToArray();
				if (primaryKeyColumnsWithPrimaryKeyAttributes.Any())
				{
					var firstPrimaryKeyColumnWithPrimaryKeyAttributeAndPrimaryKeyName = primaryKeyColumnsWithPrimaryKeyAttributes.FirstOrDefault(column => !string.IsNullOrEmpty(column.PrimaryKeyAttribute.Name));
					if (firstPrimaryKeyColumnWithPrimaryKeyAttributeAndPrimaryKeyName != null)
					{
						primaryKeyName = FormatColumnName(firstPrimaryKeyColumnWithPrimaryKeyAttributeAndPrimaryKeyName.PrimaryKeyAttribute.Name);
						snapShotPrimaryKeyName = FormatColumnName($"{firstPrimaryKeyColumnWithPrimaryKeyAttributeAndPrimaryKeyName.PrimaryKeyAttribute.Name}_{snapShotDateTimeUtc.Value.Formatted(DateTimeExtensions.DateTimeFormat.DateTimeSortable).Replace(".", "_")}");
					}
				}
			}

			if (!string.IsNullOrWhiteSpace(Schema))
			{
				connection.ExecuteNonQueryAsync($"CREATE SCHEMA IF NOT EXISTS {Schema.PostgreSQLFormatName()};").Wait();
			}

			if (tableExists)
			{
				switch (createTableMode)
				{
					case CreateTableMode.ErrorIfExists:
						break;

					case CreateTableMode.DeleteAndCreateIfExists:
						connection.ExecuteNonQueryAsync($"DROP TABLE IF EXISTS {tableName};").Wait();
						tableExists = false;
						snapShotTableName = null;
						break;

					case CreateTableMode.TruncateIfExists:
						connection.ExecuteNonQueryAsync($"TRUNCATE TABLE {tableName};").Wait();
						snapShotTableName = null;
						break;

					case CreateTableMode.SnapShotAndRecreateIfExists:
					case CreateTableMode.SnapShotAndRecreateAndRePopulateIfExists:
						{
							sql.Clear();
							sql.Append("SELECT constraint_name\n");
							sql.Append("FROM information_schema.table_constraints\n");
							sql.Append("WHERE\n");
							sql.Append("      constraint_type = 'PRIMARY KEY' AND\n");
							sql.Append($"      table_schema = '{Schema}' AND\n");
							sql.Append($"      table_name = '{TableName}'\n");
							var existingPrimaryKeyName = connection.ExecuteScalarAsync<string>(sql.ToString()).GetAwaiter().GetResult();

							if (!string.IsNullOrWhiteSpace(existingPrimaryKeyName))
							{
								connection.ExecuteNonQueryAsync($"ALTER TABLE {tableName} DROP CONSTRAINT \"{existingPrimaryKeyName}\";").Wait();
							}

							sql.Clear();
							sql.Append("SELECT indexname\n");
							sql.Append("FROM pg_indexes\n");
							sql.Append("WHERE\n");
							sql.Append($"      schemaname = '{Schema}' AND\n");
							sql.Append($"      tablename = '{TableName}'\n");
							var indexNames = new List<string>();
							using (var command = new Npgsql.NpgsqlCommand(sql.ToString(), connection))
							{
								using (var dataReader = command.ExecuteReaderWithExceptionTracingAsync().GetAwaiter().GetResult())
								{
									while (dataReader.Read())
									{
										indexNames.Add(dataReader.GetString(0));
									}
								}
							}

							foreach (var indexName in indexNames)
							{
								connection.ExecuteNonQueryAsync($"DROP INDEX IF EXISTS \"{Schema}\".\"{indexName}\";").Wait();
							}

							connection.ExecuteNonQueryAsync($"ALTER TABLE IF EXISTS {tableName} RENAME TO \"{shortSnapShotTableName}\";").Wait();
							tableExists = false;
						}
						break;
				}
			}

			if (!tableExists)
			{
				sql.Clear();
				sql.Append($"CREATE TABLE {tableName}\n");
				sql.Append("  (\n");
				sql.Append($"{string.Join(",\n", recordDescription.PropertyDescriptions.OrderBy(propertyDescription => propertyDescription.Order).Select(propertyDescription => $"  {propertyDescription.GetColumnDefinition(FormatColumnName)}"))}{(string.IsNullOrWhiteSpace(primaryKeyName) ? string.Empty : ",")}\n");

				if (!string.IsNullOrWhiteSpace(primaryKeyName))
				{
					sql.Append($"    CONSTRAINT {primaryKeyName} PRIMARY KEY ({string.Join(", ", recordDescription.PrimaryKeyPropertyDescriptions.OrderBy(propertyDescription => propertyDescription.PrimaryKeyAttribute.Order).Select(column => FormatColumnName(column.ColumnName)))})\n");
				}

				sql.Append("  );\n");

				sql.Append(GetCreateIndexesSql(tableName, recordDescription));

				ExecuteCreateTable(connection, sql.ToString());

				if (!string.IsNullOrWhiteSpace(snapShotTableName) && (createTableMode == CreateTableMode.SnapShotAndRecreateAndRePopulateIfExists))
				{
					var propertyDescriptions = recordDescription.PropertyDescriptions.OrderBy(propertyDescription => propertyDescription.Order).ToArray();

					var canBeJsonBSerializedColumns = new bool[propertyDescriptions.Length];
					for (var propertyDescriptionsIndex = 0; propertyDescriptionsIndex < propertyDescriptions.Length; propertyDescriptionsIndex++)
					{
						canBeJsonBSerializedColumns[propertyDescriptionsIndex] = propertyDescriptions[propertyDescriptionsIndex].CanBeJsonBSerialized;
					}

					sql.Clear();
					sql.Append($"SELECT {string.Join(", ", propertyDescriptions.Select(propertyDescription => FormatColumnName(propertyDescription.ColumnName)))}\n");
					sql.Append($"FROM {snapShotTableName}\n");

					using (var command = new Npgsql.NpgsqlCommand(sql.ToString(), connection))
					{
						using (var dataReader = command.ExecuteReaderWithExceptionTracingAsync().GetAwaiter().GetResult())
						{
							using (var writerConnection = GetSqlConnection())
							{
								writerConnection.EnsureConnectionIsOpen();

								using (var binaryImporter = writerConnection.BeginBinaryImport($"COPY {tableName} FROM STDIN (FORMAT BINARY)"))
								{
									var rowIndex = 0;

									while (dataReader.Read())
									{
										binaryImporter.StartRow();

										for (var columnIndex = 0; columnIndex < dataReader.FieldCount; columnIndex++)
										{
											if (canBeJsonBSerializedColumns[columnIndex])
											{
												binaryImporter.Write(dataReader[columnIndex].ToString(), NpgsqlTypes.NpgsqlDbType.Jsonb);
											}
											else
											{
												binaryImporter.Write(dataReader.GetValue(columnIndex));
											}
										}
									}

									binaryImporter.Complete();
								}
							}
						}
					}
				}

				if (hasArchiveTable)
				{
					CreateArchiveTable(connection, createTableMode, snapShotDateTimeUtc);
				}
			}
		}




		protected virtual void ExecuteCreateTable(Npgsql.NpgsqlConnection connection, string sql)
		{
			ExecuteNonQueryAsync(connection, sql).Wait();
		}

		public virtual void CreateArchiveTable(Npgsql.NpgsqlConnection connection, CreateTableMode createTableMode = CreateTableMode.ErrorIfExists, DateTime? snapShotDateTimeUtc = null)
		{
			var sql = new StringBuilder();

			sql.Clear();
			sql.Append("SELECT COUNT(1) FROM pg_tables WHERE schemaname = @SchemaName AND tablename = @TableName\n");
			var tableExists = connection.ExecuteScalarAsync<int>(sql.ToString(), [
				new KeyValuePair<string, object>("SchemaName", Schema),
				new KeyValuePair<string, object>("TableName", $"{TableName}{ArchiveTableSuffix}")
			]).GetAwaiter().GetResult() != 0;

			var recordDescription = RecordDescription.GetRecordDescription<TRecord>();

			var tableName = FormatArchiveTableName($"{TableName}{ArchiveTableSuffix}", null, false);
			var shortSnapShotTableName = $"{TableName}{ArchiveTableSuffix}_{snapShotDateTimeUtc.Value.Formatted(DateTimeExtensions.DateTimeFormat.DateTimeSortable).Replace(".", "_")}";
			var snapShotTableName = FormatTableName(shortSnapShotTableName, null, false);

			var primaryKeyName = $"\"{RecordDescription.GetRecordDescription<TRecord>().TableName}{ArchiveTableSuffix}Index\"";
			var snapShotPrimaryKeyName = $"\"{RecordDescription.GetRecordDescription<TRecord>().TableName}{ArchiveTableSuffix}Index_{snapShotDateTimeUtc.Value.Formatted(DateTimeExtensions.DateTimeFormat.DateTimeSortable).Replace(".", "_")}\"";

			if (!recordDescription.PrimaryKeyPropertyDescriptions.NullCheckedAny())
			{
				primaryKeyName = null;
				snapShotPrimaryKeyName = null;
			}
			else
			{
				var primaryKeyColumnsWithPrimaryKeyAttributes = recordDescription.PrimaryKeyPropertyDescriptions.Where(column => column.PrimaryKeyAttribute != null).ToArray();
				if (primaryKeyColumnsWithPrimaryKeyAttributes.Any())
				{
					var firstPrimaryKeyColumnWithPrimaryKeyAttributeAndPrimaryKeyName = primaryKeyColumnsWithPrimaryKeyAttributes.FirstOrDefault(column => !string.IsNullOrEmpty(column.PrimaryKeyAttribute.Name));
					if (firstPrimaryKeyColumnWithPrimaryKeyAttributeAndPrimaryKeyName != null)
					{
						primaryKeyName = $"\"{firstPrimaryKeyColumnWithPrimaryKeyAttributeAndPrimaryKeyName.PrimaryKeyAttribute.Name}{ArchiveTableSuffix}\"";
						snapShotPrimaryKeyName = $"\"{firstPrimaryKeyColumnWithPrimaryKeyAttributeAndPrimaryKeyName.PrimaryKeyAttribute.Name}{ArchiveTableSuffix}_{snapShotDateTimeUtc.Value.Formatted(DateTimeExtensions.DateTimeFormat.DateTimeSortable).Replace(".", "_")}\"";
					}
				}
			}

			if (tableExists)
			{
				switch (createTableMode)
				{
					case CreateTableMode.ErrorIfExists:
						break;

					case CreateTableMode.DeleteAndCreateIfExists:
						connection.ExecuteNonQueryAsync($"DROP TABLE IF EXISTS {tableName};").Wait();
						tableExists = false;
						break;

					case CreateTableMode.TruncateIfExists:
						connection.ExecuteNonQueryAsync($"TRUNCATE TABLE {tableName};").Wait();
						break;

					case CreateTableMode.SnapShotAndRecreateIfExists:
					case CreateTableMode.SnapShotAndRecreateAndRePopulateIfExists:
						{
							sql.Clear();
							sql.Append("SELECT constraint_name\n");
							sql.Append("FROM information_schema.table_constraints\n");
							sql.Append("WHERE\n");
							sql.Append("      constraint_type = 'PRIMARY KEY' AND\n");
							sql.Append($"      table_schema = '{Schema}' AND\n");
							sql.Append($"      table_name = '{TableName}{ArchiveTableSuffix}'\n");
							var existingPrimaryKeyName = connection.ExecuteScalarAsync<string>(sql.ToString()).GetAwaiter().GetResult();

							if (!string.IsNullOrWhiteSpace(existingPrimaryKeyName))
							{
								connection.ExecuteNonQueryAsync($"ALTER TABLE {tableName} DROP CONSTRAINT \"{existingPrimaryKeyName}\";").Wait();
							}

							sql.Clear();
							sql.Append("SELECT indexname\n");
							sql.Append("FROM pg_indexes\n");
							sql.Append("WHERE\n");
							sql.Append($"      schemaname = '{Schema}' AND\n");
							sql.Append($"      tablename = '{TableName}{ArchiveTableSuffix}'\n");
							var indexNames = new List<string>();
							using (var command = new Npgsql.NpgsqlCommand(sql.ToString(), connection))
							{
								using (var dataReader = command.ExecuteReaderWithExceptionTracingAsync().GetAwaiter().GetResult())
								{
									while (dataReader.Read())
									{
										indexNames.Add(dataReader.GetString(0));
									}
								}
							}

							foreach (var indexName in indexNames)
							{
								connection.ExecuteNonQueryAsync($"DROP INDEX IF EXISTS \"{Schema}\".\"{indexName}\";").Wait();
							}

							connection.ExecuteNonQueryAsync($"ALTER TABLE IF EXISTS {tableName} RENAME TO \"{shortSnapShotTableName}\";").Wait();
							tableExists = false;
						}
						break;
				}
			}

			if (!tableExists)
			{
				sql.Clear();
				sql.Append($"CREATE TABLE {tableName}\n");
				sql.Append("  (\n");
				sql.Append($"    {FormatColumnName(ArchiveTableArchiveDateTimeColumnName)} timestamp without time zone not null,\n");
				sql.Append($"{string.Join(",\n", recordDescription.PropertyDescriptions.OrderBy(propertyDescription => propertyDescription.Order).Select(propertyDescription => $"  {propertyDescription.GetColumnDefinition(FormatColumnName)}"))}\n");
				sql.Append("  );\n");

				if (!string.IsNullOrWhiteSpace(primaryKeyName))
				{
					sql.Append($"  CREATE INDEX {primaryKeyName} ON {tableName} ({string.Join(", ", recordDescription.PrimaryKeyPropertyDescriptions.OrderBy(propertyDescription => propertyDescription.PrimaryKeyAttribute.Order).Select(column => FormatColumnName(column.ColumnName)))})\n");
				}

				ExecuteCreateArchiveTable(connection, sql.ToString());

				if (!string.IsNullOrWhiteSpace(snapShotTableName) && (createTableMode == CreateTableMode.SnapShotAndRecreateAndRePopulateIfExists))
				{
					var propertyDescriptions = recordDescription.PropertyDescriptions.OrderBy(propertyDescription => propertyDescription.Order).ToArray();

					var canBeJsonBSerializedColumns = new bool[propertyDescriptions.Length + 1];
					canBeJsonBSerializedColumns[0] = false;
					for (var propertyDescriptionsIndex = 0; propertyDescriptionsIndex < propertyDescriptions.Length; propertyDescriptionsIndex++)
					{
						canBeJsonBSerializedColumns[propertyDescriptionsIndex + 1] = propertyDescriptions[propertyDescriptionsIndex].CanBeJsonBSerialized;
					}

					sql.Clear();
					sql.Append($"SELECT {FormatColumnName(ArchiveTableArchiveDateTimeColumnName)}, {string.Join(", ", propertyDescriptions.Select(propertyDescription => FormatColumnName(propertyDescription.ColumnName)))}\n");
					sql.Append($"FROM {snapShotTableName}\n");

					using (var command = new Npgsql.NpgsqlCommand(sql.ToString(), connection))
					{
						using (var dataReader = command.ExecuteReaderWithExceptionTracingAsync().GetAwaiter().GetResult())
						{
							using (var writerConnection = GetSqlConnection())
							{
								writerConnection.EnsureConnectionIsOpen();

								using (var binaryImporter = writerConnection.BeginBinaryImport($"COPY {tableName} FROM STDIN (FORMAT BINARY)"))
								{
									var rowIndex = 0;

									while (dataReader.Read())
									{
										binaryImporter.StartRow();

										for (var columnIndex = 0; columnIndex < dataReader.FieldCount; columnIndex++)
										{
											if (canBeJsonBSerializedColumns[columnIndex])
											{
												binaryImporter.Write(dataReader[columnIndex].ToString(), NpgsqlTypes.NpgsqlDbType.Jsonb);
											}
											else
											{
												binaryImporter.Write(dataReader.GetValue(columnIndex));
											}
										}
									}

									binaryImporter.Complete();
								}
							}
						}
					}
				}
			}
		}

		protected virtual void ExecuteCreateArchiveTable(Npgsql.NpgsqlConnection connection, string sql)
		{
			ExecuteNonQueryAsync(connection, sql).Wait();
		}
	}
}