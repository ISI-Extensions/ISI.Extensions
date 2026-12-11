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

namespace ISI.Extensions.TrueNAS.DataTransferObjects.TrueNASApi
{
	public class CreateIScsiTargetRequest : IRequest
	{
		public string TrueNASApiUrl { get; set; }
		public string TrueNASUserName { get; set; }
		public string TrueNASApiKey { get; set; }

		public string PortalIpAddress { get; set; }
		public string PoolName { get; set; }
		public string TargetName { get; set; }

		public ISI.Extensions.Bytes VolumeSize { get; set; }

		public CreateIScsiTargetRequestExtentBlockSize BlockSize { get; set; } = CreateIScsiTargetRequestExtentBlockSize._4096Bytes;
		public string Comment { get; set; }
		public bool InsecureTpc { get; set; }
		public bool XenCompatibility { get; set; }
		public CreateIScsiTargetRequestExtentReportedRpm ReportedRpm { get; set; } = CreateIScsiTargetRequestExtentReportedRpm.SSD;

		public int? Initiator { get; set; }
	}

	public enum CreateIScsiTargetRequestExtentReportedRpm
	{
		[ISI.Extensions.Enum("Unknown", "UNKNOWN")] Unknown,
		[ISI.Extensions.Enum("SSD", "SSD")] SSD,
		[ISI.Extensions.Enum("5400", "5400")] _5400,
		[ISI.Extensions.Enum("7200", "7200")] _7200,
		[ISI.Extensions.Enum("10000", "10000")] _10000,
		[ISI.Extensions.Enum("15000", "15000")] _15000,
	}

	public enum CreateIScsiTargetRequestExtentBlockSize
	{
		[ISI.Extensions.Enum("512 Bytes", "512")] _512Bytes,
		[ISI.Extensions.Enum("1024 Bytes", "1024")] _1024Bytes,
		[ISI.Extensions.Enum("2048 Bytes", "2048")] _2048Bytes,
		[ISI.Extensions.Enum("4096 Bytes", "4096")] _4096Bytes,
	}

}