using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace InfiniteRunnerEngine3D.EditorTools
{
    // Immutable observations: diagnostics never apply properties or invoke runtime methods.
    internal sealed class IRE3DFinding
    {
        internal MessageType Severity;
        internal Object Owner, Resource;
        internal string Property, Message, Location, AssetPath, SourceId;
        internal IRE3DFinding(Object owner, string property, string message, MessageType severity, Object resource = null, string sourceId = null)
        {
            Owner = owner; Property = property; Message = message; Severity = severity; Resource = resource;
            SourceId = sourceId ?? (owner ? GlobalObjectId.GetGlobalObjectIdSlow(owner).ToString() : "");
            var component = owner as Component;
            var go = owner as GameObject ?? component?.gameObject;
            AssetPath = AssetDatabase.GetAssetPath(owner);
            if (go && string.IsNullOrEmpty(AssetPath)) AssetPath = go.scene.path;
            Location = go ? go.scene.name + " / " + AnimationUtility.CalculateTransformPath(go.transform, null) +
                (component ? " / " + component.GetType().Name : "") : owner ? owner.name : "Unavailable";
        }
        internal Object ResolveOwner()
        {
            if (Owner && !(Owner is SceneAsset)) return Owner;
            // Global IDs resolve loaded objects only; this does not open or save a scene.
            if (GlobalObjectId.TryParse(SourceId, out var id))
            {
                var resolved = GlobalObjectId.GlobalObjectIdentifierToObjectSlow(id);
                if (resolved) return resolved;
            }
            return Owner;
        }
    }

    internal sealed class IRE3DDiagnosticReport
    {
        internal readonly List<IRE3DFinding> Findings = new List<IRE3DFinding>();
        internal readonly List<string> Coverage = new List<string>();
        private readonly Dictionary<Object, string> sourceIds = new Dictionary<Object, string>();
        internal Func<string, float, bool> CancelProgress;
        internal void Pulse(string message, float progress)
        {
            if (CancelProgress != null && CancelProgress(message, progress)) throw new OperationCanceledException("Analysis cancelled; no data was changed.");
        }
        internal void Add(Object owner, string path, string message, MessageType severity = MessageType.Info, Object resource = null)
        {
            string id = "";
            if (owner && !sourceIds.TryGetValue(owner, out id)) sourceIds[owner] = id = GlobalObjectId.GetGlobalObjectIdSlow(owner).ToString();
            Findings.Add(new IRE3DFinding(owner, path, message, severity, resource, id));
            if (Findings.Count % 64 == 0) Pulse("Inspecting references: " + Findings.Count + " observations", 0.8f);
        }
    }

    internal static class IRE3DDiagnostics
    {
        internal static readonly Type[] Managers = { typeof(D3TitleCharacter), typeof(D3GameController), typeof(D3GUIManager),
            typeof(D3SoundManager), typeof(D3LevelSystemManager), typeof(D3ADSManager), typeof(D3ShopCharacter), typeof(D3PatternSystem), typeof(D3GameAttribute) };

        internal static List<MonoBehaviour> Components(IEnumerable<GameObject> roots)
            => roots.Where(r => r).SelectMany(r => r.GetComponentsInChildren<MonoBehaviour>(true))
                .Where(c => c && (c.GetType().Name.StartsWith("D3", StringComparison.Ordinal) || c is DemoGotoScene)).Distinct().ToList();

        internal static IRE3DDiagnosticReport Analyze(GameObject root, SceneAsset sceneAsset, Scene loadedScene, bool catalog, D3GameController comparison, Func<string, float, bool> cancelProgress = null)
        {
            var report = new IRE3DDiagnosticReport { CancelProgress = cancelProgress };
            Scene preview = default;
            try
            {
                report.Pulse("Reading selected scope", 0.05f);
                GameObject[] roots;
                if (root) roots = new[] { root };
                else
                {
                    var scene = loadedScene;
                    if (sceneAsset)
                    {
                        string path = AssetDatabase.GetAssetPath(sceneAsset);
                        scene = SceneManager.GetSceneByPath(path);
                        if (!scene.IsValid() || !scene.isLoaded)
                        {
                            // Preview scenes do not replace the open scene setup or save dirty scenes.
                            preview = EditorSceneManager.OpenPreviewScene(path);
                            scene = preview;
                        }
                    }
                    if (!scene.IsValid() || !scene.isLoaded) throw new InvalidOperationException("Select an available scene or root.");
                    roots = scene.GetRootGameObjects();
                    report.Coverage.Add("Scene: " + scene.path + (preview.IsValid() ? " (saved version, preview)" : " (loaded, including unsaved values)"));
                }
                foreach (var item in roots) report.Coverage.Add("Root: " + item.name + " — " + (EditorUtility.IsPersistent(item) ? AssetDatabase.GetAssetPath(item) : item.scene.name));
                var components = Components(roots);
                report.Pulse("Inspecting " + components.Count + " components (including inactive objects)", 0.2f);
                foreach (var component in components.Where(c => c is D3ShopCharacter || c is D3PatternSystem || c is D3GameController))
                    report.Coverage.Add("Catalog: " + component.GetType().Name + " / " + AnimationUtility.CalculateTransformPath(component.transform, null));
                if (catalog) Catalog(components, report, comparison);
                else Health(roots, components, report);
                report.Coverage.Add("Excluded: other roots/scenes, unrelated prefabs, dynamic loading, saved games and external store configuration. No global unused-entry claim is made.");
                if (preview.IsValid())
                    foreach (var finding in report.Findings)
                    {
                        // Preview objects cease to exist on close. Retain the exact path and select the scene asset instead.
                        if (finding.Owner is Component c && c.gameObject.scene == preview || finding.Owner is GameObject g && g.scene == preview)
                            finding.Owner = sceneAsset;
                        if (finding.Resource is Component rc && rc.gameObject.scene == preview || finding.Resource is GameObject rg && rg.scene == preview)
                            finding.Resource = null;
                    }
                report.Pulse("Analysis complete", 1f);
                report.CancelProgress = null;
                return report;
            }
            finally { if (preview.IsValid()) EditorSceneManager.ClosePreviewScene(preview); }
        }

        internal static void Health(GameObject[] roots, List<MonoBehaviour> components, IRE3DDiagnosticReport report)
        {
            foreach (var go in roots.SelectMany(r => r.GetComponentsInChildren<Transform>(true)).Select(t => t.gameObject))
                if (GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(go) > 0)
                    report.Add(go, "m_Component", "Missing script component.", MessageType.Error);
            foreach (var type in Managers)
            {
                var matches = components.Where(c => type.IsInstanceOfType(c)).ToArray();
                foreach (var match in matches)
                    report.Add(match, "", type.Name + (match.gameObject.activeInHierarchy ? " (active)" : " (inactive; included in analysis)") +
                        (matches.Length > 1 ? ". Multiple candidates in the selected scope; no manager was selected automatically. Review activation and singleton lifetimes." : ". Detected in selected scope."),
                        matches.Length > 1 ? MessageType.Warning : MessageType.Info);
            }
            foreach (var owner in components)
            {
                report.Pulse("Scene Health: " + owner.name, 0.5f);
                foreach (string path in IRE3DEditorSafety.MissingReferences(owner))
                {
                    string explanation = IRE3DEditorSafety.ContextMessage(owner, path);
                    report.Add(owner, path, explanation, explanation.StartsWith("Required:") ? MessageType.Error : MessageType.Info);
                }
                using (var so = new SerializedObject(owner))
                {
                    var it = so.GetIterator();
                    while (it.Next(true))
                    {
                        if (it.propertyType == SerializedPropertyType.ObjectReference && it.objectReferenceValue is Component target &&
                            !EditorUtility.IsPersistent(target) && target.gameObject.scene != owner.gameObject.scene)
                            report.Add(owner, it.propertyPath, "Reference crosses scene boundaries: " + target.gameObject.scene.name + ". Check additive loading and object lifetime.", MessageType.Warning, target);
                        if (it.propertyType == SerializedPropertyType.String &&
                            ((owner is D3TitleCharacter && it.propertyPath == "GameScene") ||
                             (owner is D3LevelSystemManager && it.propertyPath.EndsWith(".LevelScene")) ||
                             (owner is D3GameAttribute && it.propertyPath == "SceneTitleToload") ||
                             (owner is DemoGotoScene && it.propertyPath == "NameScene") || it.propertyPath == "levelName"))
                        {
                            bool enabled = !(owner is D3LevelSystemManager levels) || levels.EnabledLevelSystem;
                            if (owner is D3TitleCharacter sceneTitle)
                            {
                                var levelContext = sceneTitle.LevelSystemManager ? sceneTitle.LevelSystemManager : IRE3DEditorSafety.Unique<D3LevelSystemManager>(sceneTitle);
                                // Runtime chooses the level manager's enabled flag before the direct GameScene route.
                                if (levelContext && levelContext.EnabledLevelSystem) enabled = false;
                            }
                            SceneDestination(owner, it.propertyPath, it.stringValue, enabled, report);
                        }
                    }
                }
                if (owner is D3GameController game)
                {
                    if (!game.patSysm) report.Add(game, "patSysm", "Game generation requires a Pattern System.", MessageType.Error);
                    if (!game.cameraFol) report.Add(game, "cameraFol", "Game camera link is missing.", MessageType.Error);
                    if (game.playerPref == null || game.playerPref.Count == 0) report.Add(game, "playerPref", "No player prefabs are configured.", MessageType.Error);
                    if (game.EnableADSOnScene) Require<D3ADSManager>(game, "EnableADSOnScene", report);
                    Require<D3GUIManager>(game, "", report); Require<D3SoundManager>(game, "", report);
                }
                if (owner is D3TitleCharacter title)
                {
                    Require<D3ShopCharacter>(title, "ShopGui", report); Require<D3SoundManager>(title, "", report);
                    if (title.EnableADSOnScene) Require<D3ADSManager>(title, "EnableADSOnScene", report);
                    if (title.LevelSystemManager && title.EnabledLevelSystem != title.LevelSystemManager.EnabledLevelSystem)
                        report.Add(title, "LevelSystemManager", "Title and linked level manager disagree about EnabledLevelSystem. Runtime StartGame reads the manager flag.", MessageType.Warning, title.LevelSystemManager);
                }
                if (owner is D3ControlScene control) SceneDestination(control, "LoadScene() [hard-coded destination]", "Shop", true, report);
                if (owner is D3ADSManager ads)
                {
                    if (!ads.EnableUnityADS && ((ads.TitleScene && ads.TitleScene.EnableADSOnScene) || (ads.GameScene && ads.GameScene.EnableADSOnScene)))
                        report.Add(ads, "EnableUnityADS", "The Ads manager is disabled while a linked scene requests Ads.", MessageType.Warning);
                    if (ads.EnableUnityADS && (string.IsNullOrWhiteSpace(ads.UNITY_ADSID_ANDROID) || string.IsNullOrWhiteSpace(ads.UNITY_ADSID_IOS)))
                        report.Add(ads, "UNITY_ADSID_ANDROID / UNITY_ADSID_IOS", "A platform Game ID is empty. Configure IDs for the platforms you intend to support; no SDK or ad request is executed.", MessageType.Warning);
                }
                if (owner is D3PatternSystem pattern)
                    foreach (var path in IRE3DPatternSafety.Issues(pattern))
                        report.Add(pattern, path, "Invalid pattern dimensions, resource reference or 1-based index. Inspect this field in the pattern editor.", MessageType.Error);
            }
        }

        private static void Require<T>(Component owner, string property, IRE3DDiagnosticReport report) where T : Component
        {
            var values = IRE3DEditorSafety.Candidates<T>(owner);
            if (values.Length != 1) report.Add(owner, property, typeof(T).Name + ": " + values.Length +
                " candidates in the Phase 1 hierarchy/scene context. " + (values.Length == 0 ? "Check the required system." : "Choose the intended context in the existing inspector."), MessageType.Warning);
        }

        internal static void SceneDestination(Object owner, string property, string destination, bool enabled, IRE3DDiagnosticReport report)
        {
            var matches = EditorBuildSettings.scenes.Where(s => s.enabled &&
                (s.path == destination || Path.GetFileNameWithoutExtension(s.path) == destination || s.path.Replace(".unity", "") == destination)).ToArray();
            if (string.IsNullOrWhiteSpace(destination) || matches.Length != 1)
                report.Add(owner, property, !enabled ? "This route is disabled or bypassed by the configured level system. Destination is not uniquely enabled: " + destination :
                    "Destination is empty, disabled, absent or ambiguous in the enabled scene configuration: " + destination,
                    enabled ? MessageType.Error : MessageType.Info);
        }

        internal static void Catalog(List<MonoBehaviour> components, IRE3DDiagnosticReport report, D3GameController comparison)
        {
            var characters = new HashSet<D3Controller>();
            foreach (var game in components.OfType<D3GameController>().Concat(comparison ? new[] {comparison} : Array.Empty<D3GameController>()).Distinct())
            {
                report.Coverage.Add("Player catalog: " + game.name + " / " + game.gameObject.scene.name);
                if (game.playerPref == null || game.playerPref.Count == 0) report.Add(game, "playerPref", "Player catalog is empty.", MessageType.Warning);
                if (game.playerPref != null) for (int i = 0; i < game.playerPref.Count; i++)
                {
                    var player = game.playerPref[i];
                    report.Add(game, "playerPref.Array.data[" + i + "]", "Character ID " + i + " → " + (player ? player.name : "missing prefab"), player ? MessageType.Info : MessageType.Error, player);
                    if (player) characters.Add(player);
                }
            }
            foreach (var shop in components.OfType<D3ShopCharacter>())
            {
                report.Pulse("Catalog: " + shop.name, 0.4f);
                if (shop.ListItemShop == null || shop.ListItemShop.Count == 0) { report.Add(shop, "ListItemShop", "Shop catalog is empty.", MessageType.Warning); continue; }
                var codes = shop.ListItemShop.Where(i => i != null)
                    .GroupBy(i => i.ProductCode ?? "", StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.Count());
                for (int n = 0; n < shop.ListItemShop.Count; n++)
                {
                    var item = shop.ListItemShop[n]; string path = "ListItemShop.Array.data[" + n + "]";
                    if (item == null) { report.Add(shop, path, "Empty product entry.", MessageType.Error); continue; }
                    report.Add(shop, path, item.Name + " | " + item.TypeItem + " | ID " + item.ID + " | " + item.ProductType + " | " + item.ProductCode +
                        ". Character/hoverboard progress key: Name + ID; selection IDs are persisted. Values are not changed.", MessageType.Info, item.OnlyForCharacterTypeAddPrefab ? (Object)item.OnlyForCharacterTypeAddPrefab : item.Image);
                    if (item.ProductType != D3ItemShop.D3ProductType.VirtualMoney &&
                        (string.IsNullOrWhiteSpace(item.ProductCode) || codes[item.ProductCode ?? ""] > 1))
                        report.Add(shop, path + ".ProductCode", "Real-money product code is empty or shared with another entry in this shop (including virtual products). Runtime registration deduplicates codes and purchase lookup uses the first matching item.", MessageType.Error);
                    if (item.OnlyForCharacterTypeAddPrefab) characters.Add(item.OnlyForCharacterTypeAddPrefab);
                    if (item.TypeItem == D3ItemShop.TypeItemShop.Character)
                    {
                        if (!item.OnlyForCharacterTypeAddPrefab) report.Add(shop, path + ".OnlyForCharacterTypeAddPrefab", "Character product needs a prefab.", MessageType.Error);
                        if (!comparison) report.Add(shop, path + ".ID", "Select a game catalog explicitly to verify this persisted character ID. No cross-scene pairing was assumed.");
                        else if (item.ID < 0 || comparison.playerPref == null || item.ID >= comparison.playerPref.Count)
                            report.Add(shop, path + ".ID", "ID is outside the explicitly selected player catalog.", MessageType.Error, comparison);
                        else if (comparison.playerPref[item.ID] != item.OnlyForCharacterTypeAddPrefab)
                            report.Add(shop, path + ".ID", "The explicitly selected game maps this ID to a different prefab.", MessageType.Warning, comparison.playerPref[item.ID]);
                    }
                    if (item.TypeItem == D3ItemShop.TypeItemShop.HoverBoard)
                    {
                        if (!comparison) report.Add(shop, path + ".ID", "Select a game catalog to check this hoverboard ID against its character lists.");
                        else foreach (var player in comparison.playerPref ?? new List<D3Controller>()) if (player)
                        {
                            if (item.ID < 0 || player.HoverBoardList == null || item.ID >= player.HoverBoardList.Count || !player.HoverBoardList[item.ID])
                                report.Add(shop, path + ".ID", "Hoverboard ID has no valid entry on " + player.name + ".", MessageType.Error, player);
                            else report.Add(shop, path + ".ID", "Hoverboard product → " + player.name + " / HoverBoardList[" + item.ID + "]", MessageType.Info, player.HoverBoardList[item.ID]);
                        }
                    }
                }
            }
            foreach (var player in characters.Concat(components.OfType<D3Controller>()).Distinct())
            {
                report.Coverage.Add("Character / hoverboard catalog: " + player.name + " — " + AssetDatabase.GetAssetPath(player));
                if (player.HoverBoardList == null || player.HoverBoardList.Count == 0) report.Add(player, "HoverBoardList", "Hoverboard catalog is empty; check whether this character uses that feature.");
                else for (int i = 0; i < player.HoverBoardList.Count; i++)
                    report.Add(player, "HoverBoardList.Array.data[" + i + "]", "Hoverboard ID " + i, player.HoverBoardList[i] ? MessageType.Info : MessageType.Warning, player.HoverBoardList[i]);
            }
            foreach (var pattern in components.OfType<D3PatternSystem>())
            {
                report.Pulse("Pattern links: " + pattern.name, 0.7f);
                foreach (var path in IRE3DPatternSafety.Issues(pattern)) report.Add(pattern, path, "Invalid pattern list, reference or resource index.", MessageType.Error);
                using (var so = new SerializedObject(pattern))
                {
                    var it = so.GetIterator();
                    while (it.Next(true))
                    {
                        string path = it.propertyPath;
                        if (it.propertyType == SerializedPropertyType.ObjectReference &&
                            (path.StartsWith("item_Pref.") || path.StartsWith("building_Pref.") || path.StartsWith("ObjectToInstantiateObject.")))
                            report.Add(pattern, path, "Pattern resource library entry (slot + 1 = pattern ID). Usage rows below cover this selected Pattern System only.", it.objectReferenceValue ? MessageType.Info : MessageType.Error, it.objectReferenceValue);
                        if (it.propertyType == SerializedPropertyType.Vector2 && path.Contains(".itemType_"))
                        {
                            float id = it.vector2Value.x;
                            var library = path.StartsWith("ListItemsToInstantiate") ? pattern.ObjectToInstantiateObject : pattern.item_Pref;
                            if (id > 0 && id == Mathf.Floor(id) && library != null && id <= library.Count)
                                report.Add(pattern, path, "Uses resource ID " + id + " from " + (path.StartsWith("ListItemsToInstantiate") ? "ObjectToInstantiateObject" : "item_Pref"), MessageType.Info, library[(int)id - 1]);
                        }
                        if (it.propertyType == SerializedPropertyType.Integer && path.Contains(".stateBuilding_") && path.Contains(".data[") && it.intValue > 0 && pattern.building_Pref != null && it.intValue <= pattern.building_Pref.Count)
                            report.Add(pattern, path, "Uses building ID " + it.intValue, MessageType.Info, pattern.building_Pref[it.intValue - 1]);
                    }
                }
            }
        }
    }
}
