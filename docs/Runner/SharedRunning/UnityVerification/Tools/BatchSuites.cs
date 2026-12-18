using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using UnityEngine;
public static partial class RunnerQA {
 public static async Task<string> Regressions(){
  var results=new List<object>();
  async Task Run(string name,Func<Task<string>> test){
   try{var result=await test();results.Add(new{name,pass=true,result});}
   catch(Exception e){results.Add(new{name,pass=false,result=e.Message});Time.captureFramerate=0;key=UnityEngine.InputSystem.Key.None;try{await ToHome();}catch{}}
   FU.Save("SuiteResults.json",results);
  }
  await Run("IntroRecovery",IntroRecovery);
  await Run("ActionEdges",ActionEdges);
  await Run("Buffs",Buffs);
  await Run("Rocket",Rocket);
  await Run("Special",Special);
  await Run("PickupsDuringActions",PickupsDuringActions);
  await Run("RoutesIntro",RoutesIntro);
  await Run("Boundaries",Boundaries);
  await Run("GiftRegression",GiftRegression);
  return "Native suite batch ended; see individual results.";
 }
 public static async Task<string> PowerRosterAndMovies(){
  var results=new List<object>();
  async Task Run(string name,Func<Task<string>> test){
   try{var result=await test();results.Add(new{name,pass=true,result});}
   catch(Exception e){results.Add(new{name,pass=false,result=e.Message});Time.captureFramerate=0;key=UnityEngine.InputSystem.Key.None;try{await ToHome();}catch{}}
   FU.Save("PowerSuiteResults.json",results);
  }
  await Run("IdleReturn",IdleReturn);
  await Run("Roster",Roster);
  await Run("FootFocusFilm",FootFocusFilm);
  await Run("RocketFilm",RocketFilm);
  await Run("SpecialFilm",SpecialFilm);
  await Run("BuffsFilm",BuffsFilm);
  return "Native equipment and video suite ended; see individual results.";
 }
 public static async Task<string> FinalRetests(){
  var results=new List<object>();
  async Task Run(string name,Func<Task<string>> test){
   try{var result=await test();results.Add(new{name,pass=true,result});}
   catch(Exception e){results.Add(new{name,pass=false,result=e.Message});Time.captureFramerate=0;key=UnityEngine.InputSystem.Key.None;try{await ToHome();}catch{}}
   FU.Save("FinalRetestResults.json",results);
  }
  await Run("IntroRecovery",IntroRecovery);
  await Run("RoutesIntro",RoutesIntro);
  await Run("FinalJumps",FinalJumps);
  await Run("ActionEdges",ActionEdges);
  await Run("Boundaries",Boundaries);
  return "Native final retests ended; see individual results.";
 }
 public static async Task<string> PrimaryMovies(){
  try{
   var result=await RoutesIntro();FU.Save("RoutesFinalRetest.json",new{pass=true,result});
  }catch(Exception e){FU.Save("RoutesFinalRetest.json",new{pass=false,result=e.Message});Time.captureFramerate=0;await ToHome();}
  try{
   var result=await IntroRecovery();
   FU.Save("IntroRecoveryRetest.json",new{pass=true,result});
  }catch(Exception e){
   FU.Save("IntroRecoveryRetest.json",new{pass=false,result=e.Message});Time.captureFramerate=0;
   await ToHome();
  }
  return await Films();
 }
 public static async Task<string> VisualRetakes(){
  var results=new List<object>();
  async Task Run(string name,Func<Task<string>> test){
   try{var result=await test();results.Add(new{name,pass=true,result});}
   catch(Exception e){results.Add(new{name,pass=false,result=e.Message});Time.captureFramerate=0;key=UnityEngine.InputSystem.Key.None;try{await ToHome();}catch{}}
   FU.Save("VisualRetakeResults.json",results);
  }
  await Run("FootFocusFilm",FootFocusFilm);
  await Run("SpecialClearFilm",SpecialClearFilm);
  return "Native visual retakes ended; see individual results.";
 }
}
