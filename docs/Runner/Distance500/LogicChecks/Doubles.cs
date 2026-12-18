using System;
using System.Collections.Generic;
namespace UnityEngine
{
    public static class Mathf
    {
        public static int Clamp(int value,int min,int max)=>Math.Clamp(value,min,max);
        public static int Min(int a,int b)=>Math.Min(a,b);
    }
    public static class PlayerPrefs
    {
        public static readonly Dictionary<string,int> Keys=new();
        public static int Saves;
        public static int GetInt(string key,int value)=>Keys.TryGetValue(key,out int n)?n:value;
        public static bool HasKey(string key)=>Keys.ContainsKey(key);
        public static void SetInt(string key,int value)=>Keys[key]=value;
        public static void Save()=>Saves++;
    }
}
public sealed class D3LevelSystemManager
{
    public List<D3LevelSystemData> LevelSystenData=new();
    public static implicit operator bool(D3LevelSystemManager manager)=>manager!=null;
}
public sealed class D3LevelSystemData {public int LevelRating;}
