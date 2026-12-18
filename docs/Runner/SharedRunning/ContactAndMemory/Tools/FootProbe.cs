using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;
using Object=UnityEngine.Object;

public static partial class RunnerQA
{
    // Same native skin vertex IDs and camera offsets as the previous roster audit.
    // Measure the contact surface itself, and retain the earlier heel metric for comparison.
    static async Task MeasureFootContact(int id, float speed, int clock, int frames, bool photographs)
    {
        var spec = Calibration()[id];
        var skin = Skin();
        if (skin.sharedMesh.vertexCount != (int)spec["vertexCount"]) throw new Exception("Skin identity mismatch");
        var footInfo = spec["feet"];
        var indices = footInfo.Select(row => row["indices"].Select(value => (int)value).ToArray()).ToArray();
        var heel = footInfo.Select(row => (int)row["heel"]).ToArray();
        var tip = footInfo.Select(row => (int)row["tip"]).ToArray();
        var up = footInfo.Select(row => Vec(row["footUp"])).ToArray();
        var foot = new[] { Bone(HumanBodyBones.LeftFoot), Bone(HumanBodyBones.RightFoot) };
        var hip = new[] { Bone(HumanBodyBones.LeftUpperLeg), Bone(HumanBodyBones.RightUpperLeg) };
        var knee = new[] { Bone(HumanBodyBones.LeftLowerLeg), Bone(HumanBodyBones.RightLowerLeg) };
        var samples = new[] { new Vector3[indices[0].Length], new Vector3[indices[1].Length] };
        var baked = new Mesh();
        var vertices = new List<Vector3>(skin.sharedMesh.vertexCount);
        string tag = $"{id}-{KeySpeed(speed)}-{clock}";
        Directory.CreateDirectory(Folder + "Gait");
        var previousTime = 0d;
        int previousFrame = -1;
        int photos = 0;
        var oldClock = Time.captureFramerate;
        var manager = P.GetComponent<D3AnimationManager>();
        float[] phases = { manager.sharedContact.left.phase, manager.sharedContact.right.phase };
        Time.captureFramerate = clock;
        A.speed = speed; P.speedMove = speed;
        await FU.Frames(18);
        try
        {
            using var writer = new StreamWriter(Folder + "Gait/" + tag + ".csv");
            writer.WriteLine("frame,time,phase,speed,root_x,root_y,root_z,grounded,transition,state,side,sole_mm,ankle_y,ankle_z,foot_up_dot,knee_bend,heel_x,heel_y,heel_z,tip_x,tip_y,tip_z,body_yaw,contact12_count,contact12_mean_mps,contact12_max_mps,contact25_count,contact25_mean_mps,contact25_max_mps,upper_length,lower_length");
            for (int frame = 0; frame < frames; frame++)
            {
                await Awaitable.EndOfFrameAsync();
                if (!P || !G || A.life <= 0 || StateName(Anim) != "Rum" || Anim.IsInTransition(0) || !P.characterController.isGrounded || Mathf.Abs(P.transform.position.y-.03f)>.012f)
                    throw new Exception("Ordinary flat-road run lost while measuring " + tag + " at " + PowerState());
                var now = Time.timeAsDouble;
                var delta = now - previousTime;
                bool contiguous = Time.frameCount == previousFrame + 1 && delta > 0;
                var state = Anim.GetCurrentAnimatorStateInfo(0);
                skin.BakeMesh(baked, true); baked.GetVertices(vertices);
                Matrix4x4 matrix = skin.transform.localToWorldMatrix;
                Vector3 root = P.transform.position;
                for (int side = 0; side < 2; side++)
                {
                    float min = float.PositiveInfinity;
                    double sum12 = 0, sum25 = 0, max12 = 0, max25 = 0;
                    int n12 = 0, n25 = 0;
                    for (int v = 0; v < indices[side].Length; v++)
                    {
                        Vector3 point = matrix.MultiplyPoint3x4(vertices[indices[side][v]]);
                        min = Mathf.Min(min, point.y);
                        var old = samples[side][v];
                        if (contiguous && Mathf.Max(old.y, point.y) <= .025f)
                        {
                            double motion = Math.Sqrt((point.x-old.x)*(point.x-old.x)+(point.z-old.z)*(point.z-old.z))/delta;
                            n25++; sum25 += motion; max25 = Math.Max(max25, motion);
                            if (Mathf.Max(old.y, point.y) <= .012f) { n12++; sum12 += motion; max12 = Math.Max(max12, motion); }
                        }
                        samples[side][v] = point;
                    }
                    Vector3 h = matrix.MultiplyPoint3x4(vertices[heel[side]]), t = matrix.MultiplyPoint3x4(vertices[tip[side]]);
                    float bend = Vector3.Angle(knee[side].position-hip[side].position, foot[side].position-knee[side].position);
                    float dot = Vector3.Dot(foot[side].TransformDirection(up[side]),Vector3.up);
                    writer.WriteLine(FormattableString.Invariant($"{Time.frameCount},{now:F8},{state.normalizedTime:F7},{A.speed:F4},{root.x:F5},{root.y:F5},{root.z:F5},1,0,Rum,{side},{min*1000:F3},{foot[side].position.y:F5},{foot[side].position.z-root.z:F5},{dot:F5},{bend:F3},{h.x:F6},{h.y:F6},{h.z:F6},{t.x:F6},{t.y:F6},{t.z:F6},{Yaw():F3},{n12},{(n12==0?0:sum12/n12):F5},{max12:F5},{n25},{(n25==0?0:sum25/n25):F5},{max25:F5},{Vector3.Distance(hip[side].position,knee[side].position):F6},{Vector3.Distance(knee[side].position,foot[side].position):F6}"));
                }
                if (photographs && photos != 15)
                {
                    float phase = Mathf.Repeat(state.normalizedTime - phases[0] + .5f,1f)-.5f;
                    float[] desired = { -.065f, -.015f, .035f, .095f };
                    for(int shot=0;shot<4;shot++)
                    {
                        if((photos & (1<<shot))!=0 || Mathf.Abs(phase-desired[shot])>.018f) continue;
                        photos |= 1<<shot;
                        View("Gait/" + tag + "-Phase" + shot + "-side", false, true);
                        if(shot==1 || shot==2) RearFeet("Gait/" + tag + "-Phase" + shot + "-rear");
                    }
                }
                previousFrame = Time.frameCount; previousTime = now;
                await FU.Frames(1);
            }
            Log("Measured native actual foot patches " + tag, new { id, speed, clock, frames, mesh=skin.sharedMesh.name, photographs, photos });
        }
        finally { Object.Destroy(baked); Time.captureFramerate=oldClock; }
    }

    static async Task FootSweep(int first, int last, bool detailed)
    {
        await FU.Resolution(720,1280); await ToHome(); SetLevel(0);
        for(int id=first;id<=last;id++)
        {
            Time.captureFramerate=60;
            await SelectCatalog(id);
            await ReadyAt(7);
            await FU.Until(()=>StateName(Anim)=="Rum"&&!Anim.IsInTransition(0)&&P.characterController.isGrounded,5);
            var player=P; bool collision=player.ColActivate;
            player.ColActivate=false; A.ageless=true;
            try
            {
                foreach(float speed in new[]{7f,12.5f,18f})
                    await MeasureFootContact(id,speed,120,120,id==0||speed==18);
            }
            finally{if(player)player.ColActivate=collision;if(A)A.ageless=false;Time.captureFramerate=0;}
            if(detailed && id==0)
            {
                // A separate fresh approach keeps the higher-resolution
                // 18-unit/s contact cycle on the same flat starting road.
                await ReadyAt(18);await FU.Until(()=>StateName(Anim)=="Rum"&&!Anim.IsInTransition(0)&&P.characterController.isGrounded,5);
                player=P;collision=player.ColActivate;player.ColActivate=false;A.ageless=true;
                try{await MeasureFootContact(id,18,240,384,true);}
                finally{if(player)player.ColActivate=collision;if(A)A.ageless=false;Time.captureFramerate=0;}
            }
            await ToHome();
        }
        await SelectCatalog(0); Time.captureFramerate=0;
    }
    public static Task<string> FootSanta()=>Test("FootSanta",()=>FootSweep(0,0,true));
    public static Task<string> FootRoster()=>Test("FootRoster",()=>FootSweep(0,7,true));
}
