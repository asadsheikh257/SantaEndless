using UnityEngine;
using System;
using System.Collections.Generic;
using SantaEndless.Gifts;
public static class FUNativeMigration {
 public static string Run(){
  FU.Safe();int count=0;
  void Is(bool ok,string note){count++;if(!ok)throw new Exception(note);}
  string[] keys={GiftWallet.LegacyState,GiftWallet.LegacyPending,GiftWallet.StateKey,GiftWallet.PendingKey,GiftWallet.RollbackKey};var exists=new Dictionary<string,bool>();var text=new Dictionary<string,string>();foreach(var k in keys){exists[k]=PlayerPrefs.HasKey(k);text[k]=PlayerPrefs.GetString(k,"");}bool marker=PlayerPrefs.HasKey(GiftWallet.MigrationKey);int oldMarker=PlayerPrefs.GetInt(GiftWallet.MigrationKey),bank=D3GameData.LoadCoin();
  try{
   foreach(string legacy in new[]{"v1:1:0:23:3:0","v1:7:3:9:1:0","v1:10:10:0:0:0","v1:10:10:0:0:1"}){
    foreach(var k in keys)PlayerPrefs.DeleteKey(k);PlayerPrefs.DeleteKey(GiftWallet.MigrationKey);PlayerPrefs.SetString(GiftWallet.LegacyState,legacy);D3GameData.SaveCoin(777);PlayerPrefs.Save();GiftWallet.RecoverAndMigrate();
    Is(GiftWallet.Book.ReadStreet(WishList.FirstStreet).Encode()==legacy&&D3GameData.LoadCoin()==777,"Native migration preserves old progress/bank");Is(PlayerPrefs.GetString(GiftWallet.LegacyState)==legacy,"Old v1 bytes retained");string migrated=PlayerPrefs.GetString(GiftWallet.StateKey);GiftWallet.RecoverAndMigrate();Is(PlayerPrefs.GetString(GiftWallet.StateKey)==migrated&&D3GameData.LoadCoin()==777,"Native repeat migration idempotent");
    PlayerPrefs.DeleteKey(GiftWallet.StateKey);PlayerPrefs.Save();bool rejected=false;try{GiftWallet.RecoverAndMigrate();}catch(System.IO.InvalidDataException){rejected=true;}Is(rejected&&D3GameData.LoadCoin()==777&&!PlayerPrefs.HasKey(GiftWallet.StateKey),"Missing migrated data never silently reimports legacy");
   }
   foreach(var k in keys)PlayerPrefs.DeleteKey(k);PlayerPrefs.DeleteKey(GiftWallet.MigrationKey);PlayerPrefs.SetString(GiftWallet.LegacyState,"v1:0:0:0:0:0");PlayerPrefs.SetString(GiftWallet.LegacyPending,"j1|100|175|v1:0:0:0:0:0|v1:1:0:25:0:0");D3GameData.SaveCoin(100);GiftWallet.RecoverAndMigrate();Is(D3GameData.LoadCoin()==175&&GiftWallet.Book.ReadStreet(WishList.FirstStreet).Encode()=="v1:1:0:25:0:0"&&!PlayerPrefs.HasKey(GiftWallet.LegacyPending),"Legacy journal resolves before v2 migration");Is(PlayerPrefs.GetString(GiftWallet.RollbackKey).Contains("j1|100|175"),"Pre-recovery journal remains in rollback snapshot");
   FU.Save("NATIVE_MIGRATION.json",new{status="passed",assertions=count,scope="Actual PlayerPrefs adapter, isolated fixture, old/new keys and integer bank. Typed original owner progress is external and is restored at delivery."});return "PASS "+count+" native migration/protection assertions";
  }finally{foreach(var k in keys){if(exists[k])PlayerPrefs.SetString(k,text[k]);else PlayerPrefs.DeleteKey(k);}if(marker)PlayerPrefs.SetInt(GiftWallet.MigrationKey,oldMarker);else PlayerPrefs.DeleteKey(GiftWallet.MigrationKey);D3GameData.SaveCoin(bank);PlayerPrefs.Save();}
 }
}
