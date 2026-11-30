using System;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;

namespace CalculateFunding.EndToEnd.Tests.Support
{
    public static class UndoResourceExtensions
    {
        private static readonly Assembly DefaultAssembly = typeof(UndoResourceExtensions).Assembly;

        public static async Task<string> GetEmbeddedResourceFileContents(this string fileName)
        {
            return await DefaultAssembly.GetEmbeddedResourceFileContents(fileName);
        }

        private static async Task<string> GetEmbeddedResourceFileContents(this Assembly assembly, string fileName)
        {
            string resourcePath = $"CalculateFunding.EndToEnd.Tests.Undo.SetUp.Resources.{fileName}";
            
            await using Stream stream = assembly.GetManifestResourceStream(resourcePath);

            if (stream == null)
                throw new InvalidOperationException(
                    $"Could not load manifest resource stream from {assembly.FullName} at requested path {resourcePath}");

            using StreamReader reader = new StreamReader(stream);

            return await reader.ReadToEndAsync();
        }
    }
}