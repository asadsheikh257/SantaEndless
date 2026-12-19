using System;
using System.Collections.Generic;
using System.Linq;
using SantaEndless.UI;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.EventSystems;
using Button = UnityEngine.UI.Button;
using TMP_Text = TMPro.TMP_Text;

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
        // Migrate the saved scene in place, including previously installed Home buttons.
        [MenuItem(Menu+"6  Install Gift Progress actions")]
        public static void InstallGiftProgress()
        {
            Check(!EditorApplication.isPlayingOrWillChangePlaymode, "Exit Play Mode first");
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            Check(scene.path == "Assets/SantaUI/Scenes/MainScene.unity" && !scene.isDirty,
                "Open the saved MainScene with no pending edits");
            var host = scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<GiftHome>(true)).Single();
            var ui = host.GetComponent<SantaMainUI>();
            Check(ui && ui.Panel("HomePanel") && host.progressPanel && ui.Panel("GiftProgressPanel")==host.progressPanel,
                "Check Home and Gift Street bindings");
            var homePanel = ui.Panel("HomePanel");
            var entry = FindAction(homePanel,"giftStreet");
            var legacy = homePanel.GetComponentsInChildren<SantaAction>(true)
                .SingleOrDefault(a => a.action=="buySendGift");
            Check(!legacy || legacy.name=="BuySendGift" && legacy.transform.parent==entry.transform.parent,
                "Unexpected legacy Buy Gift object");
            Check(homePanel.GetComponentsInChildren<Transform>(true).Count(t=>t.name=="BuySendGift")== (legacy?1:0),
                "Inspect an unbound legacy Buy Gift before installation");

            var send = FindAction(host.progressPanel,"sendGifts");
            var later = FindAction(host.progressPanel,"laterGifts");
            var sendLabel = send.GetComponentsInChildren<TMP_Text>(true).Single();
            Check(host.send==send && send.image && later.image && later.image.sprite &&
                sendLabel.name=="SendCaption" && host.progressPanel.values.Contains(sendLabel),
                "Check existing progress actions and caption");
            var existing = host.progressPanel.GetComponentsInChildren<SantaAction>(true)
                .SingleOrDefault(a=>a.action=="buyAndSendGifts");
            Check(!existing || existing.transform.parent==send.transform.parent,"Unexpected purchase action parent");

            Undo.RecordObjects(new UnityEngine.Object[]{host,host.progressPanel,send.transform,sendLabel},"Install Gift Progress actions");
            if(legacy) Undo.DestroyObjectImmediate(legacy.gameObject);
            if(!existing)
            {
                var go = UnityEngine.Object.Instantiate(send.gameObject,send.transform.parent,false);
                Undo.RegisterCreatedObjectUndo(go,"Create progress purchase action");
                existing = go.GetComponent<SantaAction>();
            }
            var buy = existing.GetComponent<Button>();
            var buyLabel = existing.GetComponentsInChildren<TMP_Text>(true).Single();
            Check(buy && buy.image && buy.onClick.GetPersistentEventCount()==0,"Check purchase action template");
            Undo.RecordObjects(new UnityEngine.Object[]{existing,existing.gameObject,buy,buy.image,buy.transform,buyLabel,buyLabel.gameObject},"Bind progress purchase action");
            existing.gameObject.name="BuyAndSend";
            existing.action="buyAndSendGifts";
            existing.argument=0;
            buyLabel.gameObject.name="BuyCaption";
            buyLabel.text="BUY & SEND";
            sendLabel.text="SEND SANTA\nNO CHARGE";
            buyLabel.enableAutoSizing=sendLabel.enableAutoSizing=true;
            buyLabel.fontSizeMin=sendLabel.fontSizeMin=18;
            buyLabel.textWrappingMode=sendLabel.textWrappingMode=TMPro.TextWrappingModes.NoWrap;
            buyLabel.raycastTarget=false;
            host.buyAndSend=buy;
            host.secondaryPurchaseSprite=later.image.sprite;
            buy.image.sprite=host.secondaryPurchaseSprite;
            Check(!host.progressPanel.values.Any(t=>t && t!=buyLabel && t.name=="BuyCaption"),
                "Unexpected purchase caption");
            host.progressPanel.values=host.progressPanel.values.Where(t=>t!=buyLabel).Append(buyLabel).ToArray();
            var left = (RectTransform)send.transform;
            var right = (RectTransform)buy.transform;
            left.anchorMin=new Vector2(.07f,left.anchorMin.y);
            left.anchorMax=new Vector2(.48f,left.anchorMax.y);
            right.anchorMin=new Vector2(.52f,left.anchorMin.y);
            right.anchorMax=new Vector2(.93f,left.anchorMax.y);
            right.pivot=left.pivot;
            right.sizeDelta=left.sizeDelta;
            right.anchoredPosition=left.anchoredPosition;
            send.gameObject.SetActive(true);
            buy.gameObject.SetActive(true);

            ValidateProgressControls(host,ui);
            var edited = new UnityEngine.Object[]{host,host.progressPanel,left,right,sendLabel,buyLabel,buyLabel.gameObject,
                existing,existing.gameObject,buy,buy.image,send.gameObject};
            foreach (var item in edited)
            {
                EditorUtility.SetDirty(item);
                if(PrefabUtility.IsPartOfPrefabInstance(item)) PrefabUtility.RecordPrefabInstancePropertyModifications(item);
            }
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(scene);
            Check(UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene),"Could not save MainScene");
            Debug.Log("Gift Progress actions saved. Gift Street is the single entry on Home.");
        }

        static Button FindAction(SantaPanel panel,string id)
        {
            Check(panel,"Missing panel for "+id);
            var matches=panel.GetComponentsInChildren<SantaAction>(true).Where(a=>a.action==id).ToArray();
            Check(matches.Length==1,panel.id+" needs exactly one "+id+" action");
            var button=matches[0].GetComponent<Button>();
            Check(button && button.onClick.GetPersistentEventCount()==0,"Invalid or duplicate callback for "+id);
            return button;
        }

        static void ValidateProgressControls(GiftHome host,SantaMainUI ui)
        {
            Check(host.Bound,"Gift Progress controls are not fully bound");
            var homePanel=ui.Panel("HomePanel");
            var entry=FindAction(homePanel,"giftStreet");
            Check(host.homeBadge.transform.IsChildOf(entry.transform) && host.homeDelivered.transform.IsChildOf(entry.transform),
                "Keep the gift-ready badge and lit-house counter on Gift Street");
            Check(!homePanel.GetComponentsInChildren<Transform>(true).Any(t=>t.name=="BuySendGift") &&
                !homePanel.GetComponentsInChildren<SantaAction>(true).Any(a=>a.action=="buySendGift" ||
                    a.action=="buyAndSendGifts" || a.action=="sendGifts"),"Only Gift Street may open gift progress from Home");
            Check(!ui.GetComponentsInChildren<SantaAction>(true).Any(a=>a.action=="buySendGift"),
                "Remove obsolete Home purchase actions");
            Check(FindAction(host.progressPanel,"sendGifts")==host.send &&
                FindAction(host.progressPanel,"buyAndSendGifts")==host.buyAndSend,"Bind separate confirm and ready-queue actions");
            Check(FindAction(host.progressPanel,"confirmGiftPurchase")==host.confirmPurchase &&
                host.confirmPurchase.transform.IsChildOf(host.purchaseConfirmation.transform) &&
                FindAction(host.progressPanel,"cancelGiftPurchase").transform.IsChildOf(host.purchaseConfirmation.transform),
                "Keep the quoted purchase confirmation and cancellation inside Gift Progress");
            Check(FindAction(host.progressPanel,"giftBack") && host.progressScroll.vertical && !host.progressScroll.horizontal,
                "Keep fixed Back and vertically scrollable Gift Progress content");
            Check(host.homeProgress.All(i=>i && i.transform.IsChildOf(entry.transform)) &&
                host.houseLights.All(i=>i && i.transform.IsChildOf(host.progressPanel.transform)) &&
                host.streetLocks.All(i=>i && i.transform.IsChildOf(host.progressPanel.transform)),
                "Bind all native house, segment and lock visual states");
            var later=FindAction(host.progressPanel,"laterGifts");
            Check(host.secondaryPurchaseSprite==later.image.sprite,"Use the existing secondary button artwork");
            foreach(var id in new[]{"SendCaption","BuyCaption"})
                Check(host.progressPanel.values.Count(t=>t && t.name==id)==1,"Bind one "+id);
            for(int i=0;i<host.streetButtons.Length;i++)
            {
                var tab=host.streetButtons[i];
                Check(tab && tab.transform.IsChildOf(host.progressPanel.transform) && tab.GetComponent<SantaAction>() &&
                    tab.GetComponent<SantaAction>().action=="giftNeighborhood" && tab.GetComponent<SantaAction>().argument==i,
                    "Neighborhood tab "+i);
            }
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
            ValidateProgressControls(host,ui);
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
