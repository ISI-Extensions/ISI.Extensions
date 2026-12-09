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
using ISI.Extensions.JsonSerialization.Extensions;
using DTOs = ISI.Extensions.TrueNAS.DataTransferObjects.TrueNASApi;
using SerializableDTOs = ISI.Extensions.TrueNAS.SerializableModels.JsonRpc;

namespace ISI.Extensions.TrueNAS
{
	public partial class TrueNASApi
	{
		public async Task<DTOs.CreateIScsiTargetResponse> CreateIScsiTargetAsync(DTOs.CreateIScsiTargetRequest request, System.Threading.CancellationToken cancellationToken = default)
		{
			var response = new DTOs.CreateIScsiTargetResponse();

			using (var trueNASJsonRpcApiWrapper = new TrueNASJsonRpcApiWrapper())
			{
				var trueNASApiUrl = GetTrueNASApiUrl(request);
				var trueNASUserName = GetTrueNASUserName(request);
				var trueNASApiKey = GetTrueNASApiKey(request);

				await trueNASJsonRpcApiWrapper.ExecuteAsync(trueNASApiUrl, trueNASUserName, trueNASApiKey, async trueNASWebSocketApi =>
				{

					var datasetPath = $"{request.PoolName}/{request.TargetName}";

					var poolDatasetCreateRequest = new ISI.Extensions.TrueNAS.SerializableModels.JsonRpc.PoolDatasetCreateVolumeRequest()
					{
						Name = datasetPath,
						VolumeSizeInBytes = 10 * 1024 * 1024,
					};

					//var xxx = JsonSerializer.Serialize(poolDatasetCreateRequest, true);

					//var poolDatasetCreateResponseSerialized = (await trueNASWebSocketApi.PoolDatasetCreateAsync(poolDatasetCreateRequest))?.ToString();
					////poolDatasetCreateResponseSerialized = poolDatasetCreateResponseSerialized.TrimStart("{{").TrimEnd("}}");
					////poolDatasetCreateResponseSerialized = "{" + poolDatasetCreateResponseSerialized + "}";
					//var poolDatasetCreateResponse = JsonSerializer.Deserialize<ISI.Extensions.TrueNAS.SerializableModels.JsonRpc.PoolDatasetCreateResponse>(poolDatasetCreateResponseSerialized);
					var poolDatasetCreateResponse = await trueNASWebSocketApi.PoolDatasetCreateAsync(poolDatasetCreateRequest);


					var iscsiExtentCreateResponse = await trueNASWebSocketApi.IScsiExtentCreateAsync(new()
					{
						Name = $"{request.TargetName}-extent",
						ExtentType = ISI.Extensions.TrueNAS.SerializableModels.JsonRpc.IScsiExtentType.Disk,
						Disk = $"zvol/{datasetPath}",
						BlockSize = ISI.Extensions.Enum<ISI.Extensions.TrueNAS.SerializableModels.JsonRpc.IScsiExtentBlockSize>.ParseAbbreviation(request.BlockSize.GetAbbreviation()),
						Comment = request.Comment,
						InsecureTpc = request.InsecureTpc,
						XenCompatibility = request.XenCompatibility,
						ReportedRpm = ISI.Extensions.Enum<ISI.Extensions.TrueNAS.SerializableModels.JsonRpc.IScsiExtentReportedRpm>.ParseAbbreviation(request.ReportedRpm.GetAbbreviation()),
						ReadOnly = false,
						Enabled = true,
					});


					var iscsiExtentTargetResponse = await trueNASWebSocketApi.IScsiExtentTargetAsync(new()
					{
						Name = request.TargetName,
						Alias = request.TargetName,
						TargetMode = ISI.Extensions.TrueNAS.SerializableModels.JsonRpc.IScsiTargetMode.IScsi,
						Groups = new()
						{
							PortalId = request.PortalId,
							Initiator = request.Initiator,
						},
					});


					var iscsiTargetExtentCreateResponse = await trueNASWebSocketApi.IScsiTargetExtentCreateAsync(new()
					{
						TargetId = iscsiExtentTargetResponse.TargetId,
						ExtentId = iscsiExtentCreateResponse.ExtentId,
					});
				}, cancellationToken);




			}

			return response;
		}
	}
}