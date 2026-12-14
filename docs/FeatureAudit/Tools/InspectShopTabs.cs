using System.Linq;using UnityEngine;using UnityEngine.UI;
return D3TitleCharacter.instance.ShopGui.GetComponentsInChildren<Button>(true).Where(b=>b.name.StartsWith("Button")&&b.GetComponentInParent<D3ListItemShop>()==null).Select(b=>new{b.name,b.interactable,b.gameObject.activeSelf,b.gameObject.activeInHierarchy,path=UnityEditor.AnimationUtility.CalculateTransformPath(b.transform,null)});
