using System;
using static SantaEndless.Gifts.GiftTiming;

public static class GripClockChecks
{
    static int checks;
    static void Require(bool ok,string issue)
    {
        if (!ok) throw new InvalidOperationException(issue);
        ++checks;
    }
    public static void Main()
    {
        Console.WriteLine(SantaEndless.Gifts.Tests.GiftChecks.Run());
        int timelines=0;
        foreach(int fps in new[] {30,60})
        foreach(int mode in new[]{1,2,3,4})
        {
            int shared=0, light=0;
            float previous=-3;
            while (previous<Next)
            {
                float rate=mode==3 ? (previous<6.24f || previous>=6.83f ? 1f : 2f)
                    : mode==4 ? (previous<5.1f || previous>=7f ? 2f : 1f) : mode;
                float t=previous+rate/fps;
                float give=Donor(t), receive=Receiver(t);
                if (Cross(previous,t,SantaEndless.Gifts.GiftTiming.Light)) ++light;
                Require(give==1f || receive==1f, "no owner");
                Require(GripWeight(give)==1f || GripWeight(receive)==1f, "no full IK");
                if(t>=SantaEndless.Gifts.GiftTiming.Touch && t<=Handoff)
                {
                    Require(give==1f && receive==1f, "broken shared hold");
                    Require(GripExit(give)==0f && GripExit(receive)==0f,"exit during shared hold");
                    ++shared;
                }
                if(t>=Knock && t<=Open) Require(KnockSupport(t)==1f,"unsteady knock");
                if(t>Release) Require(GripWeight(give)==0f && GripExit(give)==1f,"late release");
                foreach(float u in new[]{give,receive})
                {
                    float w=GripWeight(u), exit=GripExit(u);
                    Require(w>=0f && w<=1f && exit>=0f && exit<=1f,"out of range");
                    Require(w>=.99999f || exit>=.99999f,"partial IK while crossing edge");
                }
                previous=t;
            }
            Require(shared>0 && light==1,"handoff markers");
            ++timelines;
        }
        Console.WriteLine($"PASS  {checks} grip clock assertions on {timelines} simulated 30/60 Hz timelines, 1x, 2x and speed switches");
    }
}
