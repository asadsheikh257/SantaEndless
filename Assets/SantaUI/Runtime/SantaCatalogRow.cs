using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SantaEndless.UI
{
    public sealed class SantaCatalogRow : MonoBehaviour
    {
        public int catalogIndex;
        public TMP_Text title, detail, caption;
        public Button button;
        public Image selected;
        public D3ListItemShop transaction;
        public void Refresh(D3ShopCharacter shop, bool browseOnly=false)
        {
            var item=shop.ListItemShop[catalogIndex];
            bool owned=(item.TypeItem==D3ItemShop.TypeItemShop.Character||item.TypeItem==D3ItemShop.TypeItemShop.HoverBoard)&&PlayerPrefs.GetInt(item.Name+item.ID)==1;
            bool cosmetic=item.TypeItem==D3ItemShop.TypeItemShop.Character || item.TypeItem==D3ItemShop.TypeItemShop.HoverBoard;
            bool inUse=owned && item.ID==(item.TypeItem==D3ItemShop.TypeItemShop.Character?shop.selectPlayer:shop.selectHoverBoardr);
            title.text=item.Name;
            string price="";
            bool paid=item.ProductType!=D3ItemShop.D3ProductType.VirtualMoney;
            bool available=!paid || shop.TryGetVerifiedPrice(item,out price);
            if (!paid) price=item.Price==0?"FREE":item.Price.ToString("N0")+" coins";
            else if(!available) price="STORE ITEM";
            detail.text=owned&&cosmetic?"OWNED":price;
            if(!cosmetic) detail.text="×"+item.Cant+"  –  "+price;
            caption.text=inUse?"SELECTED":owned&&cosmetic?"SELECT":paid&&!available?"UNAVAILABLE":item.Price==0?"CLAIM":"BUY";
            button.interactable=browseOnly || (!inUse && (owned||available) && (paid||owned||D3GameData.LoadCoin()>=item.Price));
            if(selected) selected.enabled=inUse;
        }
    }
}
