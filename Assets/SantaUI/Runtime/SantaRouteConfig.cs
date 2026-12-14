using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace SantaEndless.UI
{
    [Serializable] public sealed class SantaRouteConfig
    {
        public string id, resource;
        public Material skybox;
        public AmbientMode ambientMode;
        public Color sky, equator, ground, fogColor;
        public Color ambient;
        public float[] ambientProbe;
        public UnityEngine.Rendering.DefaultReflectionMode reflectionMode;
        public float ambientIntensity, fogDensity, fogStart, fogEnd, reflectionIntensity;
        public bool fog;
        public FogMode fogMode;
        public void Apply()
        {
            RenderSettings.skybox=skybox; RenderSettings.ambientMode=ambientMode;
            RenderSettings.ambientSkyColor=sky; RenderSettings.ambientEquatorColor=equator; RenderSettings.ambientGroundColor=ground;
            RenderSettings.ambientIntensity=ambientIntensity; RenderSettings.reflectionIntensity=reflectionIntensity;
            RenderSettings.fog=fog; RenderSettings.fogColor=fogColor; RenderSettings.fogMode=fogMode;
            RenderSettings.fogDensity=fogDensity; RenderSettings.fogStartDistance=fogStart; RenderSettings.fogEndDistance=fogEnd;
            RenderSettings.ambientLight=ambient;RenderSettings.defaultReflectionMode=reflectionMode;
            if(ambientProbe!=null&&ambientProbe.Length==27){var probe=new SphericalHarmonicsL2();for(int channel=0;channel<3;channel++)for(int coefficient=0;coefficient<9;coefficient++)probe[channel,coefficient]=ambientProbe[channel*9+coefficient];RenderSettings.ambientProbe=probe;}
        }
    }
}
