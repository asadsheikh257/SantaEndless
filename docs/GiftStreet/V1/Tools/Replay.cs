using UnityEngine;
using UnityEditor;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using SantaEndless.Gifts;
using SantaEndless.UI;
using Newtonsoft.Json;
using Object=UnityEngine.Object;
public static class Replay
{
 public static async Task<string> Check()
 {
  if(!File.Exists("Temp/GiftRestore.json"))throw new Exception("Snapshot missing");
  var screen=Object.FindAnyObjectByType<SantaMainUI>();
  if(!screen)throw new Exception("Main expected");
  var h=screen.GetComponent<GiftHome>();
  var state=GiftWallet.Book.Read();
  var record=new {session="reopened Editor",ready=GiftWallet.Ready,state=state.Encode(),panel=screen.CurrentPanel,showing=h.Showing,bank=D3GameData.LoadCoin(),life=D3GameData.LoadLife()};
  File.WriteAllText("docs/GiftStreet/V1/Relaunch.json",JsonConvert.SerializeObject(record,Formatting.Indented));
  if(state.Purchased!=1||state.Delivered!=1||state.Pending||h.Showing)throw new Exception("Pending visit not resumed exactly once");
  return JsonConvert.SerializeObject(record);
 }
}
