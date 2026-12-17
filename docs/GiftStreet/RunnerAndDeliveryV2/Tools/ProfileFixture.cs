using UnityEngine;
using SantaEndless.Gifts;
using System;
using System.IO;
public static class FUProfile {
 public sealed class Memory:IGiftStore{public int Bank{get;set;}public string State{get;set;}="";public string Journal{get;set;}="";public void Flush(){}}
 public static void Seed(string legacy,int bank=10000){FU.Safe();var m=new Memory{Bank=bank,State=legacy};string value=new GiftBook(m).Encode();PlayerPrefs.SetInt("Coin",bank);PlayerPrefs.SetString(GiftWallet.StateKey,value);PlayerPrefs.DeleteKey(GiftWallet.PendingKey);PlayerPrefs.SetInt(GiftWallet.MigrationKey,2);PlayerPrefs.Save();}
 public static void Full(int street,int delivered=0){Seed(street==0?"v1:10:"+delivered+":0:0:0":"v1:10:10:0:0:1");if(street==1){new GiftRun().Result(GiftWallet.Book,"Infinity",7200,true);for(int i=0;i<delivered;i++)if(!GiftWallet.Book.Confirm(WishList.SecondStreet,i))throw new Exception("Second street fixture");}PlayerPrefs.Save();}
}
