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
using System.Runtime.Serialization;

namespace ISI.Extensions.TrueNAS.SerializableModels.JsonRpc
{
	[DataContract]
	public class IScsiExtentTargetRequest
	{
		[DataMember(Name = "name", EmitDefaultValue = false)]
		public string Name { get; set; }

		[DataMember(Name = "alias", EmitDefaultValue = false)]
		public string Alias { get; set; }

		[DataMember(Name = "mode", EmitDefaultValue = false)]
		public string __TargetMode { get => TargetMode.GetAbbreviation(); set => TargetMode = ISI.Extensions.Enum<IScsiTargetMode>.Parse(value); }
		[IgnoreDataMember]
		public IScsiTargetMode TargetMode { get; set; }

		[DataMember(Name = "groups", EmitDefaultValue = false)]
		public Dictionary<string, object> __Groups
		{
			get
			{
				var groups = new Dictionary<string, object>();

				if (Groups.PortalId.HasValue)
				{
					groups.Add("portal", Groups.PortalId);
				}
				if (Groups.Initiator.HasValue)
				{
					groups.Add("initiator", Groups.Initiator);
				}
				groups.Add("authmethod", Groups.AuthenticationMethod.GetAbbreviation());
				if (Groups.AuthenticationCredentialId.HasValue)
				{
					groups.Add("auth", Groups.AuthenticationCredentialId);
				}

				return groups;
			}
			set
			{
				Groups = new();

				if (value != null)
				{
					if (value.TryGetValue("portal", out var portalValue))
					{
						Groups.PortalId = $"{portalValue}".ToIntNullable();
					}
					if (value.TryGetValue("initiator", out var initiatorValue))
					{
						Groups.Initiator = $"{initiatorValue}".ToIntNullable();
					}
					if (value.TryGetValue("authmethod", out var authenticationMethodValue))
					{
						Groups.AuthenticationMethod = ISI.Extensions.Enum<IScsiTargetAuthenticationMethod>.Parse($"{authenticationMethodValue}");
					}
					if (value.TryGetValue("auth", out var authenticationCredentialIdValue))
					{
						Groups.AuthenticationCredentialId = $"{authenticationCredentialIdValue}".ToIntNullable();
					}
				}
			}
		}
		[IgnoreDataMember] 
		public IScsiExtentTargetRequestGroups Groups { get; set; } = new();

		[DataMember(Name = "auth_networks", EmitDefaultValue = false)]
		public string[] AuthorizedNetworks { get; set; }
	}

	public class IScsiExtentTargetRequestGroups
	{
		public int? PortalId { get; set; }
		public int? Initiator { get; set; }
		public IScsiTargetAuthenticationMethod AuthenticationMethod { get; set; }
		public int? AuthenticationCredentialId { get; set; }
	}

	public enum IScsiTargetMode
	{
		[ISI.Extensions.Enum("IScsi", "ISCSI")] IScsi,
		[ISI.Extensions.Enum("FC", "FC")] FC,
		[ISI.Extensions.Enum("Both", "BOTH")] Both,
	}

	public enum IScsiTargetAuthenticationMethod
	{
		[ISI.Extensions.Enum("None", "NONE")] None,
		[ISI.Extensions.Enum("Chap", "CHAP")] Chap,
		[ISI.Extensions.Enum("Chap Mutual", "CHAP_MUTUAL")] ChapMutual,
	}
}