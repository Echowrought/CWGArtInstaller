using System;
using System.IO;

namespace CWGArtInstaller
{
    /// <summary>Reads the files in the project's assets folder, which are embedded inside the .exe.</summary>
    internal static class EmbeddedAssets
    {
        public const string DownloadUrl = "CWGArtInstaller.Assets.download_url.txt";

        public static Stream Open(string resourceName)
        {
            Stream stream = typeof(EmbeddedAssets).Assembly.GetManifestResourceStream(resourceName);
            if (stream == null)
                throw new FileNotFoundException("Embedded asset is missing: " + resourceName);
            return stream;
        }

        public static string ReadText(string resourceName)
        {
            using (var reader = new StreamReader(Open(resourceName)))
                return reader.ReadToEnd();
        }
    }
}
