#if UNITY_EDITOR_WIN
using System;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using UnityEditor;

namespace SantaEndlessRunner.Editor
{
    // Product display names select a different PlayerPrefs registry namespace in Windows Editor.
    // Copy missing values verbatim, including Unity's eight-byte float representation.
    public static class SantaEditorPreferences
    {
        const string LegacyPath = @"Software\Unity\UnityEditor\DefaultCompany\SheruKiAseiTesi";
        const string Product = "Santa Endless Runner";

        [MenuItem("Tools/Santa Endless Runner/Import Legacy Editor Preferences (Copy Missing)")]
        public static void ImportLegacyEditorPreferences()
        {
            int copied = Migrate();
            UnityEngine.Debug.Log("Imported " + copied + " missing legacy Editor preferences. Existing destination values were preserved.");
        }

        public static int Migrate()
        {
            if (PlayerSettings.productName != Product || PlayerSettings.companyName != "DefaultCompany") return 0;
            string targetPath = @"Software\Unity\UnityEditor\" + PlayerSettings.companyName + @"\" + Product;
            return CopyMissingValues(LegacyPath, targetPath);
        }

        // Explicit, injectable Editor utility; no automatic domain-load or Play-mode hook.
        // Callers may supply isolated namespaces to verify raw type preservation safely.
        public static int CopyMissingValues(string sourcePath, string targetPath)
        {
            if (string.IsNullOrEmpty(sourcePath) || string.IsNullOrEmpty(targetPath) ||
                string.Equals(sourcePath, targetPath, StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Distinct source and destination registry namespaces are required.");
            using (var source = Registry.CurrentUser.OpenSubKey(sourcePath))
            {
                if (source == null) return 0;
                using (var target = Registry.CurrentUser.CreateSubKey(targetPath))
                {
                    int copied = 0;
                    foreach (string name in source.GetValueNames())
                    {
                        uint kind, count = 0;
                        int existing = RegQueryValueEx(target.Handle.DangerousGetHandle(), name, IntPtr.Zero, out kind, null, ref count);
                        if (existing != 2) continue; // Never overwrite an existing value or ignore an access error.
                        count = 0;
                        int error = RegQueryValueEx(source.Handle.DangerousGetHandle(), name, IntPtr.Zero, out kind, null, ref count);
                        if (error != 0) throw new InvalidOperationException("Cannot size legacy Editor preference: " + error);
                        byte[] bytes = new byte[count];
                        error = RegQueryValueEx(source.Handle.DangerousGetHandle(), name, IntPtr.Zero, out kind, bytes, ref count);
                        if (error != 0) throw new InvalidOperationException("Cannot read legacy Editor preference: " + error);
                        error = RegSetValueEx(target.Handle.DangerousGetHandle(), name, 0, kind, bytes, count);
                        if (error != 0) throw new InvalidOperationException("Cannot migrate Editor preference: " + error);
                        copied++;
                    }
                    return copied;
                }
            }
        }

        [DllImport("advapi32.dll", EntryPoint = "RegQueryValueExW", CharSet = CharSet.Unicode)]
        static extern int RegQueryValueEx(IntPtr key, string name, IntPtr reserved, out uint kind, byte[] data, ref uint count);

        [DllImport("advapi32.dll", EntryPoint = "RegSetValueExW", CharSet = CharSet.Unicode)]
        static extern int RegSetValueEx(IntPtr key, string name, uint reserved, uint kind, byte[] data, uint count);
    }
}
#endif
