using System;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

public static class SheruUnityInspection
{
    const string Folder = "docs/Runner/SheruPolice/Evidence/";
    const string Kit = "Assets/3D Runner Engine/";
    static object V(Vector3 v) => new { x=v.x, y=v.y, z=v.z };
    public static object Inspect()
    {
        var enemy = AssetDatabase.LoadAssetAtPath<GameObject>(Kit + "Prefabs/Character/PoliceStartEnemy.prefab");
        var animator = enemy.GetComponent<Animator>();
        var capsule = enemy.GetComponent<CapsuleCollider>();
        var settings = enemy.GetComponent<D3EnemyController>();
        var states = ((AnimatorController)animator.runtimeAnimatorController).layers[0].stateMachine.states
            .Select(child => new { state=child.state.name, path=AssetDatabase.GetAssetPath(child.state.motion),
                clip=child.state.motion ? child.state.motion.name : "", human=child.state.motion is AnimationClip clip && clip.humanMotion,
                length=child.state.motion is AnimationClip motion ? motion.length : 0f,
                speed=child.state.speed, transitions=child.state.transitions.Select(t => new { to=t.destinationState.name, t.exitTime,t.hasExitTime,t.duration }) });
        var assets = AssetDatabase.FindAssets("t:AnimationClip", new[] { Kit+"Model/Animations/Police", "Assets/SantaUI/Animation", "Assets/Runner/Characters/SharedMotion" })
            .Select(AssetDatabase.GUIDToAssetPath).Distinct().Select(path => new
            {
                path, importer=(AssetImporter.GetAtPath(path) as ModelImporter)?.animationType.ToString(),
                clips=AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>().Where(c=>!c.name.StartsWith("__preview__"))
                    .Select(c=>new { c.name,c.length,c.frameRate,c.humanMotion,c.isLooping }).ToArray()
            }).ToArray();
        var routes = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/SantaUI/Resources/Routes" })
            .Select(AssetDatabase.GUIDToAssetPath).Select(path=>
            {
                var go=AssetDatabase.LoadAssetAtPath<GameObject>(path);
                var owner=go.GetComponentInChildren<D3GameController>(true);
                return new {path, useEnemy=owner && owner.UseEnemyFollower, enemyPath=owner && owner.Enemy ? AssetDatabase.GetAssetPath(owner.Enemy) : "",
                    cameraDistance=owner && owner.cameraFol ? owner.cameraFol.distance : 0, maxSpeed=owner?owner.speedMax:0,
                    players=owner ? owner.playerPref.Select(p => new { name=p.name,path=AssetDatabase.GetAssetPath(p),avatar=p.GetComponent<Animator>().avatar?.isHuman,
                        height=p.characterController?p.characterController.height:0f }).ToArray() : null};
            }).ToArray();
        var result=new { enemyPath=AssetDatabase.GetAssetPath(enemy), scale=V(enemy.transform.localScale), tag=enemy.tag,
            animator=new { avatar=animator.avatar?.name, human=animator.avatar && animator.avatar.isHuman,
                controller=AssetDatabase.GetAssetPath(animator.runtimeAnimatorController), animator.applyRootMotion, culling=animator.cullingMode.ToString() },
            trigger=new {capsule.radius,capsule.height,center=V(capsule.center),capsule.isTrigger},
            settings=new {settings.decreaseLife,settings.DistanceEnemy,settings.FirsHitPlayerDistanceEnemy,settings.SecondHitPlayerDistanceEnemy,
                settings.ThirdHitPlayerDistanceEnemy,settings.DistanceAnimationCamera,settings.ResetTime},
            skins=enemy.GetComponentsInChildren<SkinnedMeshRenderer>(true).Select(s=>new {s.name,mesh=s.sharedMesh.name,
                vertices=s.sharedMesh.vertexCount,triangles=s.sharedMesh.triangles.Length/3,center=V(s.localBounds.center),size=V(s.localBounds.size),
                materials=s.sharedMaterials.Select(m=>new {m.name,shader=m.shader.name,texture=m.mainTexture?m.mainTexture.name:""})}),
            states, assets, routes };
        File.WriteAllText(Folder+"UnityBefore.json",JsonConvert.SerializeObject(result,Formatting.Indented));
        return new {enemy=result.enemyPath, result.animator, result.trigger, result.settings,result.skins,result.states,assets=assets.Length,routes=routes.Select(r=>new {r.path,r.useEnemy,r.enemyPath,r.cameraDistance,r.maxSpeed})};
    }
}
