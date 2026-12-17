using UnityEngine;
using UnityEditor;
using System.IO;
if(EditorApplication.isPlaying||!File.Exists("Temp/GiftRestore.json"))throw new System.Exception("Take a local snapshot first.");
PlayerPrefs.SetInt("FirstTime",1); PlayerPrefs.SetInt("Santa0",1);
PlayerPrefs.SetInt("Coin",10000);PlayerPrefs.SetInt("Life",23);PlayerPrefs.SetInt("SelectPlayer",0);
PlayerPrefs.SetFloat("SFXVolume",.65f);
PlayerPrefs.Save();
return "Isolated starting balances ready";
