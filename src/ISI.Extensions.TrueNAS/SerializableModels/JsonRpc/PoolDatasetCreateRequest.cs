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
	public interface IPoolDatasetCreateRequest
	{
	}

	[DataContract]
	public class PoolDatasetCreateVolumeRequest : IPoolDatasetCreateRequest
	{
		[DataMember(Name = "name", EmitDefaultValue = false)]
		public string Name { get; set; }

		[DataMember(Name = "comments", EmitDefaultValue = false)]
		public string Comments { get; set; }

		[DataMember(Name = "sync", EmitDefaultValue = false)]
		public string __SynchronousWriteBehavior { get => SynchronousWriteBehavior.GetAbbreviation(); set => SynchronousWriteBehavior = ISI.Extensions.Enum<PoolDatasetSynchronousWriteBehavior>.Parse(value); }
		[IgnoreDataMember]
		public PoolDatasetSynchronousWriteBehavior SynchronousWriteBehavior { get; set; }

		[DataMember(Name = "snapdev", EmitDefaultValue = false)]
		public string __VolumeSnapshotVisibility { get => VolumeSnapshotVisibility.GetAbbreviation(); set => VolumeSnapshotVisibility = ISI.Extensions.Enum<PoolDatasetVolumeSnapshotVisibility>.Parse(value); }
		[IgnoreDataMember]
		public PoolDatasetVolumeSnapshotVisibility VolumeSnapshotVisibility { get; set; }

		[DataMember(Name = "compression", EmitDefaultValue = false)]
		public string __Compression { get => Compression.GetAbbreviation(); set => Compression = ISI.Extensions.Enum<PoolDatasetCompression>.Parse(value); }
		[IgnoreDataMember]
		public PoolDatasetCompression Compression { get; set; }

		[DataMember(Name = "exec", EmitDefaultValue = false)]
		public string __PoolDatasetExecution { get => PoolDatasetExecution.GetAbbreviation(); set => PoolDatasetExecution = ISI.Extensions.Enum<PoolDatasetExecution>.Parse(value); }
		[IgnoreDataMember]
		public PoolDatasetExecution PoolDatasetExecution { get; set; }

		[DataMember(Name = "managedby", EmitDefaultValue = false)]
		public string ManagedBy { get; set; }

		[DataMember(Name = "quota_warning", EmitDefaultValue = false)]
		public object __QuotaWarning { get => (QuotaWarning.HasValue ? QuotaWarning.Value : "INHERIT"); set => QuotaWarning = $"{value}".ToIntNullable(); }
		[IgnoreDataMember]
		public int? QuotaWarning { get; set; }

		[DataMember(Name = "quota_critical", EmitDefaultValue = false)]
		public object __QuotaCritical { get => (QuotaCritical.HasValue ? QuotaCritical.Value : "INHERIT"); set => QuotaCritical = $"{value}".ToIntNullable(); }
		[IgnoreDataMember]
		public int? QuotaCritical { get; set; }

		[DataMember(Name = "refquota_warning", EmitDefaultValue = false)]
		public object __RefQuotaWarning { get => (RefQuotaWarning.HasValue ? RefQuotaWarning.Value : "INHERIT"); set => RefQuotaWarning = $"{value}".ToIntNullable(); }
		[IgnoreDataMember]
		public int? RefQuotaWarning { get; set; }

		[DataMember(Name = "refquota_critical", EmitDefaultValue = false)]
		public object __RefQuotaCritical { get => (RefQuotaCritical.HasValue ? RefQuotaCritical.Value : "INHERIT"); set => RefQuotaCritical = $"{value}".ToIntNullable(); }
		[IgnoreDataMember]
		public int? RefQuotaCritical { get; set; }

		[DataMember(Name = "reservation", EmitDefaultValue = false)]
		public long Reservation { get; set; }

		[DataMember(Name = "refreservation", EmitDefaultValue = false)]
		public int RefReservation { get; set; }

		[DataMember(Name = "special_small_block_size", EmitDefaultValue = false)]
		public object __SpecialSmallBlockSize { get => (SpecialSmallBlockSize.HasValue ? SpecialSmallBlockSize.Value : "INHERIT"); set => SpecialSmallBlockSize = $"{value}".ToIntNullable(); }
		[IgnoreDataMember]
		public int? SpecialSmallBlockSize { get; set; }

		[DataMember(Name = "copies", EmitDefaultValue = false)]
		public object __Copies { get => (Copies.HasValue ? Copies.Value : "INHERIT"); set => Copies = $"{value}".ToIntNullable(); }
		[IgnoreDataMember]
		public int? Copies { get; set; }

		[DataMember(Name = "snapdir", EmitDefaultValue = false)]
		public string __SnapShotVisibility { get => SnapShotVisibility.GetAbbreviation(); set => SnapShotVisibility = ISI.Extensions.Enum<PoolDatasetSnapShotVisibility>.Parse(value); }
		[IgnoreDataMember]
		public PoolDatasetSnapShotVisibility SnapShotVisibility { get; set; }

		[DataMember(Name = "deduplication", EmitDefaultValue = false)]
		public string __Deduplication { get => Deduplication.GetAbbreviation(); set => Deduplication = ISI.Extensions.Enum<PoolDatasetDeduplication>.Parse(value); }
		[IgnoreDataMember]
		public PoolDatasetDeduplication Deduplication { get; set; }

		[DataMember(Name = "checksum", EmitDefaultValue = false)]
		public string __Checksum { get => Checksum.GetAbbreviation(); set => Checksum = ISI.Extensions.Enum<PoolDatasetChecksum>.Parse(value); }
		[IgnoreDataMember]
		public PoolDatasetChecksum Checksum { get; set; }

		[DataMember(Name = "readonly", EmitDefaultValue = false)]
		public string __ReadOnly { get => ReadOnly.GetAbbreviation(); set => ReadOnly = ISI.Extensions.Enum<PoolDatasetReadOnly>.Parse(value); }
		[IgnoreDataMember]
		public PoolDatasetReadOnly ReadOnly { get; set; }

		[DataMember(Name = "share_type", EmitDefaultValue = false)]
		public string __ShareType { get => ShareType.GetAbbreviation(); set => ShareType = ISI.Extensions.Enum<PoolDatasetShareType>.Parse(value); }
		[IgnoreDataMember]
		public PoolDatasetShareType ShareType { get; set; }

		[DataMember(Name = "encryption_options", EmitDefaultValue = false)]
		public Newtonsoft.Json.Linq.JArray __EncryptionOptions
		{
			get
			{
				if (InheritEncryption)
				{
					return null;
				}

				var encryptionOptions = new Dictionary<string, object>();

				encryptionOptions.Add("generate_key", EncryptionOptions.GenerateKey);
				encryptionOptions.Add("pbkdf2iters", EncryptionOptions.Pbkdf2iters);
				encryptionOptions.Add("algorithm", EncryptionOptions.Algorithm.GetAbbreviation());
				encryptionOptions.Add("passphrase", EncryptionOptions.PassPhrase);
				encryptionOptions.Add("key", EncryptionOptions.Key);

				return new Newtonsoft.Json.Linq.JArray(encryptionOptions.Select(kvp => new Newtonsoft.Json.Linq.JObject(new Newtonsoft.Json.Linq.JProperty(kvp.Key, kvp.Value))));
			}
			set
			{
				EncryptionOptions = new();

				if (value != null)
				{
					var keyValues = value
						.Children<Newtonsoft.Json.Linq.JObject>()
						.SelectMany(jObject => jObject.Properties())
						.ToDictionary(prop => prop.Name, prop => prop.Value, StringComparer.InvariantCultureIgnoreCase);

					if (keyValues.TryGetValue("generate_key", out var generateKeyValue))
					{
						EncryptionOptions.GenerateKey = $"{generateKeyValue}".ToBoolean();
					}
					if (keyValues.TryGetValue("Pbkdf2iters", out var pbkdf2itersKeyValue))
					{
						EncryptionOptions.Pbkdf2iters = $"{pbkdf2itersKeyValue}".ToLong();
					}
					if (keyValues.TryGetValue("algorithm", out var algorithmKeyValue))
					{
						EncryptionOptions.Algorithm = ISI.Extensions.Enum<PoolDatasetEncryptionAlgorithm>.Parse($"{algorithmKeyValue}");
					}
					if (keyValues.TryGetValue("passphrase", out var passPhraseValue))
					{
						EncryptionOptions.PassPhrase = $"{passPhraseValue}";
					}
					if (keyValues.TryGetValue("key", out var keyValue))
					{
						EncryptionOptions.Key = $"{keyValue}";
					}
				}
			}
		}
		[IgnoreDataMember]
		public PoolDatasetCreateRequestEncryptionOptions EncryptionOptions { get; set; } = new();

		[DataMember(Name = "encryption", EmitDefaultValue = false)]
		public bool Encryption { get; set; }

		[DataMember(Name = "inherit_encryption", EmitDefaultValue = false)]
		public bool InheritEncryption { get; set; } = true;

		[DataMember(Name = "user_properties", EmitDefaultValue = false)]
		public Dictionary<string, string> UserProperties { get; set; }

		[DataMember(Name = "create_ancestors", EmitDefaultValue = false)]
		public bool CreateAncestors { get; set; }

		[DataMember(Name = "type", EmitDefaultValue = false)]
		public string __DatasetType { get => DatasetType.GetAbbreviation(); set => DatasetType = ISI.Extensions.Enum<PoolDatasetType>.Parse(value); }
		[IgnoreDataMember]
		public PoolDatasetType DatasetType { get; set; } = PoolDatasetType.Volume;

		[DataMember(Name = "force_size", EmitDefaultValue = false)]
		public bool ForceSize { get; set; }

		[DataMember(Name = "sparse", EmitDefaultValue = false)]
		public bool Sparse { get; set; }

		[DataMember(Name = "volsize", EmitDefaultValue = false)]
		public long VolumeSizeInBytes { get; set; }

		[DataMember(Name = "volblocksize", EmitDefaultValue = false)]
		public string __VolumeBlockSize { get => VolumeBlockSize.GetAbbreviation(); set => VolumeBlockSize = ISI.Extensions.Enum<PoolDatasetVolumeBlockSize>.Parse(value); }
		[IgnoreDataMember]
		public PoolDatasetVolumeBlockSize VolumeBlockSize { get; set; }
	}

	[DataContract]
	public class PoolDatasetCreateFileSystemRequest : IPoolDatasetCreateRequest
	{
		[DataMember(Name = "name", EmitDefaultValue = false)]
		public string Name { get; set; }

		[DataMember(Name = "comments", EmitDefaultValue = false)]
		public string Comments { get; set; }

		[DataMember(Name = "sync", EmitDefaultValue = false)]
		public string __SynchronousWriteBehavior { get => SynchronousWriteBehavior.GetAbbreviation(); set => SynchronousWriteBehavior = ISI.Extensions.Enum<PoolDatasetSynchronousWriteBehavior>.Parse(value); }
		[IgnoreDataMember]
		public PoolDatasetSynchronousWriteBehavior SynchronousWriteBehavior { get; set; }

		[DataMember(Name = "snapdev", EmitDefaultValue = false)]
		public string __VolumeSnapshotVisibility { get => VolumeSnapshotVisibility.GetAbbreviation(); set => VolumeSnapshotVisibility = ISI.Extensions.Enum<PoolDatasetVolumeSnapshotVisibility>.Parse(value); }
		[IgnoreDataMember]
		public PoolDatasetVolumeSnapshotVisibility VolumeSnapshotVisibility { get; set; }

		[DataMember(Name = "compression", EmitDefaultValue = false)]
		public string __Compression { get => Compression.GetAbbreviation(); set => Compression = ISI.Extensions.Enum<PoolDatasetCompression>.Parse(value); }
		[IgnoreDataMember]
		public PoolDatasetCompression Compression { get; set; }

		[DataMember(Name = "exec", EmitDefaultValue = false)]
		public string __PoolDatasetExecution { get => PoolDatasetExecution.GetAbbreviation(); set => PoolDatasetExecution = ISI.Extensions.Enum<PoolDatasetExecution>.Parse(value); }
		[IgnoreDataMember]
		public PoolDatasetExecution PoolDatasetExecution { get; set; }

		[DataMember(Name = "managedby", EmitDefaultValue = false)]
		public string ManagedBy { get; set; }

		[DataMember(Name = "quota_warning", EmitDefaultValue = false)]
		public object __QuotaWarning { get => (QuotaWarning.HasValue ? QuotaWarning.Value : "INHERIT"); set => QuotaWarning = $"{value}".ToIntNullable(); }
		[IgnoreDataMember]
		public int? QuotaWarning { get; set; }

		[DataMember(Name = "quota_critical", EmitDefaultValue = false)]
		public object __QuotaCritical { get => (QuotaCritical.HasValue ? QuotaCritical.Value : "INHERIT"); set => QuotaCritical = $"{value}".ToIntNullable(); }
		[IgnoreDataMember]
		public int? QuotaCritical { get; set; }

		[DataMember(Name = "refquota_warning", EmitDefaultValue = false)]
		public object __RefQuotaWarning { get => (RefQuotaWarning.HasValue ? RefQuotaWarning.Value : "INHERIT"); set => RefQuotaWarning = $"{value}".ToIntNullable(); }
		[IgnoreDataMember]
		public int? RefQuotaWarning { get; set; }

		[DataMember(Name = "refquota_critical", EmitDefaultValue = false)]
		public object __RefQuotaCritical { get => (RefQuotaCritical.HasValue ? RefQuotaCritical.Value : "INHERIT"); set => RefQuotaCritical = $"{value}".ToIntNullable(); }
		[IgnoreDataMember]
		public int? RefQuotaCritical { get; set; }

		[DataMember(Name = "reservation", EmitDefaultValue = false)]
		public long DiskSpaceGuaranteedInBytes { get; set; }

		[DataMember(Name = "refreservation", EmitDefaultValue = false)]
		public int RefReservation { get; set; }

		[DataMember(Name = "special_small_block_size", EmitDefaultValue = false)]
		public object __SpecialSmallBlockSize { get => (SpecialSmallBlockSize.HasValue ? SpecialSmallBlockSize.Value : "INHERIT"); set => SpecialSmallBlockSize = $"{value}".ToIntNullable(); }
		[IgnoreDataMember]
		public int? SpecialSmallBlockSize { get; set; }

		[DataMember(Name = "copies", EmitDefaultValue = false)]
		public object __Copies { get => (Copies.HasValue ? Copies.Value : "INHERIT"); set => Copies = $"{value}".ToIntNullable(); }
		[IgnoreDataMember]
		public int? Copies { get; set; }

		[DataMember(Name = "snapdir", EmitDefaultValue = false)]
		public string __SnapShotVisibility { get => SnapShotVisibility.GetAbbreviation(); set => SnapShotVisibility = ISI.Extensions.Enum<PoolDatasetSnapShotVisibility>.Parse(value); }
		[IgnoreDataMember]
		public PoolDatasetSnapShotVisibility SnapShotVisibility { get; set; }

		[DataMember(Name = "deduplication", EmitDefaultValue = false)]
		public string __Deduplication { get => Deduplication.GetAbbreviation(); set => Deduplication = ISI.Extensions.Enum<PoolDatasetDeduplication>.Parse(value); }
		[IgnoreDataMember]
		public PoolDatasetDeduplication Deduplication { get; set; }

		[DataMember(Name = "checksum", EmitDefaultValue = false)]
		public string __Checksum { get => Checksum.GetAbbreviation(); set => Checksum = ISI.Extensions.Enum<PoolDatasetChecksum>.Parse(value); }
		[IgnoreDataMember]
		public PoolDatasetChecksum Checksum { get; set; }

		[DataMember(Name = "readonly", EmitDefaultValue = false)]
		public string __ReadOnly { get => ReadOnly.GetAbbreviation(); set => ReadOnly = ISI.Extensions.Enum<PoolDatasetReadOnly>.Parse(value); }
		[IgnoreDataMember]
		public PoolDatasetReadOnly ReadOnly { get; set; }

		[DataMember(Name = "share_type", EmitDefaultValue = false)]
		public string __ShareType { get => ShareType.GetAbbreviation(); set => ShareType = ISI.Extensions.Enum<PoolDatasetShareType>.Parse(value); }
		[IgnoreDataMember]
		public PoolDatasetShareType ShareType { get; set; }

		[DataMember(Name = "encryption_options", EmitDefaultValue = false)]
		public Newtonsoft.Json.Linq.JArray __EncryptionOptions
		{
			get
			{
				if (InheritEncryption)
				{
					return null;
				}

				var encryptionOptions = new Dictionary<string, object>();

				encryptionOptions.Add("generate_key", EncryptionOptions.GenerateKey);
				encryptionOptions.Add("pbkdf2iters", EncryptionOptions.Pbkdf2iters);
				encryptionOptions.Add("algorithm", EncryptionOptions.Algorithm.GetAbbreviation());
				encryptionOptions.Add("passphrase", EncryptionOptions.PassPhrase);
				encryptionOptions.Add("key", EncryptionOptions.Key);

				return new Newtonsoft.Json.Linq.JArray(encryptionOptions.Select(kvp => new Newtonsoft.Json.Linq.JObject(new Newtonsoft.Json.Linq.JProperty(kvp.Key, kvp.Value))));
			}
			set
			{
				EncryptionOptions = new();

				if (value != null)
				{
					var keyValues = value
						.Children<Newtonsoft.Json.Linq.JObject>()
						.SelectMany(jObject => jObject.Properties())
						.ToDictionary(prop => prop.Name, prop => prop.Value, StringComparer.InvariantCultureIgnoreCase);

					if (keyValues.TryGetValue("generate_key", out var generateKeyValue))
					{
						EncryptionOptions.GenerateKey = $"{generateKeyValue}".ToBoolean();
					}
					if (keyValues.TryGetValue("Pbkdf2iters", out var pbkdf2itersKeyValue))
					{
						EncryptionOptions.Pbkdf2iters = $"{pbkdf2itersKeyValue}".ToLong();
					}
					if (keyValues.TryGetValue("algorithm", out var algorithmKeyValue))
					{
						EncryptionOptions.Algorithm = ISI.Extensions.Enum<PoolDatasetEncryptionAlgorithm>.Parse($"{algorithmKeyValue}");
					}
					if (keyValues.TryGetValue("passphrase", out var passPhraseValue))
					{
						EncryptionOptions.PassPhrase = $"{passPhraseValue}";
					}
					if (keyValues.TryGetValue("key", out var keyValue))
					{
						EncryptionOptions.Key = $"{keyValue}";
					}
				}
			}
		}
		[IgnoreDataMember]
		public PoolDatasetCreateRequestEncryptionOptions EncryptionOptions { get; set; } = new();

		[DataMember(Name = "encryption", EmitDefaultValue = false)]
		public bool Encryption { get; set; }

		[DataMember(Name = "inherit_encryption", EmitDefaultValue = false)]
		public bool InheritEncryption { get; set; } = true;

		[DataMember(Name = "user_properties", EmitDefaultValue = false)]
		public Dictionary<string, string> UserProperties { get; set; }

		[DataMember(Name = "create_ancestors", EmitDefaultValue = false)]
		public bool CreateAncestors { get; set; }

		[DataMember(Name = "type", EmitDefaultValue = false)]
		public string __DatasetType { get => DatasetType.GetAbbreviation(); set => DatasetType = ISI.Extensions.Enum<PoolDatasetType>.Parse(value); }
		[IgnoreDataMember]
		public PoolDatasetType DatasetType { get; set; } = PoolDatasetType.FileSystem;

		[DataMember(Name = "aclmode", EmitDefaultValue = false)]
		public string __AclMode { get => AclMode.GetAbbreviation(); set => AclMode = ISI.Extensions.Enum<PoolDatasetAclMode>.Parse(value); }
		[IgnoreDataMember]
		public PoolDatasetAclMode AclMode { get; set; }

		[DataMember(Name = "acltype", EmitDefaultValue = false)]
		public string __AclType { get => AclType.GetAbbreviation(); set => AclType = ISI.Extensions.Enum<PoolDatasetAclType>.Parse(value); }
		[IgnoreDataMember]
		public PoolDatasetAclType AclType { get; set; }

		[DataMember(Name = "atime", EmitDefaultValue = false)]
		public string __AccessTime { get => AccessTime.GetAbbreviation(); set => AccessTime = ISI.Extensions.Enum<PoolDatasetAccessTime>.Parse(value); }
		[IgnoreDataMember]
		public PoolDatasetAccessTime AccessTime { get; set; }

		[DataMember(Name = "casesensitivity", EmitDefaultValue = false)]
		public string __CaseSensitivity { get => CaseSensitivity.GetAbbreviation(); set => CaseSensitivity = ISI.Extensions.Enum<PoolDatasetCaseSensitivity>.Parse(value); }
		[IgnoreDataMember]
		public PoolDatasetCaseSensitivity CaseSensitivity { get; set; }

		[DataMember(Name = "quota", EmitDefaultValue = false)]
		public int? Quota { get; set; }

		[DataMember(Name = "refquota", EmitDefaultValue = false)]
		public int? RefQuota { get; set; }

		[DataMember(Name = "recordsize", EmitDefaultValue = false)]
		public string RecordSize { get; set; }
	}

	public class PoolDatasetCreateRequestEncryptionOptions
	{
		public bool GenerateKey { get; set; }
		public long Pbkdf2iters { get; set; } = 350000;
		public PoolDatasetEncryptionAlgorithm Algorithm { get; set; } = PoolDatasetEncryptionAlgorithm.AES_256_GCM;
		public string PassPhrase { get; set; }
		public string Key { get; set; }
	}

	public enum PoolDatasetCaseSensitivity
	{
		[ISI.Extensions.Enum("Inherit", "INHERIT")] Inherit,
		[ISI.Extensions.Enum("Sensitive", "SENSITIVE")] Sensitive,
		[ISI.Extensions.Enum("Insensitive", "INSENSITIVE")] Insensitive,
	}

	public enum PoolDatasetAccessTime
	{
		[ISI.Extensions.Enum("Inherit", "INHERIT")] Inherit,
		[ISI.Extensions.Enum("On", "ON")] On,
		[ISI.Extensions.Enum("Off", "OFF")] Off,
	}

	public enum PoolDatasetAclType
	{
		[ISI.Extensions.Enum("Inherit", "INHERIT")] Inherit,
		[ISI.Extensions.Enum("Off", "OFF")] Off,
		[ISI.Extensions.Enum("NFSV4", "NFSV4")] NFSV4,
		[ISI.Extensions.Enum("POSIX", "POSIX")] POSIX,
	}

	public enum PoolDatasetAclMode
	{
		[ISI.Extensions.Enum("Inherit", "INHERIT")] Inherit,
		[ISI.Extensions.Enum("Pass Through", "PASSTHROUGH")] PassThrough,
		[ISI.Extensions.Enum("Restricted", "RESTRICTED")] Restricted,
		[ISI.Extensions.Enum("Discard", "DISCARD")] Discard,
	}

	public enum PoolDatasetType
	{
		[ISI.Extensions.Enum("File System", "FILESYSTEM")] FileSystem,
		[ISI.Extensions.Enum("Volume", "VOLUME")] Volume,
	}

	public enum PoolDatasetVolumeBlockSize
	{
		[ISI.Extensions.Enum("128K", "128K", ["131072", "131,072"])] _128K,
		[ISI.Extensions.Enum("64K", "64K", ["65536", "65,536"])] _64K,
		[ISI.Extensions.Enum("32K", "32K", ["32768", "32,768"])] _32K,
		[ISI.Extensions.Enum("16K", "16K", ["16384", "16,384"])] _16K,
		[ISI.Extensions.Enum("8K", "8K", ["8192", "8,192"])] _8K,
		[ISI.Extensions.Enum("4K", "4K", ["4096", "4,096"])] _4K,
		[ISI.Extensions.Enum("2K", "2K", ["2048", "2,048"])] _2K,
		[ISI.Extensions.Enum("1K", "1K", ["1024", "1,024"])] _1K,
		[ISI.Extensions.Enum("512B", "512B")] _512B,
		[ISI.Extensions.Enum("512", "512")] _512,
	}

	public enum PoolDatasetEncryptionAlgorithm
	{
		[ISI.Extensions.Enum("AES-256-GCM", "AES-256-GCM")] AES_256_GCM,
		[ISI.Extensions.Enum("AES-192-GCM", "AES-192-GCM")] AES_192_GCM,
		[ISI.Extensions.Enum("AES-128-GCM", "AES-128-GCM")] AES_128_GCM,
		[ISI.Extensions.Enum("AES-256-CCM", "AES-256-CCM")] AES_256_CCM,
		[ISI.Extensions.Enum("AES-192-CCM", "AES-192-CCM")] AES_192_CCM,
		[ISI.Extensions.Enum("AES-128-CCM", "AES-128-CCM")] AES_128_CCM,
	}

	public enum PoolDatasetShareType
	{
		[ISI.Extensions.Enum("Generic", "GENERIC")] Generic,
		[ISI.Extensions.Enum("MultiProtocol", "MULTIPROTOCOL")] MultiProtocol,
		[ISI.Extensions.Enum("NFS", "NFS")] NFS,
		[ISI.Extensions.Enum("SMB", "SMB")] SMB,
		[ISI.Extensions.Enum("Apps", "APPS")] Apps,
	}

	public enum PoolDatasetReadOnly
	{
		[ISI.Extensions.Enum("Inherit", "INHERIT")] Inherit,
		[ISI.Extensions.Enum("On", "ON")] On,
		[ISI.Extensions.Enum("Off", "OFF")] Off,
	}

	public enum PoolDatasetChecksum
	{
		[ISI.Extensions.Enum("Inherit", "INHERIT")] Inherit,
		[ISI.Extensions.Enum("On", "ON")] On,
		[ISI.Extensions.Enum("Off", "OFF")] Off,
		[ISI.Extensions.Enum("Fletcher2", "FLETCHER2")] Fletcher2,
		[ISI.Extensions.Enum("Fletcher4", "FLETCHER4")] Fletcher4,
		[ISI.Extensions.Enum("Sha256", "SHA256")] Sha256,
		[ISI.Extensions.Enum("Sha512", "SHA512")] Sha512,
		[ISI.Extensions.Enum("SKEIN", "SKEIN")] SKEIN,
		[ISI.Extensions.Enum("EDONR", "EDONR")] EDONR,
		[ISI.Extensions.Enum("Blake3", "BLAKE3")] Blake3,
	}

	public enum PoolDatasetDeduplication
	{
		[ISI.Extensions.Enum("Inherit", "INHERIT")] Inherit,
		[ISI.Extensions.Enum("On", "ON")] On,
		[ISI.Extensions.Enum("Verify", "VERIFY")] Verify,
		[ISI.Extensions.Enum("Off", "OFF")] Off,
	}

	public enum PoolDatasetSnapShotVisibility
	{
		[ISI.Extensions.Enum("Inherit", "INHERIT")] Inherit,
		[ISI.Extensions.Enum("Disabled", "DISABLED")] Disabled,
		[ISI.Extensions.Enum("Visible", "VISIBLE")] Visible,
		[ISI.Extensions.Enum("Hidden", "HIDDEN")] Hidden,
	}

	public enum PoolDatasetExecution
	{
		[ISI.Extensions.Enum("Inherit", "INHERIT")] Inherit,
		[ISI.Extensions.Enum("On", "ON")] On,
		[ISI.Extensions.Enum("Off", "OFF")] Off,
	}

	public enum PoolDatasetCompression
	{
		[ISI.Extensions.Enum("Inherit", "INHERIT")] Inherit,
		[ISI.Extensions.Enum("On", "ON")] On,
		[ISI.Extensions.Enum("Off", "OFF")] Off,
		[ISI.Extensions.Enum("LZ4", "LZ4")] LZ4,
		[ISI.Extensions.Enum("GZip", "GZIP")] GZip,
		[ISI.Extensions.Enum("GZip-1", "GZIP-1")] GZip_1,
		[ISI.Extensions.Enum("GZip-9", "GZIP-9")] GZip_9,
		[ISI.Extensions.Enum("ZLE", "ZLE")] ZLE,
		[ISI.Extensions.Enum("LZJB", "LZJB")] LZJB,
		[ISI.Extensions.Enum("ZStd", "ZSTD")] ZStd,
		[ISI.Extensions.Enum("ZStd-1", "ZSTD-1")] ZStd_1,
		[ISI.Extensions.Enum("ZStd-2", "ZSTD-2")] ZStd_2,
		[ISI.Extensions.Enum("ZStd-3", "ZSTD-3")] ZStd_3,
		[ISI.Extensions.Enum("ZStd-4", "ZSTD-4")] ZStd_4,
		[ISI.Extensions.Enum("ZStd-5", "ZSTD-5")] ZStd_5,
		[ISI.Extensions.Enum("ZStd-6", "ZSTD-6")] ZStd_6,
		[ISI.Extensions.Enum("ZStd-7", "ZSTD-7")] ZStd_7,
		[ISI.Extensions.Enum("ZStd-8", "ZSTD-8")] ZStd_8,
		[ISI.Extensions.Enum("ZStd-9", "ZSTD-9")] ZStd_9,
		[ISI.Extensions.Enum("ZStd-10", "ZSTD-10")] ZStd_10,
		[ISI.Extensions.Enum("ZStd-11", "ZSTD-11")] ZStd_11,
		[ISI.Extensions.Enum("ZStd-12", "ZSTD-12")] ZStd_12,
		[ISI.Extensions.Enum("ZStd-13", "ZSTD-13")] ZStd_13,
		[ISI.Extensions.Enum("ZStd-14", "ZSTD-14")] ZStd_14,
		[ISI.Extensions.Enum("ZStd-15", "ZSTD-15")] ZStd_15,
		[ISI.Extensions.Enum("ZStd-16", "ZSTD-16")] ZStd_16,
		[ISI.Extensions.Enum("ZStd-17", "ZSTD-17")] ZStd_17,
		[ISI.Extensions.Enum("ZStd-18", "ZSTD-18")] ZStd_18,
		[ISI.Extensions.Enum("ZStd-19", "ZSTD-19")] ZStd_19,
		[ISI.Extensions.Enum("ZStd-Fast", "ZSTD-FAST")] ZStd_Fast,
		[ISI.Extensions.Enum("ZStd-Fast-1", "ZSTD-FAST-1")] ZStd_Fast_1,
		[ISI.Extensions.Enum("ZStd-Fast-2", "ZSTD-FAST-2")] ZStd_Fast_2,
		[ISI.Extensions.Enum("ZStd-Fast-3", "ZSTD-FAST-3")] ZStd_Fast_3,
		[ISI.Extensions.Enum("ZStd-Fast-4", "ZSTD-FAST-4")] ZStd_Fast_4,
		[ISI.Extensions.Enum("ZStd-Fast-5", "ZSTD-FAST-5")] ZStd_Fast_5,
		[ISI.Extensions.Enum("ZStd-Fast-6", "ZSTD-FAST-6")] ZStd_Fast_6,
		[ISI.Extensions.Enum("ZStd-Fast-7", "ZSTD-FAST-7")] ZStd_Fast_7,
		[ISI.Extensions.Enum("ZStd-Fast-8", "ZSTD-FAST-8")] ZStd_Fast_8,
		[ISI.Extensions.Enum("ZStd-Fast-9", "ZSTD-FAST-9")] ZStd_Fast_9,
		[ISI.Extensions.Enum("ZStd-Fast-10", "ZSTD-FAST-10")] ZStd_Fast_10,
		[ISI.Extensions.Enum("ZStd-Fast-20", "ZSTD-FAST-20")] ZStd_Fast_20,
		[ISI.Extensions.Enum("ZStd-Fast-30", "ZSTD-FAST-30")] ZStd_Fast_30,
		[ISI.Extensions.Enum("ZStd-Fast-40", "ZSTD-FAST-40")] ZStd_Fast_40,
		[ISI.Extensions.Enum("ZStd-Fast-50", "ZSTD-FAST-50")] ZStd_Fast_50,
		[ISI.Extensions.Enum("ZStd-Fast-60", "ZSTD-FAST-60")] ZStd_Fast_60,
		[ISI.Extensions.Enum("ZStd-Fast-70", "ZSTD-FAST-70")] ZStd_Fast_70,
		[ISI.Extensions.Enum("ZStd-Fast-80", "ZSTD-FAST-80")] ZStd_Fast_80,
		[ISI.Extensions.Enum("ZStd-Fast-90", "ZSTD-FAST-90")] ZStd_Fast_90,
		[ISI.Extensions.Enum("ZStd-Fast-100", "ZSTD-FAST-100")] ZStd_Fast_100,
		[ISI.Extensions.Enum("ZStd-Fast-500", "ZSTD-FAST-500")] ZStd_Fast_500,
		[ISI.Extensions.Enum("ZStd-Fast-1000", "ZSTD-FAST-1000")] ZStd_Fast_1000,
	}

	public enum PoolDatasetSynchronousWriteBehavior
	{
		[ISI.Extensions.Enum("Inherit", "INHERIT")] Inherit,
		[ISI.Extensions.Enum("Standard", "STANDARD")] Standard,
		[ISI.Extensions.Enum("Always", "ALWAYS")] Always,
		[ISI.Extensions.Enum("Disabled", "DISABLED")] Disabled,
	}

	public enum PoolDatasetVolumeSnapshotVisibility
	{
		[ISI.Extensions.Enum("Inherit", "INHERIT")] Inherit,
		[ISI.Extensions.Enum("Hidden", "HIDDEN")] Hidden,
		[ISI.Extensions.Enum("Visible", "VISIBLE")] Visible,
	}
}