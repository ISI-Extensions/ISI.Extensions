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
using ISI.Extensions.JsonSerialization.Extensions;
using DTOs = ISI.Extensions.Linux.DataTransferObjects.MountingApi;

namespace ISI.Extensions.Linux
{
	public partial class MountingApi
	{
		public DTOs.MountiScsiTargetResponse MountiScsiTarget(DTOs.MountiScsiTargetRequest request)
		{
			var response = new DTOs.MountiScsiTargetResponse();

			var diskUuid = (string)null;

			if (response.Success)
			{
				var arguments = new List<string>();

				arguments.Add("-o json");
				arguments.Add($"/dev/{request.Partition}");

				var processResponse = ISI.Extensions.Process.WaitForProcessResponse(new ISI.Extensions.Process.ProcessRequest()
				{
					Logger = new AddToLogLogger(request.AddToLog, Logger),
					ProcessExeFullName = "blkid",
					Arguments = arguments.ToArray(),
				});

				response.Success = !processResponse.Errored;

				var blockIdResponse = JsonSerializer.Deserialize<SerializableModels.BlockIdResponse>(processResponse.Output ?? string.Empty);

				diskUuid = blockIdResponse?.DiskUuid;

				if (string.IsNullOrWhiteSpace(diskUuid))
				{
					response.Success = false;
				}
			}

			if (response.Success)
			{
				response.MountPath = $"/mnt/iscsi-{diskUuid}";

				response.Success = !ISI.Extensions.Process.WaitForProcessResponse(new ISI.Extensions.Process.ProcessRequest()
				{
					Logger = new AddToLogLogger(request.AddToLog, Logger),
					ProcessExeFullName = "mkdir",
					Arguments = [$"-p {response.MountPath}"],
				}).Errored;
			}

			if (response.Success)
			{
				System.IO.File.AppendAllText("/etc/fstab",$"\nUUID={diskUuid} {response.MountPath} ext4 defaults,_netdev 0 0\n");
			}

			if (response.Success)
			{
				response.Success = !ISI.Extensions.Process.WaitForProcessResponse(new ISI.Extensions.Process.ProcessRequest()
				{
					Logger = new AddToLogLogger(request.AddToLog, Logger),
					ProcessExeFullName = "mount",
					Arguments = ["-a"],
				}).Errored;
			}

			return response;
		}
	}
}