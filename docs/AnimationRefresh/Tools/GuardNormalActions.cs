using System;using System.Linq;using UnityEngine;using UnityEditor;using UnityEditor.Animations;
if(EditorApplication.isPlaying)throw new Exception("Native correction requires Edit mode");
var c=AssetDatabase.LoadAssetAtPath<AnimatorController>("Assets/3D Runner Engine/Animators/CharacterAnimationGame.controller");
if(!c.parameters.Any(p=>p.name=="NormalActionActive"))c.AddParameter("NormalActionActive",AnimatorControllerParameterType.Bool);
foreach(var t in c.layers[0].stateMachine.anyStateTransitions.Where(t=>t.destinationState&&t.destinationState.name=="Rum")){t.canTransitionToSelf=false;if(!t.conditions.Any(x=>x.parameter=="NormalActionActive"))t.AddCondition(AnimatorConditionMode.IfNot,0,"NormalActionActive");EditorUtility.SetDirty(t);}
EditorUtility.SetDirty(c);AssetDatabase.SaveAssetIfDirty(c);return new{saved=true,scope="Only normal action protection and run self-transition; existing fallback conditions retained"};
