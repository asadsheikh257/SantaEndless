using System;using System.Linq;using System.Reflection;using UnityEngine;using UnityEditor;
const BindingFlags f=BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic;
var t=typeof(EditorWindow).Assembly.GetType("UnityEditor.WindowLayout");return new{windowLayoutType=t?.FullName,loadMethods=t?.GetMethods(f).Where(m=>m.Name.Contains("LoadWindowLayout")).Select(m=>new{m.Name,result=m.ReturnType.FullName,parameters=m.GetParameters().Select(p=>new{p.Name,type=p.ParameterType.FullName,p.IsOptional,p.DefaultValue})})};
