using System;
using Microsoft.Win32;

namespace CWGArtInstaller
{
    /// <summary>Reads and sets HKCU\Software\Blizzard Entertainment\Warcraft III\Allow Local Files.</summary>
    internal static class LocalFilesRegistry
    {
        private const string WarcraftKey = @"Software\Blizzard Entertainment\Warcraft III";
        private const string AllowLocalFilesValue = "Allow Local Files";

        public static bool IsEnabled() => ReadValue() == 1;

        public static int? ReadValue()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(WarcraftKey))
                    return key?.GetValue(AllowLocalFilesValue) is int value ? value : (int?)null;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Writes "Allow Local Files" directly to the registry (no .reg file or reg.exe) and verifies it.
        /// Same as the .reg content:
        ///   [HKEY_CURRENT_USER\Software\Blizzard Entertainment\Warcraft III]
        ///   "Allow Local Files"=dword:0000000X
        /// </summary>
        /// <param name="value">1 = enable local files (install), 0 = disable (uninstall).</param>
        public static void SetValue(int value)
        {
            // CreateSubKey opens the key for writing, or creates it if Warcraft III never wrote it.
            using (RegistryKey key = Registry.CurrentUser.CreateSubKey(WarcraftKey))
            {
                if (key == null)
                    throw new InvalidOperationException(
                        @"Could not open HKEY_CURRENT_USER\" + WarcraftKey + " for writing.");

                key.SetValue(AllowLocalFilesValue, value, RegistryValueKind.DWord);
            }

            if (ReadValue() != value)
                throw new InvalidOperationException(
                    $"The \"{AllowLocalFilesValue}\" registry value could not be set to {value}.");
        }
    }
}
