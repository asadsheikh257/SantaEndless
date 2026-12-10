using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Object=UnityEngine.Object;
namespace InfiniteRunnerEngine3D.EditorTools
{
    // Only Transforms and skin renderers are constructed. No scripts, Animator or effects execute.
    internal sealed class IRE3DCharacterPreview : IDisposable
    {
        PreviewRenderUtility preview;
        GameObject root;
        Bounds bounds;
        float yaw=155, pitch=8, zoom=1;
        internal void Build(D3Controller template,GameObject model,Vector3 offset,Vector3 rotation,float scale)
        {
            Dispose();
            if(!template || !model || IRE3DCharacterCreation.Validate(template,model)!="") return;
            if (!IRE3DCharacterCreation.Skin(template.gameObject)) return;
            preview=new PreviewRenderUtility();
            root=new GameObject("IRE3D Character Preview"){hideFlags=HideFlags.HideAndDontSave};
            var map=new Dictionary<Transform,Transform>{{template.transform,root.transform}};
            foreach(var t in template.GetComponentsInChildren<Transform>(true))
            {
                if(t==template.transform)continue;
                var copy=new GameObject(t.name){hideFlags=HideFlags.HideAndDontSave}.transform;
                copy.SetParent(map[t.parent],false); copy.localPosition=t.localPosition;
                copy.localRotation=t.localRotation;copy.localScale=t.localScale;map[t]=copy;
            }
            var source=IRE3DCharacterCreation.Skin(template.gameObject);
            var skin=map[source.transform].gameObject.AddComponent<SkinnedMeshRenderer>();
            skin.sharedMesh=source.sharedMesh;skin.sharedMaterials=source.sharedMaterials;
            skin.bones=Array.ConvertAll(source.bones,b=>map[b]);skin.rootBone=map[source.rootBone];
            IRE3DCharacterCreation.ReplaceSkin(root,model,offset,rotation,scale);
            preview.AddSingleGO(root);
            bounds=skin.bounds;
            preview.camera.fieldOfView=30;
            preview.camera.nearClipPlane=.01f;
            preview.camera.farClipPlane=1000;
            preview.camera.backgroundColor=new Color(.075f,.085f,.095f);
            preview.camera.clearFlags=CameraClearFlags.Color;
            preview.lights[0].intensity=1.2f; preview.lights[0].transform.rotation=Quaternion.Euler(35,35,0);
            preview.lights[1].intensity=.7f;
            preview.ambientColor=new Color(.55f,.55f,.55f);
        }
        internal void Draw(Rect rect,D3Controller template,Action repaint)
        {
            if(preview==null){GUI.Label(rect,"Choose a compatible 3D model to preview.",EditorStyles.centeredGreyMiniLabel);return;}
            var e=Event.current;
            if(rect.Contains(e.mousePosition))
            {
                if(e.type==EventType.MouseDrag && e.button==0){yaw+=e.delta.x;pitch=Mathf.Clamp(pitch-e.delta.y,-70,70);e.Use();repaint();}
                if(e.type==EventType.ScrollWheel){zoom=Mathf.Clamp(zoom*(1+e.delta.y*.04f),.2f,5);e.Use();repaint();}
            }
            if(GUI.Button(new Rect(rect.x+8,rect.y+8,72,26),"Frame",EditorStyles.miniButton)){zoom=1;repaint();}
            if(Event.current.type!=EventType.Repaint)return;
            preview.BeginPreview(rect,GUIStyle.none);
            var angle=Quaternion.Euler(pitch,yaw,0);
            float distance=Mathf.Max(1,bounds.size.magnitude)*1.35f*zoom;
            preview.camera.transform.position=bounds.center+angle*new Vector3(0,0,-distance);
            preview.camera.transform.LookAt(bounds.center);
            preview.camera.aspect=rect.width/rect.height;
            preview.Render(true);
            GUI.DrawTexture(rect,preview.EndPreview(),ScaleMode.StretchToFill,false);
            // Wire overlays are drawings only; no physics components are created.
            GUI.BeginGroup(rect);
            var localRect=new Rect(0,0,rect.width,rect.height);
            Handles.BeginGUI();
            if(template)
            {
                var collider=template.GetComponent<CharacterController>();
                if(collider) Wire(localRect,collider.center,new Vector3(collider.radius*2,collider.height,collider.radius*2),Color.white);
                foreach(var detector in template.GetComponentsInChildren<Collider>(true))
                {
                    if(detector==collider)continue;
                    if(detector is SphereCollider sphere)
                        Wire(localRect,template.transform.InverseTransformPoint(sphere.transform.TransformPoint(sphere.center)),Vector3.Scale(Vector3.one*sphere.radius*2,sphere.transform.lossyScale),new Color(1,.2f,.2f));
                    else if(detector is BoxCollider box)
                        Wire(localRect,template.transform.InverseTransformPoint(box.transform.TransformPoint(box.center)),Vector3.Scale(box.size,box.transform.lossyScale),new Color(1,.2f,.2f));
                }
            }
            Handles.EndGUI();
            GUI.EndGroup();
            GUI.Box(new Rect(rect.x+8,rect.y+8,72,26),"Frame",EditorStyles.miniButton);
            GUI.Label(new Rect(rect.x+8,rect.yMax-42,rect.width-16,38),"Drag to orbit · Wheel to zoom\nWhite: controller bounds · Red: detector bounds (guides, not a simulation)",EditorStyles.whiteMiniLabel);
        }
        void Wire(Rect rect,Vector3 center,Vector3 size,Color color)
        {
            var points=new Vector3[8];
            for(int i=0;i<8;i++)
            {
                var p=preview.camera.WorldToViewportPoint(center+Vector3.Scale(size*.5f,new Vector3((i&1)==0?-1:1,(i&2)==0?-1:1,(i&4)==0?-1:1)));
                points[i]=new Vector3(rect.x+p.x*rect.width,rect.y+(1-p.y)*rect.height,p.z);
            }
            Handles.color=color;
            for(int i=0;i<8;i++)for(int bit=1;bit<=4;bit*=2)
                if((i&bit)==0 && points[i].z>preview.camera.nearClipPlane && points[i|bit].z>preview.camera.nearClipPlane)
                    Handles.DrawLine(new Vector3(points[i].x,points[i].y),new Vector3(points[i|bit].x,points[i|bit].y));
            Handles.color=Color.white;
        }
        public void Dispose()
        {
            if(preview!=null){preview.Cleanup();preview=null;}
            if(root)Object.DestroyImmediate(root);
        }
    }
}
