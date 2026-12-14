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
using System.Text;
using ISI.Extensions.Extensions;

namespace ISI.Extensions
{
	public class Bytes(long value)
	{
		public long Value { get; } = value;
		public float KiloBytes => (float)Value / 1024;
		public float MegaBytes => (float)Value / 1048576;
		public float GigaBytes => (float)Value / 1073741824;
		public float TeraBytes => (float)Value / 1099511627776;

		public static Bytes FromKiloBytes(int kiloBytes) => kiloBytes * 1024;
		public static Bytes FromMegaBytes(int megaBytes) => megaBytes * 1048576;
		public static Bytes FromGigaBytes(int gigaBytes) => gigaBytes * 1073741824;
		public static Bytes FromTeraBytes(int teraBytes) => teraBytes * 1099511627776;

		public static Bytes Parse(string value)
		{
			if (TryParse(value, out var bytes))
			{
				return bytes;
			}

			return null;
		}

		public string Formatted()
		{
			var teraBytes = TeraBytes;
			if (teraBytes > 1)
			{
				return $"{teraBytes:F1}TB";
			}

			var gigaBytes = GigaBytes;
			if (gigaBytes > 1)
			{
				return $"{gigaBytes:F1}GB";
			}

			var megaBytes = MegaBytes;
			if (megaBytes > 1)
			{
				return $"{megaBytes:F1}MB";
			}

			var kiloBytes = KiloBytes;
			if (kiloBytes > 1)
			{
				return $"{kiloBytes:F1}KB";
			}

			return $"{Value:N}B";
		}

		public static bool TryParse(string value, out Bytes bytes)
		{
			value = (value ?? string.Empty).Trim();

			if (!string.IsNullOrWhiteSpace(value))
			{
				bool tryParse(string key, Func<int, Bytes> converter, out Bytes parsedBytes)
				{
					if (value.EndsWith(key, StringComparison.CurrentCultureIgnoreCase))
					{
						var intValue = value.TrimEnd(key).Trim().ToIntNullable();

						if (intValue.HasValue)
						{
							parsedBytes = converter(intValue.Value);
							return true;
						}
					}

					parsedBytes = null;
					return false;
				}

				if (tryParse("TB", FromTeraBytes, out bytes) || tryParse("T", FromTeraBytes, out bytes))
				{
					return true;
				}
				if (tryParse("GB", FromGigaBytes, out bytes) || tryParse("G", FromGigaBytes, out bytes))
				{
					return true;
				}
				if (tryParse("MB", FromMegaBytes, out bytes) || tryParse("M", FromMegaBytes, out bytes))
				{
					return true;
				}
				if (tryParse("KB", FromKiloBytes, out bytes) || tryParse("K", FromKiloBytes, out bytes))
				{
					return true;
				}
				if (value.EndsWith("B", StringComparison.CurrentCultureIgnoreCase))
				{
					var intValue = value.TrimEnd("B").Trim().ToIntNullable();

					if (intValue.HasValue)
					{
						bytes = new Bytes(intValue.Value);
						return true;
					}
				}
				else
				{
					var intValue = value.ToIntNullable();

					if (intValue.HasValue)
					{
						bytes = new Bytes(intValue.Value);
						return true;
					}
				}
			}

			bytes = null;
			return false;
		}

		public override string ToString() => Formatted();

		public static implicit operator Bytes(long value) => new(value);
		public static implicit operator Bytes(string value) => Parse(value);
	}
}
