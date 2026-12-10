using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace InfiniteRunnerEngine3D.EditorTools
{
    // Presentation and explicit single-property edits only. No manager initialization or save calls.
    internal static class IRE3DConfigurationUI
    {
        internal static readonly string[] AudioGroups = { "All functions", "Movement", "Interaction", "Interface", "Custom or unassigned" };
        internal static int AudioGroup(string name)
        {
            switch (name)
            {
                case "Jump": case "Step": case "Roll": return 1;
                case "GetCoin": case "HitOBJ": case "GetItem": return 2;
                case "Button": return 3;
                default: return 4;
            }
        }

        internal static int AudioFilter(int current)
        {
            bool changed = GUI.changed;
            int result = EditorGUILayout.Popup("View by function", current, AudioGroups);
            GUI.changed = changed;
            EditorGUILayout.HelpBox("View only: stored names, original indices and list order are preserved. Runtime resolves sounds by exact name, not by this display group.", MessageType.None);
            EditorGUILayout.HelpBox("For a stored sound name, use PlayingSound(\"Button\"). PlayingAudioClip expects an AudioClip reference, not the stored name.", MessageType.None);
            return result;
        }

        internal static string AudioDescription(D3SoundManager owner, int index)
        {
            var entry = owner.sound_List[index];
            if (entry == null) return "Empty entry";
            int sameName = 0, sameClip = 0;
            foreach (var other in owner.sound_List)
            {
                if (other == null) continue;
                if (!string.IsNullOrEmpty(entry.soundName) && other.soundName == entry.soundName) sameName++;
                if (entry.audioClip && other.audioClip == entry.audioClip) sameClip++;
            }
            return "Stored index " + index + " · " + AudioGroups[AudioGroup(entry.soundName)] +
                (sameName > 1 ? "\nDuplicate name: runtime uses the first matching entry." : "") +
                (sameClip > 1 ? "\nClip shared by " + sameClip + " entries; replacing this reference does not replace the others." : "") +
                (!entry.audioClip ? "\nNo AudioClip assigned to this entry." : "");
        }

        internal static void ClipInfo(AudioClip clip)
        {
            if (!clip) return;
            EditorGUILayout.LabelField(clip.length.ToString("0.00") + " s · " + clip.channels + " channel(s) · " + clip.frequency + " Hz", EditorStyles.wordWrappedMiniLabel);
            bool changed = GUI.changed;
            if (GUILayout.Button(new GUIContent("Open clip Inspector / native preview", "Use Unity's native AudioClip preview to listen and stop. No scene AudioSource or manager is executed.")))
            {
                Selection.activeObject = clip;
                EditorGUIUtility.PingObject(clip);
                EditorApplication.ExecuteMenuItem("Window/General/Inspector");
            }
            GUI.changed = changed;
        }

        internal static void Field(UnityEngine.Object owner, string path, string label, string tooltip)
        {
            if (!owner) return;
            using (var data = new SerializedObject(owner))
            {
                var field = data.FindProperty(path);
                if (field == null) return;
                using (new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode))
                {
                    EditorGUI.BeginChangeCheck();
                    EditorGUILayout.PropertyField(field, new GUIContent(label, tooltip));
                    if (EditorGUI.EndChangeCheck() && data.ApplyModifiedProperties()) IRE3DEditorSafety.Changed(owner);
                }
            }
        }

        internal static void CompletedText(UnityEngine.Object owner)
        {
            Field(owner, "FinishUpgradeText", "Upgrade complete text", "Displayed by the existing upgrade UI when the maximum is reached. This is presentation text, not a save key.");
        }

        internal static void CurrencyTexts(D3GUIManager owner)
        {
            if (!owner) return;
            IRE3DEditorTheme.PanelHeading("Currency panel text references");
            EditorGUILayout.HelpBox("These Text components show saved coin and life totals. They are separate from the panel GameObjects and from the coins collected during this run. Assign only the intended UI in this context.", MessageType.None);
            Field(owner, "CoinT", "Total coins text", "Text inside the coin panel; not TextCoinCollect, which shows this run's collection.");
            Field(owner, "LifeT", "Saved lives text", "Text inside the lives panel; assigning it does not read or write saved progress.");
        }

        internal static void AudioMissing(D3SoundManager owner, bool gameplay)
        {
            if (!owner || owner.sound_List == null) return;
            var expected = gameplay ? new[] { "GetCoin", "Jump", "HitOBJ", "GetItem", "Step", "Roll", "Button" } : new[] { "Button" };
            var missing = new List<string>();
            foreach (var name in expected)
                if (!owner.sound_List.Exists(e => e != null && e.soundName == name)) missing.Add(name);
            if (missing.Count > 0) EditorGUILayout.HelpBox("Functions without a matching stored name: " + string.Join(", ", missing) + ". Review the existing entries explicitly; this view never renames or inserts sounds.", MessageType.Warning);
        }
    }
}
