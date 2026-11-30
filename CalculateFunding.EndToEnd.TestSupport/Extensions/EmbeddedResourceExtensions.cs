using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;

namespace CalculateFunding.EndToEnd.TestSupport.Extensions
{
    public static class EmbeddedResourceExtensions
    {
        public static string GetEmbeddedResourceFileContents(this Assembly assembly, string resourcePath)
        {
            using (Stream stream = assembly.GetManifestResourceStream(resourcePath))
            {
                if (stream == null)
                    throw new InvalidOperationException(
                        $"Could not load manifest resource stream from {assembly.FullName} at requested path {resourcePath}");

                using (StreamReader reader = new StreamReader(stream))
                {
                    return reader.ReadToEnd();
                }
            }
        }

        public static byte[] GetEmbeddedResourceFileContentsByteArray(this Assembly assembly, string resourcePath)
        {
            using (Stream stream = assembly.GetManifestResourceStream(resourcePath))
            {
                if (stream == null)
                    throw new InvalidOperationException(
                        $"Could not load manifest resource stream from {assembly.FullName} at requested path {resourcePath}");

                using (MemoryStream ms = new MemoryStream())
                {
                    stream.CopyTo(ms);
                    return ms.ToArray();
                }
            }
        }
    }
}
