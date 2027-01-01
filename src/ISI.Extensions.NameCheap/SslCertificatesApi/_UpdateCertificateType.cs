#region Copyright & License
/*
Copyright (c) 2027, Integrated Solutions, Inc.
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
using ISI.Extensions.NameCheap.Extensions;
using DTOs = ISI.Extensions.NameCheap.DataTransferObjects.SslCertificatesApi;
using SerializableModels = ISI.Extensions.NameCheap.SerializableModels.SslCertificatesApi;

namespace ISI.Extensions.NameCheap
{
	public partial class SslCertificatesApi
	{
		private NameCheapSslCertificateType UpdateCertificateType(NameCheapSslCertificateType certificateType)
		{
			switch (certificateType)
			{
				case NameCheapSslCertificateType.PositiveSSL:
				case NameCheapSslCertificateType.EssentialSSL:
					return NameCheapSslCertificateType.StandardSSL_SSLcom;

				case NameCheapSslCertificateType.InstantSSL:
				case NameCheapSslCertificateType.InstantSSLPro:
				case NameCheapSslCertificateType.PremiumSSL:
					return NameCheapSslCertificateType.HighAssuranceSSL_SSLcom;

				case NameCheapSslCertificateType.EV_SSL:
					return NameCheapSslCertificateType.EV_SSL_SSLcom;

				case NameCheapSslCertificateType.PositiveSSLWildcard:
				case NameCheapSslCertificateType.EssentialSSLWildcard:
					return NameCheapSslCertificateType.StandardWildcardSSL_SSLcom;

				case NameCheapSslCertificateType.PremiumSSLWildcard:
					return NameCheapSslCertificateType.OV_WildcardSSL_SSLcom;

				case NameCheapSslCertificateType.PositiveSSLMultiDomain:
					return NameCheapSslCertificateType.SANCertificateSSL_SSLcom;

				case NameCheapSslCertificateType.MultiDomainSSL:
				case NameCheapSslCertificateType.UnifiedCommunications:
					return NameCheapSslCertificateType.OV_MultiDomainSSL_SSLcom;

				case NameCheapSslCertificateType.EV_MultiDomainSSL:
					return NameCheapSslCertificateType.EV_MultiDomainSSL_SSLcom;

			}

			return certificateType;
		}
	}
}