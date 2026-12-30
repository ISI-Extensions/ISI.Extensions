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
 
using ISI.Extensions.ConfigurationHelper.Extensions;
using ISI.Extensions.DependencyInjection.Extensions;
using ISI.Extensions.Extensions;
using ISI.Extensions.Scm.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ISI.Extensions.Tests
{
	[TestFixture]
	public class Ldap_Tests
	{
		[OneTimeSetUp]
		public void OneTimeSetup()
		{
			var configurationBuilder = new Microsoft.Extensions.Configuration.ConfigurationBuilder();
			var configurationRoot = configurationBuilder.Build().ApplyConfigurationValueReaders();

			var services = new Microsoft.Extensions.DependencyInjection.ServiceCollection()
				.AddOptions()
				.AddSingleton<Microsoft.Extensions.Configuration.IConfiguration>(configurationRoot);

			services.AddAllConfigurations(configurationRoot)

				//.AddSingleton<Microsoft.Extensions.Logging.ILoggerFactory, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory>()
				.AddSingleton<Microsoft.Extensions.Logging.ILoggerFactory, Microsoft.Extensions.Logging.LoggerFactory>()
				.AddLogging(builder => builder
						.AddConsole()
				//.AddFilter(level => level >= Microsoft.Extensions.Logging.LogLevel.Information)
				)
				.AddSingleton<Microsoft.Extensions.Logging.ILogger>(_ => new ISI.Extensions.TextWriterLogger(TestContext.Progress))

				.AddSingleton<ISI.Extensions.DateTimeStamper.IDateTimeStamper, ISI.Extensions.DateTimeStamper.LocalMachineDateTimeStamper>()

				.AddSingleton<ISI.Extensions.JsonSerialization.IJsonSerializer, ISI.Extensions.JsonSerialization.Newtonsoft.NewtonsoftJsonSerializer>()
				.AddSingleton<ISI.Extensions.Serialization.ISerialization, ISI.Extensions.Serialization.Serialization>()
				.AddSingleton<ISI.Extensions.Security.Ldap.ILdapApi, ISI.Extensions.Security.Ldap.LdapApi>()

				.AddConfigurationRegistrations(configurationRoot)
				.ProcessServiceRegistrars(configurationRoot)
				;

			var serviceProvider = services.BuildServiceProvider<ISI.Extensions.DependencyInjection.Iunq.ServiceProviderBuilder>(configurationRoot);

			serviceProvider.SetServiceLocator();
		}

		[Test]
		public void AuthenticateUser_Test()
		{
			var settingsFullName = System.IO.Path.Combine(System.Environment.GetEnvironmentVariable("LocalAppData"), "Secrets", "ISI.keyValue");
			var settings = ISI.Extensions.Scm.Settings.Load(settingsFullName, null);
			settings.OverrideWithEnvironmentVariables();

			settings.SetValue("LdapUrl", "ldap://127.0.0.1");

			var ldapApi = ISI.Extensions.ServiceLocator.Current.GetService<ISI.Extensions.Security.Ldap.ILdapApi>();

			System.Console.WriteLine(ldapApi.AuthenticateUser(new()
			{
				LdapHost = settings.GetValue("LdapUrl"),
				UserName = settings.GetValue("LdapBindUserName"),
				Password = settings.GetValue("LdapBindPassword"),
			}).Authenticated.TrueFalse());

			System.Console.WriteLine(ldapApi.AuthenticateUser(new()
			{
				LdapHost = settings.GetValue("LdapUrl"),
				UserName = $"{settings.ActiveDirectory.Domain}\\{settings.ActiveDirectory.UserName}",
				Password = settings.ActiveDirectory.Password,
			}).Authenticated.TrueFalse());

			System.Console.WriteLine(ldapApi.AuthenticateUser(new()
			{
				LdapHost = settings.GetValue("LdapUrl"),
				UserName = $"{settings.ActiveDirectory.UserName}-{Guid.NewGuid().Formatted(GuidExtensions.GuidFormat.WithHyphens)}",
				Password = settings.ActiveDirectory.Password,
			}).Authenticated.TrueFalse());

			System.Console.WriteLine(ldapApi.AuthenticateUser(new()
			{
				LdapHost = settings.GetValue("LdapUrl"),
				UserName = $"{settings.ActiveDirectory.Domain}\\{settings.ActiveDirectory.UserName}",
				Password = $"{settings.ActiveDirectory.Password}-{Guid.NewGuid().Formatted(GuidExtensions.GuidFormat.WithHyphens)}",
			}).Authenticated.TrueFalse());
		}

		[Test]
		public void GetUsers_Test()
		{
			var settingsFullName = System.IO.Path.Combine(System.Environment.GetEnvironmentVariable("LocalAppData"), "Secrets", "ISI.keyValue");
			var settings = ISI.Extensions.Scm.Settings.Load(settingsFullName, null);
			settings.OverrideWithEnvironmentVariables();

			settings.SetValue("LdapUrl", "ldap://127.0.0.1");

			var ldapApi = ISI.Extensions.ServiceLocator.Current.GetService<ISI.Extensions.Security.Ldap.ILdapApi>();

			var users = ldapApi.GetUsers(new()
			{
				LdapHost = settings.GetValue("LdapUrl"),
				LdapBindUserName = settings.GetValue("LdapBindUserName"),
				LdapBindPassword = settings.GetValue("LdapBindPassword"),
				UserNames = [settings.ActiveDirectory.UserName],
			}).Users;

			foreach (var user in users)
			{
				System.Console.WriteLine(user.Name);
				System.Console.WriteLine(user.EmailAddress);
				System.Console.WriteLine(user.FirstName);
				System.Console.WriteLine(user.LastName);
				System.Console.WriteLine(user.UserName);
				System.Console.WriteLine(user.DistinguishedName);
				System.Console.WriteLine(string.Join("; ", user.Roles.ToNullCheckedArray(NullCheckCollectionResult.Empty)));
				System.Console.WriteLine("=====================================");
			}
		}

		[Test]
		public void EnvironmentUserDomainName_Test()
		{
			System.Console.WriteLine(Environment.UserDomainName);
		}

		[Test]
		public void ListUsers_Test()
		{
			var settingsFullName = System.IO.Path.Combine(System.Environment.GetEnvironmentVariable("LocalAppData"), "Secrets", "ISI.keyValue");
			var settings = ISI.Extensions.Scm.Settings.Load(settingsFullName, null);
			settings.OverrideWithEnvironmentVariables();

			settings.SetValue("LdapUrl", "ldap://127.0.0.1");

			var ldapApi = ISI.Extensions.ServiceLocator.Current.GetService<ISI.Extensions.Security.Ldap.ILdapApi>();

			var users = ldapApi.ListUsers(new()
			{
				LdapHost = settings.GetValue("LdapUrl"),
				LdapBindUserName = settings.GetValue("LdapBindUserName"),
				LdapBindPassword = settings.GetValue("LdapBindPassword"),
			}).Users;

			foreach (var user in users)
			{
				System.Console.WriteLine(user.Name);
				System.Console.WriteLine(user.EmailAddress);
				System.Console.WriteLine(user.FirstName);
				System.Console.WriteLine(user.LastName);
				System.Console.WriteLine(user.UserName);
				System.Console.WriteLine(user.DistinguishedName);
				System.Console.WriteLine(string.Join("; ", user.Roles.ToNullCheckedArray(NullCheckCollectionResult.Empty)));
				System.Console.WriteLine("=====================================");
			}
		}

		[Test]
		public void ListRoles_Test()
		{
			var settingsFullName = System.IO.Path.Combine(System.Environment.GetEnvironmentVariable("LocalAppData"), "Secrets", "ISI.keyValue");
			var settings = ISI.Extensions.Scm.Settings.Load(settingsFullName, null);
			settings.OverrideWithEnvironmentVariables();

			var ldapApi = ISI.Extensions.ServiceLocator.Current.GetService<ISI.Extensions.Security.Ldap.ILdapApi>();

			var roles = ldapApi.ListRoles(new()
			{
				LdapHost = settings.GetValue("LdapUrl"),
				LdapBindUserName = settings.GetValue("LdapBindUserName"),
				LdapBindPassword = settings.GetValue("LdapBindPassword"),
			}).Roles;

			foreach (var role in roles)
			{
				System.Console.WriteLine(role);
			}
		}
	}
}
