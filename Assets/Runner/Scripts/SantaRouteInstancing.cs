using System.Collections;
using UnityEngine;

namespace SantaEndlessRunner
{
    // One pass after the production pools finish. No material clones, Update,
    // resolution/quality changes, visibility cuts, or per-frame searching.
    public sealed class SantaRouteInstancing : MonoBehaviour
    {
        static readonly int Token=Shader.PropertyToID("_SantaRouteInstanceOffset");
        IEnumerator Start()
        {
            var pools=GetComponentInChildren<D3PatternSystem>(true);
            while(pools&&!pools.loadingComplete)yield return null;
            var block=new MaterialPropertyBlock();
            foreach(var renderer in gameObject.scene.GetRootGameObjects())
            foreach(var mesh in renderer.GetComponentsInChildren<MeshRenderer>(true))
            {
                if(mesh.HasPropertyBlock())continue; // Existing per-renderer customization wins.
                var materials=mesh.sharedMaterials;bool compatible=materials.Length>0;
                foreach(var m in materials)if(!m||!m.enableInstancing||!m.shader||!m.shader.name.StartsWith("DenvzlaEstudio/Curved/")||m.shader.name.Contains("Character")){compatible=false;break;}
                if(!compatible)continue;
                block.Clear();block.SetFloat(Token,0);mesh.SetPropertyBlock(block);
            }
            // All collections and the construction block are released with this coroutine.
        }
    }
}
