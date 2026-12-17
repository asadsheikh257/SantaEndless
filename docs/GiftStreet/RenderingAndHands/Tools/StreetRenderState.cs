#if UNITY_EDITOR
using System;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;

namespace SantaEndless.LocalReview
{
    // One on-demand inventory in a running native scene. No cameras, layers, materials or assets are modified.
    public static class StreetRenderState
    {
        static string Name(UnityEngine.Object o) => o ? o.name : "(none)";
        static string Where(Transform t)
        {
            string s=t.name;
            while (t.parent) { t=t.parent; s=t.name+"/"+s; }
            return s.Replace('\t',' ').Replace('\n',' ');
        }

        public static void Write(TextWriter log)
        {
            int q=QualitySettings.GetQualityLevel();
            var pipeline=GraphicsSettings.currentRenderPipeline;
            log.WriteLine($"frame={Time.frameCount} quality={QualitySettings.names[q]} override={Name(QualitySettings.renderPipeline)} effective={Name(pipeline)} type={pipeline?.GetType().FullName} gpu={SystemInfo.graphicsDeviceType}");
            int screen=0;
            log.WriteLine("camera\tenabled\tdisplayIndex\ttexture\tmask\tdepth");
            foreach (var camera in Resources.FindObjectsOfTypeAll<Camera>())
            {
                if (!camera.gameObject.scene.IsValid() || camera.cameraType!=CameraType.Game) continue;
                if (camera.isActiveAndEnabled && camera.targetDisplay==0 && !camera.targetTexture) ++screen;
                log.WriteLine($"{Where(camera.transform)}\t{camera.isActiveAndEnabled}\t{camera.targetDisplay}\t{Name(camera.targetTexture)}\t{camera.cullingMask:X8}\t{camera.depth}");
            }
            log.WriteLine($"Display1ScreenCandidates={screen} (confirm actual Base output and camera stack separately)");
            foreach (var listener in Resources.FindObjectsOfTypeAll<AudioListener>())
                if (listener.gameObject.scene.IsValid() && listener.isActiveAndEnabled)
                    log.WriteLine("listener\t"+Where(listener.transform));
            log.WriteLine("renderer\tslot\tmaterial\tshader\tsupported\tpipelineTag\tqueue");
            foreach (var r in Resources.FindObjectsOfTypeAll<Renderer>())
            {
                if (!r.gameObject.scene.IsValid() || !r.enabled || !r.gameObject.activeInHierarchy) continue;
                var mats=r.sharedMaterials;
                for (int k=0;k<mats.Length;k++)
                {
                    var m=mats[k];
                    if (!m || !m.shader) { log.WriteLine($"{Where(r.transform)}\t{k}\tMISSING"); continue; }
                    var shader=m.shader;
                    string tag=m.GetTag("RenderPipeline",false,"(untagged)");
                    log.WriteLine($"{Where(r.transform)}\t{k}\t{m.name}\t{shader.name}\t{shader.isSupported}\t{tag}\t{m.renderQueue}");
                }
            }
        }
    }
}
#endif
