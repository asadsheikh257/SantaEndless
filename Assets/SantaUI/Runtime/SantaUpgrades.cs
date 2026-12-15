using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SantaEndless.UI
{
    public sealed class SantaUpgrades : MonoBehaviour
    {
        [Serializable] public sealed class Row { public TMP_Text description, price, caption; public Image fill; public Button buy; [NonSerialized] public SantaSlicedFill fillView; }
        public Row[] rows;
        public TMP_Text characterName, balance;
        public void Refresh(D3Controller player, string displayName)
        {
            if (!player) return;
            player.LoadData();
            characterName.text = displayName;
            balance.SetText("BANK  {0}", D3GameData.LoadCoin());
            var values = new[]{player.CurrentAddSprintTime, player.CurrentAddSpecialTime, player.CurrentAddMultiplyTime, player.CurrentAddMagnetTime, player.CurrentAddShieldTime};
            var caps = new[]{player.AddSprintTimeMax, player.AddSpecialTimeMax, player.AddMultiplyTimeMax, player.AddMagnetTimeMax, player.AddShieldTimeMax};
            var prices = new[]{player.CurrentPriceSprintTime, player.CurrentPriceSpecialTime, player.CurrentPriceMultiplyTime, player.CurrentPriceMagnetTime, player.CurrentPriceShieldTime};
            string[] names={"SPRINT", "JETPACK", "MULTIPLIER", "MAGNET", "SHIELD"};
            for (int i=0; i<rows.Length; i++)
            {
                var r=rows[i]; bool max=values[i]>=caps[i];
                r.description.text=names[i]+"   +"+values[i].ToString("0.#")+(i==2?" strength":" sec")+" / "+caps[i].ToString("0.#");
                r.price.text=max?"MAX":prices[i].ToString("N0");
                r.caption.text=max?"MAX":D3GameData.LoadCoin()<prices[i]?"NO COINS":"UPGRADE";
                r.buy.interactable=!max && D3GameData.LoadCoin()>=prices[i];
                if(!r.fillView && r.fill) r.fillView=r.fill.GetComponent<SantaSlicedFill>();
                if(r.fillView) r.fillView.SetFraction(caps[i]>0?values[i]/caps[i]:1);
            }
        }
    }
}
