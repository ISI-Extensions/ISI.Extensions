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
					var iscsiGlobalConfig = await trueNASWebSocketApi.IScsiGlobalConfigAsync();

					var iscsiPortalListenIpChoices = await trueNASWebSocketApi.IScsiPortalListenIpChoicesAsync();

					var iscsiPortals = await trueNASWebSocketApi.IScsiPortalQueryAsync(new object[0], new());

					var iscsiPortal = iscsiPortals.NullCheckedFirstOrDefault(iscsiPortal => iscsiPortal.Listeners.NullCheckedAny(listener => string.Equals(listener.IpAddress, request.PortalIpAddress, StringComparison.InvariantCultureIgnoreCase)));

					iscsiPortal ??= await trueNASWebSocketApi.IScsiPortalCreateAsync(new()
					{
						Listeners =
						[
							new()
							{
								IpAddress = request.PortalIpAddress,
							}
						],
						Comment = request.TargetName,
					});



					var outerPoolDatasetPath = $"{request.PoolName}/{request.TargetName}";

					var outerPoolDatasets = await trueNASWebSocketApi.PoolDatasetQueryAsync(new object[0], new());

					var outerPoolDataset = outerPoolDatasets.NullCheckedFirstOrDefault(poolDataset => string.Equals(poolDataset.DatasetId, outerPoolDatasetPath, StringComparison.InvariantCulture));

					outerPoolDataset ??= await trueNASWebSocketApi.PoolDatasetCreateAsync(new ISI.Extensions.TrueNAS.SerializableModels.JsonRpc.PoolDatasetCreateFileSystemRequest()
					{
						Name = outerPoolDatasetPath,
					});


					var poolDatasetPath = $"{outerPoolDatasetPath}/{request.TargetName}";

					var poolDatasets = await trueNASWebSocketApi.PoolDatasetQueryAsync(new object[0], new());

					var poolDataset = poolDatasets.NullCheckedFirstOrDefault(poolDataset => string.Equals(poolDataset.DatasetId, poolDatasetPath, StringComparison.InvariantCulture));

					response.DatasetAlreadyExist = (poolDataset != null);

					if (poolDataset == null)
					{
						var volumeBlockSize = request.BlockSize.GetAbbreviation().ToLong();
						var volumeSizeInMegaBytesX = request.VolumeSizeInBytes % volumeBlockSize;
						var volumeSizeInMegaBytes = (((request.VolumeSizeInBytes - volumeSizeInMegaBytesX) / volumeBlockSize) + (volumeSizeInMegaBytesX > 0 ? 1 : 0)) * volumeBlockSize;

						poolDataset = await trueNASWebSocketApi.PoolDatasetCreateAsync(new ISI.Extensions.TrueNAS.SerializableModels.JsonRpc.PoolDatasetCreateVolumeRequest()
						{
							Name = poolDatasetPath,
							VolumeSizeInBytes = volumeSizeInMegaBytes,
							VolumeBlockSize = ISI.Extensions.Enum<ISI.Extensions.TrueNAS.SerializableModels.JsonRpc.PoolDatasetVolumeBlockSize>.Parse(request.BlockSize.GetAbbreviation()),
						});
					}




					var extentName = $"{request.TargetName}-extent";

					var iscsiExtents = await trueNASWebSocketApi.IScsiExtentQueryAsync(new object[0], new());

					var iscsiExtent = iscsiExtents.NullCheckedFirstOrDefault(iscsiExtent => string.Equals(iscsiExtent.Name, extentName, StringComparison.InvariantCulture));

					response.ExtentAlreadyExist = (iscsiExtent != null);

					iscsiExtent ??= await trueNASWebSocketApi.IScsiExtentCreateAsync(new()
					{
						Name = extentName,
						ExtentType = ISI.Extensions.TrueNAS.SerializableModels.JsonRpc.IScsiExtentType.Disk,
						Disk = $"zvol/{poolDatasetPath}",
						BlockSize = ISI.Extensions.Enum<ISI.Extensions.TrueNAS.SerializableModels.JsonRpc.IScsiExtentBlockSize>.ParseAbbreviation(request.BlockSize.GetAbbreviation()),
						Comment = request.Comment,
						InsecureTpc = request.InsecureTpc,
						XenCompatibility = request.XenCompatibility,
						ReportedRpm = ISI.Extensions.Enum<ISI.Extensions.TrueNAS.SerializableModels.JsonRpc.IScsiExtentReportedRpm>.ParseAbbreviation(request.ReportedRpm.GetAbbreviation()),
						ReadOnly = false,
						Enabled = true,
					});






					var iscsiTargets = await trueNASWebSocketApi.IScsiTargetQueryAsync(new object[0], new());

					var iscsiTarget = iscsiTargets.NullCheckedFirstOrDefault(iscsiTarget => string.Equals(iscsiTarget.Name, request.TargetName, StringComparison.InvariantCultureIgnoreCase));

					response.TargetAlreadyExist = (iscsiTarget != null);

					iscsiTarget ??= await trueNASWebSocketApi.IScsiTargetCreateAsync(new()
					{
						Name = request.TargetName,
						Alias = request.TargetName,
						TargetMode = ISI.Extensions.TrueNAS.SerializableModels.JsonRpc.IScsiTargetMode.IScsi,
						Groups = [new()
						{
							PortalId = iscsiPortal.PortalId,
							Initiator = request.Initiator,
						},]
					});






					var iscsiTargetExtents = await trueNASWebSocketApi.IScsiTargetExtentQueryAsync(new object[0], new());

					var iscsiTargetExtent = iscsiTargetExtents.NullCheckedFirstOrDefault(iscsiTargetExtent => (iscsiTargetExtent.TargetId == iscsiTarget.TargetId) && (iscsiTargetExtent.ExtentId == iscsiExtent.ExtentId));

					response.TargetIqnAlreadyExist = (iscsiTargetExtent != null);

					iscsiTargetExtent  ??= await trueNASWebSocketApi.IScsiTargetExtentCreateAsync(new()
					{
						TargetId = iscsiTarget.TargetId,
						ExtentId = iscsiExtent.ExtentId,
					});

					response.PortalListenIpChoices = iscsiPortalListenIpChoices.ToNullCheckedArray(portalListenIpChoice => portalListenIpChoice.Value);

					response.TargetIqn = $"{iscsiGlobalConfig.BaseName}:{request.TargetName}";
					response.DatasetPath = poolDatasetPath;
					response.TargetId = iscsiTarget.TargetId;
					response.ExtentId = iscsiExtent.ExtentId;
				}, cancellationToken);
			}

			return response;
		}
	}
}