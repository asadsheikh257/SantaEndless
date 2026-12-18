using System;
using System.Collections.Generic;
using System.Linq;
using SantaEndless.UI;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SantaEndless.Gifts.Editor
{
    public static class GiftAuthoring
    {
        const string Menu = "Tools/Santa/Gift Street/";
        const string Base = "Assets/SantaGiftStreet/Resources/GiftStreet/";
        const string PermitPath = Base+"Permit.asset";
        const string StagePath = Base+"Street.prefab";

        [MenuItem(Menu+"2  Inventory imported content")]
        public static void Inventory()
        {
            const string root="Assets/RequiredAssets";
            if (!AssetDatabase.IsValidFolder(root)) throw new InvalidOperationException("Locate local RequiredAssets first");
            var files=AssetDatabase.FindAssets("",new[]{root}).Select(AssetDatabase.GUIDToAssetPath)
                .Where(x=>!AssetDatabase.IsValidFolder(x)).OrderBy(x=>x).ToArray();
            var report = new List<string> { "Type\tPath\tGUID\tDetails" };
            foreach(var path in files)
            {
                string type=AssetDatabase.GetMainAssetTypeAtPath(path)?.Name ?? "Unknown";
                string id=AssetDatabase.AssetPathToGUID(path);
                report.Add(type+"\t"+path+"\t"+id+"\t");
                if (!(AssetImporter.GetAtPath(path) is ModelImporter)) continue;
                foreach(var asset in AssetDatabase.LoadAllAssetsAtPath(path))
                {
                    if(asset is AnimationClip clip && !clip.name.StartsWith("__preview__"))
                        report.Add("Clip\t"+path+"\t"+id+"\t"+clip.name+" seconds="+clip.length+" human="+clip.humanMotion);
                    if(asset is Avatar av) report.Add("Avatar\t"+path+"\t"+id+"\t"+av.name+" valid="+av.isValid+" human="+av.isHuman);
                }
            }
            System.IO.Directory.CreateDirectory("Library/GiftStreet");
            System.IO.File.WriteAllLines("Library/GiftStreet/Inventory.tsv",report);
            Debug.Log("Inspected "+files.Length+" files. See Library/GiftStreet/Inventory.tsv");
        }

        static void Check(bool test,string note)
        {
            if (!test) throw new InvalidOperationException("Gift Street validation — "+note);
        }

        static void CheckRig(GiftActor actor, bool santa)
        {
            var a=actor.Rig;
            Check(a.avatar && a.avatar.isValid && a.avatar.isHuman,actor.name+" has no valid humanoid Avatar");
            Check(actor.carry && actor.carry.IsChildOf(actor.transform),actor.name+" carry socket");
            var controller = a.runtimeAnimatorController;
            if (controller is AnimatorOverrideController over) controller=over.runtimeAnimatorController;
            var ac = controller as AnimatorController;
            Check(ac && ac.layers.Length>0 && ac.layers[0].iKPass && ac.layers[0].name=="Base Layer",actor.name+" needs Base Layer with IK Pass");
            string[] needed=santa ? new[]{"Walk","Idle","Knock","Give","Wave"}
                : new[]{"Idle","Step","Receive","Delight","Nod","Surprise","Happy","ThankYou","Back"};
            foreach (string id in needed)
                Check(ac.layers[0].stateMachine.states.Any(s=>s.state.name==id && s.state.motion),actor.name+" missing motion "+id);
        }
        // Use the existing MainScene, input convention, linked button art and TMP fonts.
        // This command is deliberately Editor-only and must be invoked once on a backed-up scene.
        [MenuItem(Menu+"6  Install Buy Gift on Home")]
        public static void InstallBuyGift()
        {
            Check(!EditorApplication.isPlayingOrWillChangePlaymode, "Exit Play Mode first");
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            Check(scene.path == "Assets/SantaUI/Scenes/MainScene.unity" && !scene.isDirty,
                "Open the saved MainScene with no pending edits");
            var host = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<GiftHome>(true)).Single();
            var ui = host.GetComponent<SantaMainUI>();
            Check(ui && host.Bound && ui.Panel("HomePanel") && ui.Panel("GiftProgressPanel")==host.progressPanel,
                "Check Home and Gift Street bindings");
            var actions = ui.Panel("HomePanel").GetComponentsInChildren<SantaAction>(true);
            var entry = actions.Single(a => a.action == "giftStreet");
            var template = host.progressPanel.GetComponentsInChildren<SantaAction>(true).Single(a => a.action == "laterGifts");
            var button = actions.SingleOrDefault(a => a.action == "buySendGift");
            Check(template.GetComponent<UnityEngine.UI.Button>() && template.GetComponentsInChildren<TMPro.TMP_Text>(true).Length==1,
                "Check Later button template");
            Check(!button || button.transform.parent == entry.transform.parent, "Unexpected Buy Gift parent");
            var reference = (RectTransform)entry.transform;
            Check(reference.anchorMin.y >= .455f && reference.anchorMax.x <= .25f,
                "Home layout changed. Review placement below Gift Street.");
            if(!button)
            {
                Check(!entry.transform.parent.Find("BuySendGift"), "Unbound BuySendGift exists. Inspect it first.");
                button = UnityEngine.Object.Instantiate(template,entry.transform.parent,false);
                Undo.RegisterCreatedObjectUndo(button.gameObject, "Create Buy Gift");
            }
            button.gameObject.name = "BuySendGift";
            button.action = "buySendGift";
            button.argument = 0;
            var rect = (RectTransform)button.transform;
            rect.anchorMin = new Vector2(reference.anchorMin.x,.37f);
            rect.anchorMax = new Vector2(reference.anchorMax.x,.45f);
            rect.pivot = new Vector2(.5f,.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(-6,-6);
            var label = button.GetComponentInChildren<TMPro.TMP_Text>(true);
            label.text = "BUY GIFT";
            label.enableAutoSizing = true;
            label.fontSizeMin = 16;
            label.fontSizeMax = 23;
            label.textWrappingMode = TMPro.TextWrappingModes.NoWrap;
            label.raycastTarget = false;
            host.buyFromHome = button.GetComponent<UnityEngine.UI.Button>();
            host.buyFromHomeLabel = label;
            Check(host.buyFromHome.onClick.GetPersistentEventCount()==0, "Template also contains a serialized callback");
            host.buyFromHome.interactable = true;
            button.gameObject.SetActive(true);
            host.progressPanel.Put("StreetRule","All modes split new coins equally.\nYou decide when Santa goes.");
            host.progressPanel.Put("StreetSavings","Gift savings");
            var edited = new List<UnityEngine.Object>{host,button,button.gameObject,host.buyFromHome,rect,label};
            foreach (var value in host.progressPanel.values)
                if (value && (value.name=="StreetRule" || value.name=="StreetSavings" || value.name=="SendCaption"))
                {
                    value.enableAutoSizing=true;
                    value.fontSizeMin=18;
                    edited.Add(value);
                }
            foreach (var item in edited)
            {
                EditorUtility.SetDirty(item);
                if(PrefabUtility.IsPartOfPrefabInstance(item)) PrefabUtility.RecordPrefabInstancePropertyModifications(item);
            }
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(scene);
            Check(UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene),"Could not save MainScene");
            Debug.Log("Buy Gift saved under Gift Street. Reopen, validate and check Home at the supported sizes.");
        }

        static void Validate()
        {
            Check(!EditorApplication.isPlayingOrWillChangePlaymode,"Exit Play Mode before authoring");
            Tests.GiftChecks.Run();
            var owners=UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects()
                .SelectMany(r=>r.GetComponentsInChildren<GiftHome>(true)).ToArray();
            Check(owners.Length==1 && owners[0].gameObject.scene.name=="MainScene","Open the saved MainScene with one GiftHome");
            var host=owners[0];
            Check(!host.gameObject.scene.isDirty && host.enabled && host.gameObject.activeInHierarchy && host.Bound,"Save MainScene and wire all controls");
            var ui=host.GetComponent<SantaMainUI>();
            Check(ui && ui.panels.Count(p=>p && p.id=="GiftStreetPanel")==1 && ui.Panel("GiftStreetPanel")==host.panel,
                "Register panel exactly once");
            Check(!host.panel.gameObject.activeSelf && host.panel.transform.IsChildOf(ui.canvas.transform) &&
                !host.transform.IsChildOf(host.panel.transform),"Wrong panel hierarchy");
            Check(ui.panels.Count(p=>p&&p.id=="GiftProgressPanel")==1&&ui.Panel("GiftProgressPanel")==host.progressPanel,"Register saved progress panel once");
            Check(host.buyFromHome && host.buyFromHomeLabel && host.buyFromHome.GetComponent<SantaAction>() &&
                host.buyFromHome.GetComponent<SantaAction>().action=="buySendGift" &&
                ui.Panel("HomePanel").GetComponentsInChildren<SantaAction>(true).Count(a=>a.action=="buySendGift")==1,
                "Install and verify the single Buy Gift button using step 6");
            Tests.GiftV2Checks.Run();
            for(int street=0;street<WishList.StreetCount;street++)
            {
            string path="Assets/SantaGiftStreet/Resources/"+WishList.Street(street).Resource+".prefab";
            var go=AssetDatabase.LoadAssetAtPath<GameObject>(path);
            Check(go!=null,path);
            var stage=go.GetComponent<GiftStage>();
            Check(stage && stage.enabled,"Street root script");
            Check(stage.streetId==WishList.Street(street).Id,"Stable stage identity");
            string why=stage.Problem();
            Check(why==null,why);
            Check(go.GetComponentsInChildren<Camera>(true).Length==1 && go.GetComponentsInChildren<AudioListener>(true).Length==1,
                "Exactly one stage Camera and AudioListener");
            Check(!go.GetComponentInChildren<EventSystem>(true) && !go.GetComponentInChildren<Canvas>(true) &&
                  !go.GetComponentInChildren<D3Controller>(true) && !go.GetComponentInChildren<D3GameController>(true),
                  "No extra UI or runner components in street");
            CheckRig(stage.santa,true);
            Check(stage.residents.Distinct().Count()==8 && stage.packages.Distinct().Count()==6,"Repeated resident or parcel reference");
            foreach (var r in stage.residents) CheckRig(r,false);
            Check(stage.doors.Select(d=>d.resident).Distinct().Count()==8,"Use all eight residents");
            Check(stage.doors.Select(d=>d.reaction).Distinct().Count()==5,"Use all five reactions");
            foreach (var d in stage.doors)
            {
                Check(d.views.Distinct().Count()==5,"Duplicate shot "+d.index);
                Check(!d.exchange.IsChildOf(d.hinge) && Mathf.Abs(d.openDegrees)>65,"Swing clearance "+d.index);
                for(int i=1;i<d.path.Length;i++) Check(Vector3.Distance(d.path[i-1].position,d.path[i].position)>.02f,"Repeated path point "+d.index);
            }
            foreach(var t in go.GetComponentsInChildren<Transform>(true))
                Check(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)==0,"Missing script at "+t.name);
            foreach(var r in go.GetComponentsInChildren<Renderer>(true))
                foreach(var mat in r.sharedMaterials) Check(mat && mat.shader && mat.shader.isSupported && !mat.shader.name.Contains("ErrorShader"),"Material at "+r.name);
            }
        }

        [MenuItem(Menu+"3  Validate saved street and Home")]
        public static void ValidateMenu()
        {
            Validate();
            Debug.Log("Gift Street structural checks passed. Check contact, camera framing and saves in Play Mode.");
        }
        [MenuItem(Menu+"4  Enable validated street")]
        public static void Enable()
        {
            Validate();
            var permit=AssetDatabase.LoadAssetAtPath<GiftPermit>(PermitPath);
            if(!permit)
            {
                Check(AssetDatabase.LoadMainAssetAtPath(PermitPath)==null,"Permit path is occupied");
                permit=ScriptableObject.CreateInstance<GiftPermit>();
                AssetDatabase.CreateAsset(permit,PermitPath);
            }
            permit.approved=true;
            EditorUtility.SetDirty(permit);
            AssetDatabase.SaveAssetIfDirty(permit);
            Debug.Log("Street enabled. Run the local Editor acceptance pass before delivery.");
        }
        [MenuItem(Menu+"5  Suspend new gift reservations")]
        public static void Disable()
        {
            Check(!EditorApplication.isPlayingOrWillChangePlaymode,"Exit Play Mode first");
            var permit=AssetDatabase.LoadAssetAtPath<GiftPermit>(PermitPath);
            if(!permit) return;
            permit.approved=false;
            EditorUtility.SetDirty(permit);
            AssetDatabase.SaveAssetIfDirty(permit);
        }
    }
}
