using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace InfiniteRunnerEngine3D.EditorTools
{
    // Conservative first version: replace one compatible skin, never delete the functional skeleton.
    internal static class IRE3DCharacterCreation
    {
        internal static SkinnedMeshRenderer Skin(GameObject go)
        {
            var skins = go ? go.GetComponentsInChildren<SkinnedMeshRenderer>(true) : Array.Empty<SkinnedMeshRenderer>();
            return skins.Length == 1 ? skins[0] : null;
        }
        internal static string Validate(D3Controller template, GameObject model)
        {
            if (!template || !EditorUtility.IsPersistent(template) || template.transform.parent)
                return "Choose a saved character prefab with D3Controller on its root.";
            if (!model || !EditorUtility.IsPersistent(model)) return "Choose a saved visual model or prefab.";
            string safety = IRE3DCharacterTemplateSafety.SafeToLoad(template.gameObject);
            if (safety.Length > 0) return safety;
            if (!template.GetComponent<CharacterController>() || !template.coinRotate || !template.magnetCollider ||
                !template.magnetCollider.GetComponent<D3Magnet>() || !template.magnetCollider.GetComponent<D3Magnet>().ObjectMagnet)
                return "The template needs its CharacterController, coin detector and magnet detector / visual reference. Configure the template explicitly first.";
            var animation = template.GetComponent<D3AnimationManager>();
            if (!animation || !animation.m_Animator || !animation.m_Animator.runtimeAnimatorController || !animation.m_Animator.avatar || !animation.m_Animator.avatar.isValid)
                return "The template needs D3AnimationManager with an assigned Animator, valid Avatar and animation controller.";
            if (!animation.m_Animator.transform.IsChildOf(template.transform) || !template.coinRotate.transform.IsChildOf(template.transform)
                || !template.magnetCollider.transform.IsChildOf(template.transform))
                return "The Animator and required detectors must belong to the character template.";
            foreach (var component in template.GetComponentsInChildren<Component>(true))
            {
                if (!component) return "The template contains a missing script.";
                var type = component.GetType();
                if (Attribute.IsDefined(type, typeof(ExecuteAlways), true) || Attribute.IsDefined(type, typeof(ExecuteInEditMode), true))
                    return "Template component " + type.Name + " can execute in Edit Mode. This creator will not instantiate it.";
            }
            var original = Skin(template.gameObject); var replacement = Skin(model);
            if (!original || !replacement || !original.sharedMesh || !replacement.sharedMesh)
                return "This version requires exactly one skinned body renderer in each asset. Static, multi-skin and different-rig models need manual setup.";
            if (!original.rootBone || !replacement.rootBone) return "Both body renderers need an assigned root bone.";
            var oldBones=original.bones; var newBones=replacement.bones;
            var oldBind=original.sharedMesh.bindposes; var newBind=replacement.sharedMesh.bindposes;
            if (newBones.Length == 0 || newBones.Length != newBind.Length || oldBones.Length != oldBind.Length)
                return "The model has incomplete skin / bind-pose data.";
            foreach(var bone in oldBones) if(!bone) return "The template has a missing body bone.";
            for(int i=0;i<newBones.Length;i++)
            {
                if(!newBones[i]) return "The chosen model has a missing body bone.";
                var matches=oldBones.Select((b,n)=>new { b,n }).Where(p=>p.b.name==newBones[i].name).ToArray();
                if(matches.Length!=1) return "Bone '"+newBones[i].name+"' has no unambiguous match. Different rigs are not remapped automatically.";
                var a=oldBind[matches[0].n]; var b=newBind[i];
                for(int k=0;k<16;k++) if(Mathf.Abs(a[k]-b[k])>0.001f)
                    return "Bind pose differs for '"+newBones[i].name+"'. Choose a model exported for the template's skeleton; its Avatar and shared animations will not be modified.";
            }
            if(oldBones.Count(b=>b.name==replacement.rootBone.name)!=1)
                return "The model root bone cannot be mapped unambiguously.";
            // Validate all serialized references without running the controller or reading player progress.
            foreach(var c in template.GetComponentsInChildren<MonoBehaviour>(true))
            {
                using(var data=new SerializedObject(c))
                {
                    var p=data.GetIterator();
                    while(p.Next(true)) if(p.propertyType==SerializedPropertyType.ObjectReference && p.objectReferenceValue==null && !p.objectReferenceEntityIdValue.Equals(default(UnityEngine.EntityId)))
                        return "Template has a broken reference: "+c.name+" / "+p.propertyPath;
                }
            }
            return "";
        }
        internal static int Register(D3GameController manager, D3Controller character)
        {
            if(!IRE3DPrefabCreation.ValidContext(manager) || !character || !EditorUtility.IsPersistent(character))
                throw new InvalidOperationException("Registration requires the shown Edit Mode game manager and a saved character prefab.");
            Undo.IncrementCurrentGroup();
            int group=Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Add character to game library");
            try
            {
                using var data=new SerializedObject(manager);
                var list=data.FindProperty("playerPref");
                if(list==null || !list.isArray) throw new InvalidOperationException("Character list is unavailable.");
                int index=list.arraySize;
                list.arraySize++;
                list.GetArrayElementAtIndex(index).objectReferenceValue=character;
                data.ApplyModifiedProperties();
                IRE3DEditorSafety.Changed(manager);
                Undo.FlushUndoRecordObjects();
                Undo.CollapseUndoOperations(group);
                return index;
            }
            catch { Undo.RevertAllDownToGroup(group);throw; }
        }
        internal static void ReplaceSkin(GameObject root, GameObject model, Vector3 offset, Vector3 rotation, float scale)
        {
            var target=Skin(root); var source=Skin(model);
            var bones=target.bones;
            target.sharedMesh=source.sharedMesh;
            target.sharedMaterials=source.sharedMaterials;
            target.bones=source.bones.Select(b=>bones.Single(t=>t.name==b.name)).ToArray();
            target.rootBone=bones.Single(t=>t.name==source.rootBone.name);
            target.localBounds=source.localBounds;
            // Transform the existing visual branches; all bone-attached effects retain their references.
            var branches=bones.Append(target.transform).Select(t=>Branch(root.transform,t)).Distinct().ToArray();
            var turn=Quaternion.Euler(rotation);
            foreach(var branch in branches)
            {
                branch.localPosition=offset+turn*(branch.localPosition*scale);
                branch.localRotation=turn*branch.localRotation;
                branch.localScale*=scale;
            }
        }
        static Transform Branch(Transform root, Transform child)
        {
            while(child.parent && child.parent!=root) child=child.parent;
            if(child==root) throw new InvalidOperationException("Body bones must be below the controller root.");
            return child;
        }
        internal static GameObject Create(D3Controller template, GameObject model, string folder, string name,
            Vector3 offset, Vector3 rotation, float scale, float gravity, float jump, out string path)
        {
            path="";
            string issue=Validate(template,model);
            if(issue.Length>0) throw new InvalidOperationException(issue);
            IRE3DCharacterTemplateSafety.Invalidate(); // Revalidate paths and saved keys immediately before writing.
            if(!IRE3DCharacterTemplateSafety.ValidFolder(folder,out issue,template)) throw new InvalidOperationException(issue);
            string proposed=IRE3DCharacterTemplateSafety.ProposedPath(folder,name);
            if(string.IsNullOrEmpty(proposed)) throw new InvalidOperationException("Enter a valid character name.");
            string newKey=Path.GetFileNameWithoutExtension(proposed);
            foreach(string guid in AssetDatabase.FindAssets("t:Prefab"))
            {
                var existing=AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid));
                var existingController=existing?existing.GetComponent<D3Controller>():null;
                if(existingController && existing.name==newKey)
                    throw new InvalidOperationException("The save key '"+newKey+"' already belongs to another character. Choose a different name; no progress is read or changed.");
            }
            if(!float.IsFinite(scale) || scale<=0 || !float.IsFinite(gravity) || !float.IsFinite(jump) ||
                !float.IsFinite(offset.sqrMagnitude) || !float.IsFinite(rotation.sqrMagnitude)) throw new InvalidOperationException("Setup values must be finite and scale positive.");
            GameObject contents=null;
            bool saveAttempted=false;
            try
            {
                contents=PrefabUtility.LoadPrefabContents(AssetDatabase.GetAssetPath(template));
                if(PrefabUtility.IsPartOfPrefabInstance(contents)) PrefabUtility.UnpackPrefabInstance(contents,PrefabUnpackMode.Completely,InteractionMode.AutomatedAction);
                ReplaceSkin(contents,model,offset,rotation,scale);
                contents.name=Path.GetFileNameWithoutExtension(proposed);
                var controller=contents.GetComponent<D3Controller>();
                // Runtime keys upgrades by the root GameObject name; Name is its display label.
                controller.Name=contents.name;
                controller.gravity=gravity; controller.jumpValue=jump;
                if(File.Exists(proposed)||File.Exists(proposed+".meta")) throw new IOException("Destination changed. Review the path again.");
                saveAttempted=true;
                var saved=PrefabUtility.SaveAsPrefabAsset(contents,proposed,out bool success);
                if(!success || !saved) throw new IOException("Unity could not save the character. No registration or scene instance was created.");
                path=proposed;
                return saved;
            }
            catch(Exception failure)
            {
                if(saveAttempted && string.IsNullOrEmpty(path) && (File.Exists(proposed)||File.Exists(proposed+".meta")))
                {
                    if(!AssetDatabase.DeleteAsset(proposed))
                        throw new IOException("Creation failed; Unity could not remove the incomplete output at "+proposed+". No registration was made. "+failure.Message,failure);
                }
                throw;
            }
            finally { if(contents) PrefabUtility.UnloadPrefabContents(contents); }
        }
    }
}
