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
		public DTOs.ListAttachediScsiTargetsResponse ListAttachediScsiTargets(DTOs.ListAttachediScsiTargetsRequest request)
		{
			var response = new DTOs.ListAttachediScsiTargetsResponse();

			var arguments = new List<string>();

			arguments.Add("-m session");
			arguments.Add("-P 3");

			var processResponse = ISI.Extensions.Process.WaitForProcessResponse(new ISI.Extensions.Process.ProcessRequest()
			{
				Logger = new AddToLogLogger(request.AddToLog, Logger),
				ProcessExeFullName = "iscsiadm",
				Arguments = arguments.ToArray(),
			});

			var targets = new List<ISI.Extensions.Linux.AttachediScsiTarget>();
			var target = (ISI.Extensions.Linux.AttachediScsiTarget)null;

			foreach (var line in (processResponse?.Output ?? string.Empty).Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries).Select(line => line.Trim([' ', '\t'])))
			{
				if (line.StartsWith("Target:", StringComparison.CurrentCultureIgnoreCase))
				{
					var pieces = line.Split(' ');
					target = new AttachediScsiTarget()
					{
						Target = pieces[1],
					};
					targets.Add(target);
				}
				else if (line.StartsWith("Current Portal:", StringComparison.CurrentCultureIgnoreCase))
				{
					var pieces = line.Split(' ');
					target?.CurrentPortal = pieces[1];
				}
				else if (line.StartsWith("Persistent Portal:", StringComparison.CurrentCultureIgnoreCase))
				{
					var pieces = line.Split(' ');
					target?.PersistentPortal = pieces[1];
				}
				else if (line.StartsWith("Attached scsi disk", StringComparison.CurrentCultureIgnoreCase))
				{
					var pieces = line.Split(' ');
					target?.AttachedDisk = pieces[3];
				}
			}

			response.Targets = targets.ToArray();

			return response;
		}
	}
}