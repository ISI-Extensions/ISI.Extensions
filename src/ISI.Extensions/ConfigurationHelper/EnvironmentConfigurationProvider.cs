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
using System.Reflection;
using System.Text;
using ISI.Extensions.Extensions;
using ISI.Extensions.TypeLocator.Extensions;

namespace ISI.Extensions.ConfigurationHelper
{
	public class EnvironmentConfigurationProvider : Microsoft.Extensions.Configuration.ConfigurationProvider
	{
		private bool _loaded = false;
		private bool _showConfig { get; }

		public EnvironmentConfigurationProvider(bool showConfig)
		{
			_showConfig = showConfig;
		}

		private readonly Dictionary<string, string> _knownEnvironmentMaps = new()
		{
			{ "KESTREL_ENDPOINTS_HTTP_URL", "Kestrel:Endpoints:Http:Url"},
		};

		public override void Load()
		{
			if (!_loaded)
			{
				var environmentVariables = new Dictionary<string, string>(StringComparer.InvariantCultureIgnoreCase);

				foreach (var key in System.Environment.GetEnvironmentVariables().Keys)
				{
					environmentVariables.Add($"{key}", $"{System.Environment.GetEnvironmentVariable($"{key}")}");
				}

				var configurationTypes = ISI.Extensions.TypeLocator.Container.LocalContainer.GetImplementationTypes<ISI.Extensions.ConfigurationHelper.IConfiguration>();

				foreach (var configurationType in configurationTypes)
				{
					if (configurationType.GetCustomAttribute(typeof(ISI.Extensions.ConfigurationHelper.ConfigurationAttribute)) is ConfigurationAttribute configurationAttribute)
					{
						if (_showConfig)
						{
							System.Console.WriteLine($"  EV-SECTION ConfigurationSectionName => \"{configurationAttribute.ConfigurationSectionName}\"");
						}

						AddData(environmentVariables, configurationType, string.Empty, $"{configurationAttribute.ConfigurationSectionName}:");
					}
				}

				const string connectionStringPrefix = "CONNECTION_STRING_";
				foreach (var keyValue in environmentVariables.Where(keyValue => keyValue.Key.StartsWith(connectionStringPrefix, StringComparison.InvariantCultureIgnoreCase)))
				{
					if (keyValue.Key.EndsWith("_FILE", StringComparison.InvariantCultureIgnoreCase))
					{
						if (!string.IsNullOrWhiteSpace(keyValue.Value) && System.IO.File.Exists(keyValue.Value))
						{
							Data.Add($"ConnectionStrings:{keyValue.Key.Substring(connectionStringPrefix.Length)}", System.IO.File.ReadAllLines(keyValue.Value).NullCheckedFirstOrDefault(line => !string.IsNullOrWhiteSpace(line)));
						}
					}
					else
					{
						Data.Add($"ConnectionStrings:{keyValue.Key.Substring(connectionStringPrefix.Length)}", keyValue.Value);
					}
				}

				foreach (var knownEnvironmentMap in _knownEnvironmentMaps)
				{
					if (environmentVariables.TryGetValue(knownEnvironmentMap.Key, out var value))
					{
						Data.Add(knownEnvironmentMap.Value, value);
					}
				}

				if (_showConfig)
				{
					foreach (var environmentVariable in Data)
					{
						System.Console.WriteLine($"  EV-MAP \"{environmentVariable.Key}\" => \"{environmentVariable.Value}\"");
					}
				}

				_loaded = true;
			}
		}

		private bool TryAddData(IDictionary<string, string> environmentVariables, PropertyInfo property, string prefix, string environmentVariablePrefix)
		{
			if (environmentVariables.TryGetValue($"{environmentVariablePrefix}_FILE", out var fileValue))
			{
				if (!string.IsNullOrWhiteSpace(fileValue) && System.IO.File.Exists(fileValue))
				{
					var value = System.IO.File.ReadAllText(fileValue);

					if (_showConfig)
					{
						System.Console.WriteLine($"      {prefix}{property.Name} => \"{value}\"");
					}

					Data.Add($"{prefix}{property.Name}", $"{value}");

					return true;
				}
			}

			{
				if (environmentVariables.TryGetValue(environmentVariablePrefix, out var value))
				{
					if (_showConfig)
					{
						System.Console.WriteLine($"      {prefix}{property.Name} => \"{value}\"");
					}

					Data.Add($"{prefix}{property.Name}", $"{value}");

					return true;
				}
			}

			return false;
		}

		private bool TryAddData(IDictionary<string, string> environmentVariables, PropertyInfo property, string prefix, string environmentVariablePrefix, string deliminator)
		{
			if ((property.PropertyType != typeof(string[])) && property.PropertyType.Implements(typeof(System.Collections.IEnumerable)) && property.PropertyType.GetElementType().IsClass)
			{
				environmentVariablePrefix = $"{environmentVariablePrefix}{deliminator}";

				var keys = new HashSet<int>(environmentVariables
					.Where(value => value.Key.StartsWith(environmentVariablePrefix))
					.Select(value => value.Key.Substring(environmentVariablePrefix.Length))
					.Where(key => key.IndexOf(deliminator) > 0)
					.Select(key => key.Split([deliminator], StringSplitOptions.None).First().ToIntNullable())
					.Where(key => key.HasValue)
					.Select(key => key.Value));

				if (keys.NullCheckedAny())
				{
					foreach (var key in keys)
					{
						AddData(environmentVariables, property.PropertyType.GetElementType(), $"{environmentVariablePrefix}{key}{deliminator}", $"{prefix}{property.Name}:{key}:");
					}

					return true;
				}

				return false;
			}

			var valueEnvironmentVariablePrefix = $"{environmentVariablePrefix}{deliminator}";
			var fileEnvironmentVariablePrefix = $"{environmentVariablePrefix}_FILE{deliminator}";

			var values = environmentVariables
				.Where(value => value.Key.StartsWith(valueEnvironmentVariablePrefix) || value.Key.StartsWith(fileEnvironmentVariablePrefix))
				.Select(value =>
				{
					if (value.Key.StartsWith(fileEnvironmentVariablePrefix))
					{
						if (!string.IsNullOrWhiteSpace(value.Value) && System.IO.File.Exists(value.Value))
						{
							return new KeyValuePair<int?, string>(value.Key.Substring(valueEnvironmentVariablePrefix.Length, value.Key.Length - valueEnvironmentVariablePrefix.Length).TrimEnd("_FILE", StringComparison.InvariantCultureIgnoreCase).ToIntNullable(), System.IO.File.ReadAllText(value.Value));
						}
					}

					return new KeyValuePair<int?, string>(value.Key.Substring(valueEnvironmentVariablePrefix.Length, value.Key.Length - valueEnvironmentVariablePrefix.Length).ToIntNullable(), value.Value);
				})
				.Where(value => value.Key.HasValue)
				.ToNullCheckedArray(value => new KeyValuePair<int, string>(value.Key.Value, value.Value))
				.OrderBy(value => value.Key)
				.ToNullCheckedArray(value => value.Value);

			if (values.NullCheckedAny())
			{
				for (var valueIndex = 0; valueIndex < values.Length; valueIndex++)
				{
					Data.Add($"{prefix}{property.Name}:{valueIndex}", $"{values[valueIndex]}");
				}

				return true;
			}

			return false;
		}

		private void AddData(IDictionary<string, string> environmentVariables, Type configurationType, string environmentVariableNamePrefix, string prefix)
		{
			var properties = configurationType.GetProperties();

			foreach (var property in properties)
			{
				if (_showConfig)
				{
					System.Console.WriteLine($"    CanRead => \"{property.CanRead.TrueFalse()}\"");
				}

				if (property.CanRead)
				{
					var environmentConfigurationAttribute = property.GetCustomAttribute<EnvironmentConfigurationVariableNameAttribute>();

					if ((property.PropertyType != typeof(string)) && (property.PropertyType.IsArray || property.PropertyType.Implements(typeof(System.Collections.IEnumerable))) && ((property.PropertyType == typeof(string[])) || (property.PropertyType == typeof(int[])) || (property.PropertyType == typeof(bool[])) || (property.PropertyType == typeof(TimeSpan[])) || property.PropertyType.GetElementType().IsEnum))
					{
						if (environmentConfigurationAttribute != null)
						{
							if (!TryAddData(environmentVariables, property, prefix, $"{environmentVariableNamePrefix}{environmentConfigurationAttribute?.EnvironmentVariableName}", ":"))
							{
								TryAddData(environmentVariables, property, prefix, $"{environmentVariableNamePrefix}{environmentConfigurationAttribute?.EnvironmentVariableName}", "-");
							}
						}
					}
					else if ((property.PropertyType == typeof(string)) || (property.PropertyType == typeof(int)) || (property.PropertyType == typeof(bool)) || (property.PropertyType == typeof(TimeSpan)) || property.PropertyType.IsEnum)
					{
						if (environmentConfigurationAttribute != null)
						{
							TryAddData(environmentVariables, property, prefix, $"{environmentVariableNamePrefix}{environmentConfigurationAttribute?.EnvironmentVariableName}");

							//if (environmentVariables.TryGetValue($"{environmentVariableNamePrefix}{environmentConfigurationAttribute?.EnvironmentVariableName}", out var value))
							//{
							//	if (_showConfig)
							//	{
							//		System.Console.WriteLine($"      {prefix}{property.Name} => \"{value}\"");
							//	}

							//	Data.Add($"{prefix}{property.Name}", $"{value}");
							//}
						}
					}
					else if (property.PropertyType.IsClass)
					{
						if (property.PropertyType.Implements(typeof(System.Collections.IEnumerable)))
						{
							if (environmentConfigurationAttribute != null)
							{
								if (!TryAddData(environmentVariables, property, prefix, $"{environmentVariableNamePrefix}{environmentConfigurationAttribute?.EnvironmentVariableName}", ":"))
								{
									TryAddData(environmentVariables, property, prefix, $"{environmentVariableNamePrefix}{environmentConfigurationAttribute?.EnvironmentVariableName}", "-");
								}
							}
						}
						else
						{
							AddData(environmentVariables, property.PropertyType, $"{environmentVariableNamePrefix}{environmentConfigurationAttribute?.EnvironmentVariableName}", $"{prefix}{property.Name}:");
						}
					}
					else if (environmentConfigurationAttribute != null)
					{
						TryAddData(environmentVariables, property, prefix, $"{environmentVariableNamePrefix}{environmentConfigurationAttribute?.EnvironmentVariableName}");
						//if (environmentVariables.TryGetValue($"{environmentVariableNamePrefix}{environmentConfigurationAttribute.EnvironmentVariableName}", out var value))
						//{
						//	Data.Add($"{prefix}{property.Name}", $"{value}");
						//}
					}
				}
			}
		}
	}
}
