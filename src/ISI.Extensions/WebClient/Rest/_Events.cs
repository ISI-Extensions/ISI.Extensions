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
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace ISI.Extensions.WebClient
{
	public partial class Rest
	{
		[ThreadStatic]
		internal static EventHandler _EventHandler = null;

		public delegate void OnExecuteDelegate(Func<string> getCurlCommand);
		public delegate void OnExecutedDelegate(Func<string> getResponse);

		public static EventHandler GetEventHandler()
		{
			return _EventHandler ??= new(() => { _EventHandler = null; });
		}

		public static void SendEventsToLogger()
		{
			var eventHandler = GetEventHandler();

			var logger = (Microsoft.Extensions.Logging.ILogger)null;
			Microsoft.Extensions.Logging.ILogger getLogger()
			{
				return logger ??= ISI.Extensions.ServiceLocator.Current?.GetService<Microsoft.Extensions.Logging.ILogger>();
			}

			eventHandler.OnExecute += getCurlCommand =>
			{
				var curlCommand = getCurlCommand();

				getLogger().LogInformation(curlCommand);
			};

			eventHandler.OnExecuted += getResponse =>
			{
				var response = getResponse();

				getLogger().LogInformation($"Response: {response}");
			};
		}

		public class WebRequestDetails
		{
			public string HttpMethod { get; private set; } = null;
			public Uri Uri { get; private set; } = null;
			public System.Net.WebHeaderCollection Headers { get; private set; } = null;
			public FormDataCollection FormData { get; private set; } = null;
			public string BodyRaw { get; private set; } = null;

			public System.Net.HttpStatusCode StatusCode { get; private set; }

			public System.Exception Exception { get; private set; }

			public string ResponseRaw { get; private set; } = null;
			public System.Net.WebHeaderCollection ResponseHeaders { get; private set; } = null;

			internal void Clear()
			{
				HttpMethod = null;
				Uri = null;
				Headers = null;
				FormData = null;
				BodyRaw = null;

				StatusCode = default;

				Exception = null;

				ResponseRaw = null;
				ResponseHeaders = null;
			}

			internal void SetHttpMethod(string httpMethod)
			{
				HttpMethod = httpMethod;
			}
			internal void SetUri(Uri uri)
			{
				Uri = uri;
			}
			internal void SetHeaders(System.Net.WebHeaderCollection headers)
			{
				Headers = headers;
			}
			internal void SetFormData(FormDataCollection formData)
			{
				FormData = formData;
			}
			internal void SetBodyRaw(string bodyRaw)
			{
				BodyRaw = bodyRaw;
			}

			internal void SetStatusCode(System.Net.HttpStatusCode statusCode)
			{
				StatusCode = statusCode;
			}

			internal void SetException(System.Exception exception)
			{
				Exception = exception;
			}

			internal void SetResponseHeaders(System.Net.WebHeaderCollection responseHeaders)
			{
				ResponseHeaders = responseHeaders;
			}

			internal void SetResponseRaw(string responseRaw)
			{
				ResponseRaw = responseRaw;
			}

			public string GetCurlCommand()
			{
				var cmd = new StringBuilder();

				cmd.Append("curl ");

				if (!string.Equals(HttpMethod, System.Net.WebRequestMethods.Http.Get, StringComparison.InvariantCultureIgnoreCase))
				{
					cmd.Append($"-X {HttpMethod.ToUpper()} ");
				}

				if (Headers != null)
				{
					foreach (var headerKey in Headers.AllKeys)
					{
						cmd.AppendLine($"-H \"{headerKey}: {Headers[headerKey]}\" \\");
					}
				}

				if (FormData != null)
				{
					foreach (var keyValueFormData in FormData.OfType<FormData>())
					{
						if (keyValueFormData.Values.Length == 0)
						{
							cmd.AppendLine($"-d {keyValueFormData.Key} \\");
						}
						else if (keyValueFormData.Values.Length == 1)
						{
							cmd.AppendLine($"-d {keyValueFormData.Key}={keyValueFormData.Value} \\");
						}
						else if (keyValueFormData.Values.Length > 1)
						{
							foreach (var value in keyValueFormData.Values)
							{
								cmd.AppendLine($"-d {keyValueFormData.Key}[]={value} \\");
							}
						}
					}
				}

				if (!string.IsNullOrWhiteSpace(BodyRaw))
				{
					cmd.AppendLine($"-d \"{BodyRaw}\" \\");
				}

				cmd.AppendLine($"{Uri.ToString()} \\");

				return cmd.ToString().TrimEnd(' ', '\\', '\r', '\n');
			}

			internal string GetResponse()
			{
				return ResponseRaw;
			}
		}

		public class EventHandler : IDisposable
		{
			public WebRequestDetails WebRequestDetails { get; }

			public event OnExecuteDelegate OnExecute = null;
			public event OnExecutedDelegate OnExecuted = null;

			private readonly Action _closeEventHandler;

			public EventHandler(Action closeEventHandler)
			{
				_closeEventHandler = closeEventHandler;
				WebRequestDetails = new();
			}

			internal void Execute()
			{
				OnExecute?.Invoke(WebRequestDetails.GetCurlCommand);
			}

			internal void Executed()
			{
				OnExecuted?.Invoke(WebRequestDetails.GetResponse);
			}

			public void Dispose()
			{
				_closeEventHandler?.Invoke();
			}
		}
	}
}