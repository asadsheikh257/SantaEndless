#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using SantaEndless.Gifts;

namespace SantaEndless.LocalReview
{
    // Construct once for a full visit or full street. Sample in Film.Take after EndOfFrameAsync.
    // Supply measured torso X radius, Z radius and forward centre offset, in world metres.
    // Keys are -1 for Santa and 0..7 for the eight resident templates.
    public sealed class StreetTrace : IDisposable
    {
        readonly GiftStage stage;
        readonly TextWriter output;
        readonly IReadOnlyDictionary<int,Vector3> torso;
        readonly Dictionary<int,StreetSkinProbe> probes=new Dictionary<int,StreetSkinProbe>();
        readonly Dictionary<GiftParcel,Bounds> boxes=new Dictionary<GiftParcel,Bounds>();
        readonly Func<GiftActor,SkinnedMeshRenderer> dressed;

        public StreetTrace(GiftStage s, TextWriter csv, IReadOnlyDictionary<int,Vector3> profiles,
            Func<GiftActor,SkinnedMeshRenderer> selectDressedBody)
        {
            stage=s; output=csv; torso=profiles; dressed=selectDressedBody;
            csv.WriteLine(StreetSkinProbe.Header);
        }

        public void Frame(int captureFrame)
        {
            if (!stage || stage.Parade || stage.Complete) return;
            int id=stage.CurrentHouse;
            var p=stage.packages[(int)WishList.At(id)];
            if (!boxes.TryGetValue(p,out var box))
            {
                box=stage.fittedPalms ? p.body : StreetGripSetup.LocalBox(p);
                boxes.Add(p,box);
            }
            void Capture(int key, GiftActor a)
            {
                if (!probes.TryGetValue(key,out var probe))
                {
                    probe=new StreetSkinProbe(a,dressed(a));
                    probes.Add(key,probe);
                }
                Vector3 fit=torso[key];
                probe.Sample(output,captureFrame,id+1,stage.Elapsed,key==-1,p,box,
                    new Vector2(fit.x,fit.y),fit.z);
            }
            Capture(-1,stage.santa);
            int resident=stage.doors[id].resident;
            Capture(resident,stage.residents[resident]);
        }

        public void Dispose()
        {
            foreach (var p in probes.Values) p.Dispose();
            probes.Clear();
            output.Flush();
        }
    }
}
#endif
