using System.Collections.Generic;
using UnityEngine;

namespace SantaEndlessRunner
{
    // The engine continues to own equipment objects, timers, magnet target,
    // collisions and particles. The visual-only siblings ease mesh visibility.
    [DefaultExecutionOrder(100)]
    public sealed class SantaEquipmentVisuals : MonoBehaviour
    {
        const float BlendSeconds = .16f;
        readonly List<Envelope> envelopes = new List<Envelope>();
        D3Controller controller;

        public void Initialize(D3Controller owner)
        {
            controller=owner;
            Add(owner.HoverBike);
            Add(owner.SpecialItem);
            if(owner.magnetCollider && owner.magnetCollider.TryGetComponent<D3Magnet>(out var magnet))
                Add(magnet.ObjectMagnet);
            Add(owner.ImmortalityEffect);
            foreach(var board in owner.HoverBoardList) Add(board);
        }

        void Add(GameObject source)
        {
            if(source) envelopes.Add(new Envelope(source.transform));
        }

        void LateUpdate()
        {
            if(!controller || controller.PowerPresentationPaused) return;
            foreach(var envelope in envelopes)
                envelope.Tick(Time.deltaTime,controller.IsRocketMounting && controller.HoverBike && envelope.Source==controller.HoverBike.transform);
        }

        public void Clear()
        {
            foreach(var envelope in envelopes) envelope.Clear();
        }

        void OnDisable()
        {
            foreach(var envelope in envelopes) envelope.Suspend();
        }
        void OnEnable()
        {
            foreach(var envelope in envelopes) envelope.Resume();
        }
        void OnDestroy()
        {
            foreach(var envelope in envelopes) envelope.Dispose();
        }

        sealed class Envelope
        {
            readonly Transform source;
            Transform display;
            float fraction;
            readonly List<MeshRenderer> originals=new List<MeshRenderer>();
            readonly Dictionary<Transform,Transform> copies=new Dictionary<Transform,Transform>();
            readonly MaterialPropertyBlock block=new MaterialPropertyBlock();
            public Transform Source => source;

            public Envelope(Transform target) { source=target; }

            Transform CopyPath(Transform node)
            {
                if(copies.TryGetValue(node,out var result)) return result;
                var parent=CopyPath(node.parent);
                result=new GameObject(node.name).transform;
                result.SetParent(parent,false);
                result.localPosition=node.localPosition;
                result.localRotation=node.localRotation;
                result.localScale=node.localScale;
                copies.Add(node,result);
                return result;
            }

            void Prepare()
            {
                var renderers=source.GetComponentsInChildren<MeshRenderer>(true);
                display=new GameObject(source.name+" (equipment presentation)").transform;
                display.SetParent(source.parent,false);
                display.gameObject.layer=source.gameObject.layer;
                copies.Add(source,display);
                foreach(var renderer in renderers)
                {
                    bool visible=true;
                    for(var part=renderer.transform;part!=source;part=part.parent)
                        if(!part.gameObject.activeSelf){visible=false;break;}
                    if(!visible) continue;
                    if(!renderer.enabled || renderer.forceRenderingOff ||
                       !renderer.TryGetComponent<MeshFilter>(out var filter) || !filter.sharedMesh) continue;
                    var node=CopyPath(renderer.transform).gameObject;
                    node.layer=renderer.gameObject.layer;
                    node.AddComponent<MeshFilter>().sharedMesh=filter.sharedMesh;
                    var copy=node.AddComponent<MeshRenderer>();
                    copy.sharedMaterials=renderer.sharedMaterials;
                    copy.shadowCastingMode=renderer.shadowCastingMode;
                    copy.receiveShadows=renderer.receiveShadows;
                    copy.lightProbeUsage=renderer.lightProbeUsage;
                    copy.reflectionProbeUsage=renderer.reflectionProbeUsage;
                    copy.probeAnchor=renderer.probeAnchor;
                    copy.renderingLayerMask=renderer.renderingLayerMask;
                    copy.sortingLayerID=renderer.sortingLayerID;
                    copy.sortingOrder=renderer.sortingOrder;
                    copy.motionVectorGenerationMode=renderer.motionVectorGenerationMode;
                    renderer.GetPropertyBlock(block);
                    copy.SetPropertyBlock(block);
                    renderer.forceRenderingOff=true;
                    originals.Add(renderer);
                }
                display.gameObject.SetActive(false);
            }

            public void Tick(float dt,bool mounting)
            {
                if(!source) return;
                bool active=source.gameObject.activeInHierarchy || mounting;
                if(!display)
                {
                    if(!active) return;
                    Prepare();
                }
                fraction=Mathf.MoveTowards(fraction,active?1f:0f,dt/BlendSeconds);
                if(fraction<=0)
                {
                    if(display.gameObject.activeSelf) display.gameObject.SetActive(false);
                    return;
                }
                display.localPosition=source.localPosition;
                display.localRotation=source.localRotation;
                display.localScale=source.localScale*Mathf.SmoothStep(0f,1f,fraction);
                if(!display.gameObject.activeSelf) display.gameObject.SetActive(true);
            }

            public void Clear()
            {
                fraction=0;
                if(display) display.gameObject.SetActive(false);
            }
            public void Suspend()
            {
                if(display) display.gameObject.SetActive(false);
            }
            public void Resume()
            {
                if(display && fraction>0) display.gameObject.SetActive(true);
            }

            public void Dispose()
            {
                foreach(var renderer in originals) if(renderer) renderer.forceRenderingOff=false;
                if(display) Object.Destroy(display.gameObject);
            }
        }
    }
}
