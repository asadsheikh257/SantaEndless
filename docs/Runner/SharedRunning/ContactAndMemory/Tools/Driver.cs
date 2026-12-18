using System;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Reflection;

public static partial class RunnerQA
{
    static readonly Collider[] scan=new Collider[512];
    static readonly float[] clear=new float[3], impact=new float[3], lead=new float[3];
    static readonly int[] action=new int[3];
    static readonly FieldInfo stand=typeof(D3Controller).GetField("positionStand",BindingFlags.Instance|BindingFlags.NonPublic);
    static double nextInput;
    static int autoBoards;
    static bool consumeBoardForFootage;
    static void StartDriver() { nextInput=0;autoBoards=0;key=Key.None; }
    static Key Drive(bool allowBoard=true,bool avoidRides=true)
    {
        if(!P || !A || A.pause || !P.EnableControl || A.life<=0) return Key.None;
        var pos=P.transform.position;
        float v=Mathf.Max(6,A.speed); int forced=-1; float until=.68f;
        int n=Physics.OverlapBoxNonAlloc(pos+new Vector3(-pos.x,1-pos.y,17),new Vector3(3.4f,2.1f,18),scan,
            Quaternion.identity,1<<9,QueryTriggerInteraction.Collide);
        for(int j=0;j<3;j++){clear[j]=impact[j]=100;action[j]=0;lead[j]=.43f;}
        bool immediate=false;
        for(int i=0;i<n;i++)
        {
            var col=scan[i];
            if(!col.TryGetComponent<D3Item>(out var item)||!item.itemActive)continue;
            var kind=item.typeItem;
            int cmd=kind==D3Item.TypeItem.Obstacle_Roll?2:kind==D3Item.TypeItem.Moving_Obstacle||kind==D3Item.TypeItem.Obstacle?1:
                avoidRides&&(kind==D3Item.TypeItem.ItemSprint||kind==D3Item.TypeItem.ItemSpecial)?3:0;
            if(cmd==0)continue;
            var b=col.bounds;float z=b.center.z-pos.z;
            if(b.max.z<pos.z-.2f||b.min.y>2.8f)continue;
            float relative=v+(kind==D3Item.TypeItem.Moving_Obstacle&&item.statusPlay?Mathf.Abs(item.speedMove):0);
            float eta=(b.min.z-pos.z-.26f)/relative;
            if(cmd==1 && b.size.y>2.5f && eta<until)
            {forced=b.center.x>0?0:2;until=eta;}
            for(int j=0;j<3;j++)
            if(Mathf.Abs(b.center.x-1.8f*(j-1))<b.extents.x+.33f && eta<clear[j])
            {clear[j]=eta;impact[j]=z/relative;action[j]=cmd;lead[j]=b.max.y<=1f?.33f:.45f;}
            if(cmd<=2 && eta>=-.14f && eta<.10f && Mathf.Abs(b.center.x-pos.x)<b.extents.x+.25f)
            {
                bool vertical=pos.y<b.max.y-.025f && pos.y+P.characterController.height>b.min.y;
                if(vertical && (cmd!=2||!P.isRoll)) immediate=true;
            }
        }
        Array.Clear(scan,0,n);
        if(immediate&&allowBoard&&!P.IsHoverboard&&!P.IsImmortality&&!P.isSprint&&!P.IsSpecial&&G.boardButton.interactable)
        {
            G.Command("board");autoBoards++;
        }
        int at=(D3Controller.Position)stand.GetValue(P)==D3Controller.Position.Left?0:
            (D3Controller.Position)stand.GetValue(P)==D3Controller.Position.Right?2:1;
        if(Time.timeAsDouble<nextInput) return Key.None;
        // In alternate footage takes an acquired board is used for the next
        // genuine obstacle impact, then ordinary running continues.
        if(consumeBoardForFootage && P.IsHoverboard && !P.IsImmortality)
        {
            if((action[at] is 1 or 2) && clear[at]<1.1f)return Key.None;
            int consume=at;
            for(int j=0;j<3;j++)
                if(Math.Abs(j-at)==1 && (action[j] is 1 or 2) && clear[j]>.24f && clear[j]<.95f)consume=j;
            if(consume!=at){nextInput=Time.timeAsDouble+.26;return consume<at?Key.A:Key.D;}
        }
        if(forced>=0)
        {
            int dest=at+Math.Sign(forced-at);
            if(dest!=at&&action[dest]==2&&impact[dest]<.58f&&!P.isRoll){nextInput=Time.timeAsDouble+.11;return Key.S;}
            if(dest!=at&&(clear[dest]>.28f||pos.y>1.05f||until<.56f)){nextInput=Time.timeAsDouble+.24;return dest<at?Key.A:Key.D;}
            if(impact[dest]<lead[dest]&&action[dest]==1&&P.characterController.isGrounded){nextInput=Time.timeAsDouble+.14;return Key.W;}
            if(impact[dest]<.42f&&action[dest]==2&&!P.isRoll){nextInput=Time.timeAsDouble+.11;return Key.S;}
        }
        int best=at;
        for(int j=0;j<3;j++)
            if(Math.Abs(at-j)==1 && clear[j]>clear[best]+.16f) best=j;
        if(clear[at]<1.12f&&clear[best]>.62f&&best!=at&&clear[at]>.20f)
        {nextInput=Time.timeAsDouble+.24;return best<at?Key.A:Key.D;}
        if(action[at]==2&&impact[at]<.42f&&!P.isRoll){nextInput=Time.timeAsDouble+.12;return Key.S;}
        if((action[at]==1||action[at]==3)&&impact[at]<lead[at]&&P.characterController.isGrounded)
        {nextInput=Time.timeAsDouble+.16;return Key.W;}
        return Key.None;
    }
}
