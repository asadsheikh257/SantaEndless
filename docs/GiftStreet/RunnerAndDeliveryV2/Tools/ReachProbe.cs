using UnityEngine;
using System;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using SantaEndlessRunner;
public static class FUReachProbe {
 public static async Task<string> Run(){FU.Safe();int clock=Time.captureFramerate;try{Time.captureFramerate=120;await FU.Enter(18);var p=D3Controller.instace;var m=p.GetComponent<SantaAthleticRun>();var animator=p.GetComponent<D3AnimationManager>().m_Animator;var lf=typeof(SantaAthleticRun).GetField("left",BindingFlags.Instance|BindingFlags.NonPublic);var leg=lf.GetValue(m);var type=leg.GetType();var h=animator.GetBoneTransform(HumanBodyBones.LeftUpperLeg);var k=animator.GetBoneTransform(HumanBodyBones.LeftLowerLeg);var f=animator.GetBoneTransform(HumanBodyBones.LeftFoot);using(var w=new StreamWriter(FU.D+"Gait/Reach18.csv")){w.WriteLine("frame,phase,rootZ,hipY,hipZ,kneeY,kneeZ,footY,footZ,length,planted,anchorY,anchorZ,anchorDistance");for(int i=0;i<240;i++){await Awaitable.EndOfFrameAsync();var anchor=(Vector3)type.GetField("anchor").GetValue(leg);w.WriteLine(FormattableString.Invariant($"{i},{Mathf.Repeat(animator.GetCurrentAnimatorStateInfo(0).normalizedTime,1):F6},{p.transform.position.z:F6},{h.position.y:F6},{h.position.z:F6},{k.position.y:F6},{k.position.z:F6},{f.position.y:F6},{f.position.z:F6},{(h.position-k.position).magnitude+(k.position-f.position).magnitude:F6},{type.GetField("planted").GetValue(leg)},{anchor.y:F6},{anchor.z:F6},{Vector3.Distance(anchor,h.position):F6}"));await FU.Frames(1);}}return "Left-leg planted reach and anchor data exported";}finally{Time.captureFramerate=clock;await FU.Home();}}
}
