using System;
using UnityEngine;
using SantaEndless.UI;
static class Program
{
    static int checks;
    static void Assert(bool result,string description)
    {
        checks++; if(!result) throw new Exception(description);
    }
    static void Main()
    {
        Assert(SantaDistanceLevels.Count==500,"Count");
        Assert(SantaDistanceLevels.Target(1)==300,"L1");
        Assert(SantaDistanceLevels.Target(2)==450,"L2");
        Assert(SantaDistanceLevels.Target(3)==500,"L3");
        Assert(SantaDistanceLevels.Target(500)==25350,"L500");
        Assert(SantaDistanceLevels.Current==1,"Fresh current");
        Assert(!SantaDistanceLevels.Unlocked(2),"Locked initially");
        Assert(!SantaDistanceLevels.TryComplete(2,100000),"No skipping");
        Assert(!SantaDistanceLevels.AtTarget(1,float.NaN),"Reject NaN");
        Assert(!SantaDistanceLevels.AtTarget(1,float.PositiveInfinity),"Reject Infinity");
        Assert(!SantaDistanceLevels.Unlocked(0)&&!SantaDistanceLevels.Unlocked(501),"Range");
        int last=0;
        for(int level=1;level<=500;level++)
        {
            var target=SantaDistanceLevels.Target(level);
            Assert(target>last,"Monotonic target "+level);
            if(level>=3) Assert(target-last==50,"Increment "+level);
            Assert(SantaDistanceLevels.Current==level,"Current "+level);
            Assert(SantaDistanceLevels.Unlocked(level),"Unlocked "+level);
            Assert(!SantaDistanceLevels.TryComplete(level,target-.01f),"Reject just below target "+level);
            Assert(!SantaDistanceLevels.Passed(level),"Not yet passed "+level);
            var saves=PlayerPrefs.Saves;
            Assert(SantaDistanceLevels.TryComplete(level,target),"Exact boundary "+level);
            Assert(PlayerPrefs.Saves==saves+1,"Durability "+level);
            Assert(SantaDistanceLevels.Passed(level),"Passed "+level);
            Assert(SantaDistanceLevels.Completed==level,"No cascade "+level);
            Assert(!SantaDistanceLevels.TryComplete(level,target+100000),"No duplicate "+level);
            Assert(PlayerPrefs.Saves==saves+1,"No second write "+level);
            Assert(!SantaDistanceLevels.TryComplete(level+2,target+100000),"No skipping ahead "+level);
            last=target;
        }
        Assert(SantaDistanceLevels.Current==500&&SantaDistanceLevels.Completed==500,"Finished remains playable");
        PlayerPrefs.Keys.Clear();
        var legacy=new D3LevelSystemManager();
        legacy.LevelSystenData.Add(new D3LevelSystemData{LevelRating=1});
        legacy.LevelSystenData.Add(new D3LevelSystemData{LevelRating=2});
        legacy.LevelSystenData.Add(new D3LevelSystemData{LevelRating=0});
        SantaDistanceLevels.PreserveLegacyProgress(legacy);
        Assert(SantaDistanceLevels.Completed==2,"Contiguous legacy completion");
        Assert(SantaDistanceLevels.Current==3,"Preserve legacy unlock");
        legacy.LevelSystenData[2].LevelRating=3;
        SantaDistanceLevels.PreserveLegacyProgress(legacy);
        Assert(SantaDistanceLevels.Completed==2,"Migration idempotent");
        PlayerPrefs.Keys[SantaDistanceLevels.CompletedKey]=int.MaxValue;
        Assert(SantaDistanceLevels.Completed==500,"Corrupt high clamp");
        PlayerPrefs.Keys[SantaDistanceLevels.CompletedKey]=-50;
        Assert(SantaDistanceLevels.Completed==0,"Corrupt low clamp");
        Console.WriteLine("PASS "+checks+" assertions on exact production milestone code with in-memory PlayerPrefs doubles (not Unity).");
    }
}
