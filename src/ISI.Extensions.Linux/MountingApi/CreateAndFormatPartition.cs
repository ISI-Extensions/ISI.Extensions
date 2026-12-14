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
		public DTOs.CreateAndFormatPartitionResponse CreateAndFormatPartition(DTOs.CreateAndFormatPartitionRequest request)
		{
			var response = new DTOs.CreateAndFormatPartitionResponse()
			{
				Success = true,
			};

			if (response.Success)
			{
				var arguments = new List<string>();

				arguments.Add($"/dev/{request.Disk}");
				arguments.Add("mklabel gpt");

				response.Success = !ISI.Extensions.Process.WaitForProcessResponse(new ISI.Extensions.Process.ProcessRequest()
				{
					Logger = new AddToLogLogger(request.AddToLog, Logger),
					ProcessExeFullName = "parted",
					Arguments = arguments.ToArray(),
				}).Errored;
			}

			if (response.Success)
			{
				var arguments = new List<string>();

				arguments.Add($"/dev/{request.Disk}");
				arguments.Add("mkpart primary");
				arguments.Add("ext4 0% 100%");

				response.Success = !ISI.Extensions.Process.WaitForProcessResponse(new ISI.Extensions.Process.ProcessRequest()
				{
					Logger = new AddToLogLogger(request.AddToLog, Logger),
					ProcessExeFullName = "parted",
					Arguments = arguments.ToArray(),
				}).Errored;
			}

			if (response.Success)
			{
				response.Partition = $"{request.Disk}1";

				var arguments = new List<string>();

				arguments.Add("-q");
				arguments.Add($"/dev/{response.Partition}");

				response.Success = !ISI.Extensions.Process.WaitForProcessResponse(new ISI.Extensions.Process.ProcessRequest()
				{
					Logger = new AddToLogLogger(request.AddToLog, Logger),
					ProcessExeFullName = "mkfs.ext4",
					Arguments = arguments.ToArray(),
				}).Errored;
			}

			return response;
		}
	}
}