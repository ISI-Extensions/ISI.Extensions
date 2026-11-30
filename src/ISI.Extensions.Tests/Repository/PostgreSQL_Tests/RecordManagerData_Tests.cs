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
using System.Text;
using System.Threading.Tasks;
using ISI.Extensions.Extensions;
using NUnit.Framework;

namespace ISI.Extensions.Tests.Repository
{
	[TestFixture]
	public partial class PostgreSQL_Tests
	{
		public class ContactWithDataRecordManager : ISI.Extensions.Repository.PostgreSQL.RecordManagerPrimaryKeyWithArchive<ContactWithData, Guid>
		{
			public ContactWithDataRecordManager(
				Microsoft.Extensions.Configuration.IConfiguration configuration,
				Microsoft.Extensions.Logging.ILogger logger,
				ISI.Extensions.DateTimeStamper.IDateTimeStamper dateTimeStamper,
				ISI.Extensions.JsonSerialization.IJsonSerializer serializer,
				string connectionString)
				: base(configuration, logger, dateTimeStamper, serializer, connectionString)
			{

			}

			public async IAsyncEnumerable<ContactWithData> FindRecordsAsync(IEnumerable<(string FirstName, string LastName)> names, int skip = 0, int take = -1, System.Threading.CancellationToken cancellationToken = default)
			{
				var filters = new ISI.Extensions.Repository.RecordWhereColumnCollection<ContactWithData>(ISI.Extensions.Repository.WhereClauseOperator.Or);

				if (names.NullCheckedAny())
				{
					foreach (var name in names)
					{
						var nameFilters = new ISI.Extensions.Repository.RecordWhereColumnCollection<ContactWithData>();
						nameFilters.Add(record => record.FirstName, ISI.Extensions.Repository.WhereClauseEqualityOperator.Equal, name.FirstName.Trim());
						nameFilters.Add(record => record.LastName, ISI.Extensions.Repository.WhereClauseEqualityOperator.Equal, name.LastName.Trim());
						filters.Add(nameFilters);
					}
				}

				if (filters.Any())
				{
					var whereClause = GenerateWhereClause(filters);

					await foreach (var record in FindRecordsAsync(whereClause, skip: skip, take: take, cancellationToken: cancellationToken))
					{
						yield return record;
					}
				}
			}

			public async IAsyncEnumerable<ContactWithData> FindRecords2Async(IEnumerable<(string FirstName, string LastName)> names, DateTime timestamp, int skip = 0, int take = -1, System.Threading.CancellationToken cancellationToken = default)
			{
				var filters = new ISI.Extensions.Repository.RecordWhereColumnCollection<ContactWithData>();
				filters.Add(record => record.TimeStamp, ISI.Extensions.Repository.WhereClauseEqualityOperator.Equal, timestamp);

				if (names.NullCheckedAny())
				{
					var namesfilters = new ISI.Extensions.Repository.RecordWhereColumnCollection<ContactWithData>(ISI.Extensions.Repository.WhereClauseOperator.Or);
					foreach (var name in names)
					{
						var nameFilters = new ISI.Extensions.Repository.RecordWhereColumnCollection<ContactWithData>();
						nameFilters.Add(record => record.FirstName, ISI.Extensions.Repository.WhereClauseEqualityOperator.Equal, name.FirstName.Trim());
						nameFilters.Add(record => record.LastName, ISI.Extensions.Repository.WhereClauseEqualityOperator.Equal, name.LastName.Trim());
						namesfilters.Add(nameFilters);
					}
					filters.Add(namesfilters);
				}

				if (filters.Any())
				{
					var whereClause = GenerateWhereClause(filters);

					await foreach (var record in FindRecordsAsync(whereClause, skip: skip, take: take, cancellationToken: cancellationToken))
					{
						yield return record;
					}
				}
			}
		}

		[Test]
		public void GetRecordDescription()
		{
			var recordPropertyDescription = ISI.Extensions.Repository.RecordDescription.GetRecordDescription<ContactWithData>();
		}

		[Test]
		public void CreateTableContactWithDataRecord()
		{
			var recordManager = new ContactWithDataRecordManager(ConfigurationRoot, Logger, DateTimeStamper, Serializer, ConnectionString);

			recordManager.CreateTable(ISI.Extensions.Repository.CreateTableMode.DeleteAndCreateIfExists);
		}
		
		[Test]
		public void Contacts_Get()
		{
			var recordManager = new ContactWithDataRecordManager(ConfigurationRoot, Logger, DateTimeStamper, Serializer, ConnectionString);

			var contacts = new List<ContactWithData>();

			for (var i = 0; i < 2000; i++)
			{
				var contactV1 = new ContactWithData()
				{
					ContactUuid = Guid.NewGuid(),
					FirstName = Guid.NewGuid().Formatted(GuidExtensions.GuidFormat.WithHyphens),
					LastName = Guid.NewGuid().Formatted(GuidExtensions.GuidFormat.WithHyphens),
					TimeStamp = DateTime.UtcNow,
				};

				contactV1.ContactData = new ContactDataV1()
				{
					ContactUuid = contactV1.ContactUuid,
					FirstName = contactV1.FirstName,
					LastName = contactV1.LastName,
					AddressLine1 = Guid.NewGuid().Formatted(GuidExtensions.GuidFormat.WithHyphens),
					AddressLine2 = Guid.NewGuid().Formatted(GuidExtensions.GuidFormat.WithHyphens),
					City = Guid.NewGuid().Formatted(GuidExtensions.GuidFormat.WithHyphens),
					State = Guid.NewGuid().Formatted(GuidExtensions.GuidFormat.WithHyphens),
					Zip = Guid.NewGuid().Formatted(GuidExtensions.GuidFormat.WithHyphens),
				};

				contacts.Add(contactV1);
			}

			var records = recordManager.InsertRecordsAsync(contacts).ToNullCheckedArray();

			var foundRecords = recordManager.FindRecordsAsync(contacts.Select(contact => (FirstName: contact.FirstName, LastName: contact.LastName))).ToNullCheckedArray();
		}

		[Test]
		public void Contacts_2_Get()
		{
			var recordManager = new ContactWithDataRecordManager(ConfigurationRoot, Logger, DateTimeStamper, Serializer, ConnectionString);

			var timeStamp = DateTime.UtcNow.Date;


			var contacts = new List<ContactWithData>();

			for (var i = 0; i < 2000; i++)
			{
				var contactV1 = new ContactWithData()
				{
					ContactUuid = Guid.NewGuid(),
					FirstName = Guid.NewGuid().Formatted(GuidExtensions.GuidFormat.WithHyphens),
					LastName = Guid.NewGuid().Formatted(GuidExtensions.GuidFormat.WithHyphens),
					TimeStamp = timeStamp,
				};

				contactV1.ContactData = new ContactDataV1()
				{
					ContactUuid = contactV1.ContactUuid,
					FirstName = contactV1.FirstName,
					LastName = contactV1.LastName,
					AddressLine1 = Guid.NewGuid().Formatted(GuidExtensions.GuidFormat.WithHyphens),
					AddressLine2 = Guid.NewGuid().Formatted(GuidExtensions.GuidFormat.WithHyphens),
					City = Guid.NewGuid().Formatted(GuidExtensions.GuidFormat.WithHyphens),
					State = Guid.NewGuid().Formatted(GuidExtensions.GuidFormat.WithHyphens),
					Zip = Guid.NewGuid().Formatted(GuidExtensions.GuidFormat.WithHyphens),
				};

				contacts.Add(contactV1);
			}

			var records = recordManager.InsertRecordsAsync(contacts).ToNullCheckedArray();

			var foundRecords = recordManager.FindRecords2Async(contacts.Select(contact => (FirstName: contact.FirstName, LastName: contact.LastName)), timeStamp).ToNullCheckedArray();
		}

		[Test]
		public void ContactWithDataV1_Get()
		{
			var recordManager = new ContactWithDataRecordManager(ConfigurationRoot, Logger, DateTimeStamper, Serializer, ConnectionString);

			var contactV1 = new ContactWithData()
			{
				ContactUuid = Guid.NewGuid(),
				FirstName = Guid.NewGuid().Formatted(GuidExtensions.GuidFormat.WithHyphens),
				LastName = Guid.NewGuid().Formatted(GuidExtensions.GuidFormat.WithHyphens),
				TimeStamp = DateTime.UtcNow,
			};

			contactV1.ContactData = new ContactDataV1()
			{
				ContactUuid = contactV1.ContactUuid,
				FirstName = contactV1.FirstName,
				LastName = contactV1.LastName,
				AddressLine1 = Guid.NewGuid().Formatted(GuidExtensions.GuidFormat.WithHyphens),
				AddressLine2 = Guid.NewGuid().Formatted(GuidExtensions.GuidFormat.WithHyphens),
				City = Guid.NewGuid().Formatted(GuidExtensions.GuidFormat.WithHyphens),
				State = Guid.NewGuid().Formatted(GuidExtensions.GuidFormat.WithHyphens),
				Zip = Guid.NewGuid().Formatted(GuidExtensions.GuidFormat.WithHyphens),
			};

			recordManager.UpsertRecordAsync(contactV1).GetAwaiter().GetResult();

			var testContact = recordManager.GetRecordAsync(contactV1.ContactUuid).GetAwaiter().GetResult();

			Assert.That(contactV1.ContactUuid == testContact.ContactUuid);

			var noContacts = recordManager.GetRecordsAsync([]).ToEnumerable();

			Assert.That(noContacts != null);

			Assert.That(!noContacts.Any());
		}

		[Test]
		public void ContactWithDataV2_Get()
		{
			var recordManager = new ContactWithDataRecordManager(ConfigurationRoot, Logger, DateTimeStamper, Serializer, ConnectionString);

			var contactV2 = new ContactWithData()
			{
				ContactUuid = Guid.NewGuid(),
				FirstName = Guid.NewGuid().Formatted(GuidExtensions.GuidFormat.WithHyphens),
				LastName = Guid.NewGuid().Formatted(GuidExtensions.GuidFormat.WithHyphens),
				TimeStamp = DateTime.UtcNow,
			};

			contactV2.ContactData = new ContactDataV2()
			{
				ContactUuid = contactV2.ContactUuid,
				FirstName = contactV2.FirstName,
				LastName = contactV2.LastName,
				Title = Guid.NewGuid().Formatted(GuidExtensions.GuidFormat.WithHyphens),
				AddressLine1 = Guid.NewGuid().Formatted(GuidExtensions.GuidFormat.WithHyphens),
				AddressLine2 = Guid.NewGuid().Formatted(GuidExtensions.GuidFormat.WithHyphens),
				City = Guid.NewGuid().Formatted(GuidExtensions.GuidFormat.WithHyphens),
				State = Guid.NewGuid().Formatted(GuidExtensions.GuidFormat.WithHyphens),
				Zip = Guid.NewGuid().Formatted(GuidExtensions.GuidFormat.WithHyphens),
				PhoneNumber = Guid.NewGuid().Formatted(GuidExtensions.GuidFormat.WithHyphens),
			};

			recordManager.InsertRecordAsync(contactV2).GetAwaiter().GetResult();

			var testContact = recordManager.GetRecordAsync(contactV2.ContactUuid).GetAwaiter().GetResult();

			Assert.That(contactV2.ContactUuid == testContact.ContactUuid);

			var noContacts = recordManager.GetRecordsAsync([]).ToEnumerable();

			Assert.That(noContacts != null);

			Assert.That(!noContacts.Any());
		}

		[Test]
		public void ContactWithData_Insert()
		{
			var recordManager = new ContactWithDataRecordManager(ConfigurationRoot, Logger, DateTimeStamper, Serializer, ConnectionString);

			var contact = new ContactWithData()
			{
				ContactUuid = Guid.NewGuid(),
				FirstName = Guid.NewGuid().Formatted(GuidExtensions.GuidFormat.WithHyphens),
				LastName = Guid.NewGuid().Formatted(GuidExtensions.GuidFormat.WithHyphens),
				TimeStamp = DateTime.UtcNow,
			};

			recordManager.InsertRecordAsync(contact).GetAwaiter().GetResult();

			recordManager.InsertRecordAsync(null).GetAwaiter().GetResult();

			recordManager.InsertRecordsAsync(null).ToEnumerable();
		}

		[Test]
		public void ContactWithData_Update()
		{
			var recordManager = new ContactWithDataRecordManager(ConfigurationRoot, Logger, DateTimeStamper, Serializer, ConnectionString);

			var contact = new ContactWithData()
			{
				ContactUuid = Guid.NewGuid(),
				FirstName = Guid.NewGuid().Formatted(GuidExtensions.GuidFormat.WithHyphens),
				LastName = Guid.NewGuid().Formatted(GuidExtensions.GuidFormat.WithHyphens),
				TimeStamp = DateTime.UtcNow,
			};

			recordManager.InsertRecordAsync(contact).GetAwaiter().GetResult();

			contact.FirstName = "U1";
			recordManager.UpdateRecordAsync(contact).GetAwaiter().GetResult();
		}

		[Test]
		public void ContactWithData_List()
		{
			var recordManager = new ContactWithDataRecordManager(ConfigurationRoot, Logger, DateTimeStamper, Serializer, ConnectionString);

			foreach (var record in recordManager.ListRecordsAsync().ToEnumerable())
			{
				System.Console.WriteLine($"{record.FirstName} {record.LastName}");
			}
		}

		[Test]
		public void UpsertRecordsAsync_Test()
		{
			var recordManager = new ContactWithDataRecordManager(ConfigurationRoot, Logger, DateTimeStamper, Serializer, ConnectionString);

			recordManager.CreateTable(ISI.Extensions.Repository.CreateTableMode.DeleteAndCreateIfExists);

			var records = new List<ContactWithData>();

			for (var index = 0; index < 100; index++)
			{
				var contactUuid = Guid.NewGuid();
				var firstName = Guid.NewGuid().Formatted(GuidExtensions.GuidFormat.WithHyphens);
				var lastName = Guid.NewGuid().Formatted(GuidExtensions.GuidFormat.WithHyphens);
				
				records.Add(new()
				{
					ContactUuid = contactUuid,
					FirstName = firstName,
					LastName = lastName,
					ContactData = new ContactDataV1()
					{
						ContactUuid = contactUuid,
						FirstName = firstName,
						LastName = lastName,
					}
				});
			}

			var insertedRecords = recordManager.UpsertRecordsAsync(records).ToEnumerable();
		}


		[Test]
		public void SnapShotAndRecreateAndRePopulate_Test()
		{
			var recordManager = new ContactWithDataRecordManager(ConfigurationRoot, Logger, DateTimeStamper, Serializer, ConnectionString);

			recordManager.CreateTable(ISI.Extensions.Repository.CreateTableMode.SnapShotAndRecreateAndRePopulateIfExists);
		}


		[Test]
		public void BulkInsertRecords_Test()
		{
			var recordManager = new ContactWithDataRecordManager(ConfigurationRoot, Logger, DateTimeStamper, Serializer, ConnectionString);

			recordManager.CreateTable(ISI.Extensions.Repository.CreateTableMode.DeleteAndCreateIfExists);

			var records = new List<ContactWithData>();

			for (var index = 0; index < 100; index++)
			{
				var contactUuid = Guid.NewGuid();
				var firstName = Guid.NewGuid().Formatted(GuidExtensions.GuidFormat.WithHyphens);
				var lastName = Guid.NewGuid().Formatted(GuidExtensions.GuidFormat.WithHyphens);

				records.Add(new()
				{
					ContactUuid = contactUuid,
					FirstName = firstName,
					LastName = lastName,
					TimeStamp = new DateTime(2020,1,1),
					ContactData = new ContactDataV1()
					{
						ContactUuid = contactUuid,
						FirstName = firstName,
						LastName = lastName,
					}
				});
			}

			recordManager.BulkInsertRecords(records, true);
		}
	}
}