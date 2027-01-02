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
using NUnit.Framework;

namespace ISI.Extensions.Tests
{
	[TestFixture]
	public class FileCleaner_Tests
	{
		[Test]
		public void Remove_cr_Test()
		{
			var fullname = @"\\isinynas01\nfs-hyper-dataset\nginx-reverse-proxy-data\cloud-init\user-data";

			var content = System.IO.File.ReadAllText(fullname);

			var originalFileSize = content.Length;

			content = content.Replace("\r\n", "\n").Replace("\r", "\n");

			var transformedFileSize = content.Length;

			System.IO.File.Delete(fullname);

			System.IO.File.WriteAllText(fullname, content);
		}


		[Test]
		public void DeleteNotUsedFiles_Test()
		{
			var doNotDeleteFileNames = new HashSet<string>(StringComparer.InvariantCultureIgnoreCase);

			doNotDeleteFileNames.Add("update.asp");
			doNotDeleteFileNames.Add(".asp");

			var files = new Dictionary<string, string>(StringComparer.InvariantCultureIgnoreCase);

			var rootDirectory = @"P:\P-Waste";

			foreach (var subDirectory in new [] { "App", "Shared" })
			{
				var directory = System.IO.Path.Combine(rootDirectory, subDirectory);

				foreach (var fullName in System.IO.Directory.EnumerateFiles(directory, "*", System.IO.SearchOption.AllDirectories))
				{
					files.Add(fullName, System.IO.File.ReadAllText(fullName));
				}
			}

			var filesToDelete = new HashSet<string>(StringComparer.InvariantCultureIgnoreCase);

			var keepLooking = true;

			while (keepLooking)
			{
				keepLooking = false;

				foreach (var fullName in files.Keys.Where(fullName => !doNotDeleteFileNames.Contains(System.IO.Path.GetFileName(fullName))))
				{
					var fileName = System.IO.Path.GetFileName(fullName);

					if (!files.Where(file => !string.Equals(file.Key, fullName, StringComparison.InvariantCultureIgnoreCase)).Any(file => file.Value.IndexOf(fileName, StringComparison.InvariantCultureIgnoreCase) >= 0))
					{
						filesToDelete.Add(fullName);
						keepLooking = true;
					}
				}

				foreach (var fileToDelete in filesToDelete)
				{
					files.Remove(fileToDelete);
				}
			}

			foreach (var fileToDelete in filesToDelete)
			{
				System.IO.File.Delete(fileToDelete);
			}
		}
	}
}
