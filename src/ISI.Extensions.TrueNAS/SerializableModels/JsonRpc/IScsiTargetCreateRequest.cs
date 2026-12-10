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
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using ISI.Extensions.Extensions;

namespace ISI.Extensions.TrueNAS.SerializableModels.JsonRpc
{
	[DataContract]
	public class IScsiTargetCreateRequest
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
		public IScsiExtentTargetRequestGroup[] Groups { get; set; }

		[DataMember(Name = "auth_networks", EmitDefaultValue = false)]
		public string[] AuthorizedNetworks { get; set; }
	}

	[DataContract]
	public class IScsiExtentTargetRequestGroup
	{
		[DataMember(Name = "portal", EmitDefaultValue = false)]
		public int PortalId { get; set; }

		[DataMember(Name = "initiator", EmitDefaultValue = false)]
		public int? Initiator { get; set; }

		[DataMember(Name = "authmethod", EmitDefaultValue = false)]
		public string __AuthenticationMethod { get => AuthenticationMethod.GetAbbreviation(); set => AuthenticationMethod = ISI.Extensions.Enum<IScsiTargetAuthenticationMethod>.Parse(value); }
		[IgnoreDataMember]
		public IScsiTargetAuthenticationMethod AuthenticationMethod { get; set; }

		[DataMember(Name = "auth", EmitDefaultValue = false)]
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