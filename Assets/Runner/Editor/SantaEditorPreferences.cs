#if UNITY_EDITOR_WIN
using System;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using UnityEditor;

namespace SantaEndlessRunner.Editor
{
    // Product display names select a different PlayerPrefs registry namespace in Windows Editor.
    // Copy missing values verbatim, including Unity's eight-byte float representation.
    [InitializeOnLoad]
    public static class SantaEditorPreferences
    {
        const string LegacyPath = @"Software\Unity\UnityEditor\DefaultCompany\SheruKiAseiTesi";
        const string Product = "Santa Endless Runner";

        static SantaEditorPreferences() => EditorApplication.delayCall += CopyMissingLegacyValues;

        static void CopyMissingLegacyValues() => Migrate();

        public static int Migrate()
        {
            if (PlayerSettings.productName != Product || PlayerSettings.companyName != "DefaultCompany") return 0;
            string targetPath = @"Software\Unity\UnityEditor\" + PlayerSettings.companyName + @"\" + Product;
            using (var source = Registry.CurrentUser.OpenSubKey(LegacyPath))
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
