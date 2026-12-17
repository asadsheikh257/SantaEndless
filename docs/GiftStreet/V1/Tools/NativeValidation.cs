using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine.SceneManagement;
using System;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using SantaEndless.Gifts;
using Object=UnityEngine.Object;
if(EditorApplication.isPlaying)throw new Exception("stop");
var file="Assets/SantaGiftStreet/Resources/GiftStreet/Street.prefab";
var g=AssetDatabase.LoadAssetAtPath<GameObject>(file);var s=g.GetComponent<GiftStage>();
var actors=s.residents.Prepend(s.santa).Select(a=>{
 var ctrl=(AnimatorController)a.Rig.runtimeAnimatorController;
 return new{a.name,human=a.Rig.avatar.isHuman,valid=a.Rig.avatar.isValid,rootMotion=a.Rig.applyRootMotion,scale=a.transform.localScale.ToString("F3"),
 states=ctrl.layers[0].stateMachine.states.Select(st=>new{st.state.name,speed=st.state.speed,ik=st.state.iKOnFeet,clip=st.state.motion.name,seconds=((AnimationClip)st.state.motion).length,human=((AnimationClip)st.state.motion).humanMotion}).ToArray(),
 carry=a.carry.localPosition.ToString("F3")};}).ToArray();
var mats=g.GetComponentsInChildren<Renderer>(true).SelectMany(r=>r.sharedMaterials).Distinct().ToArray();
var palette=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/SantaGiftStreet/Art/GiftSwatches.png");
var ti=(TextureImporter)AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(palette));
var data=new{issue=s.Problem(),permit=Resources.Load<GiftPermit>(GiftPermit.Key).approved,scene=SceneManager.GetActiveScene().name,dirty=SceneManager.GetActiveScene().isDirty,
 doors=s.doors.Length,residents=s.residents.Length,parcels=s.packages.Length,shots=g.GetComponentsInChildren<Unity.Cinemachine.CinemachineCamera>(true).Length,
 cameras=g.GetComponentsInChildren<Camera>(true).Length,listeners=g.GetComponentsInChildren<AudioListener>(true).Length,
 controllers=actors,materials=mats.Select(m=>new {m.name,shader=m.shader.name,supported=m.shader.isSupported,m.enableInstancing}),textures=new{ti.sRGBTexture,filter=ti.filterMode.ToString(),wrap=ti.wrapMode.ToString(),ti.mipmapEnabled,ti.streamingMipmaps,compression=ti.textureCompression.ToString()},
 checks=SantaEndless.Gifts.Tests.GiftChecks.Run(),missing=g.GetComponentsInChildren<Transform>(true).Sum(t=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject))};
File.WriteAllText("docs/GiftStreet/V1/NATIVE_VALIDATION.json",JsonConvert.SerializeObject(data,Formatting.Indented));
if(s.Problem()!=null||!data.permit||data.missing!=0||mats.Any(m=>!m.shader.isSupported))throw new Exception("Binding failed");
return new{data.checks,data.doors,data.residents,data.parcels,data.shots,data.missing};
