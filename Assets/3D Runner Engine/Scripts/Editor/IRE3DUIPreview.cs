using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace InfiniteRunnerEngine3D.EditorTools
{
    // A UI-only preview. Never instantiate an original hierarchy: that would run
    // ExecuteAlways scripts before they could be removed or disabled.
    internal sealed class IRE3DUIPreview : IDisposable
    {
        internal readonly Dictionary<RectTransform, RectTransform> Copies = new Dictionary<RectTransform, RectTransform>();
        internal readonly List<RectTransform> Elements = new List<RectTransform>();
        internal readonly List<string> Notes = new List<string>();
        readonly List<Object> ownedResources = new List<Object>();
        readonly Dictionary<TMP_FontAsset, TMP_FontAsset> fonts = new Dictionary<TMP_FontAsset, TMP_FontAsset>();
        PreviewRenderUtility utility;
        GameObject root;
        internal Canvas SourceCanvas { get; private set; }
        internal Vector2 LogicalSize { get; private set; }
        internal Vector2 Resolution { get; private set; }
        internal string Error { get; private set; }
        internal Camera Camera => utility?.camera;
        static readonly HashSet<Type> Allowed = new HashSet<Type>
        {
            typeof(CanvasGroup), typeof(CanvasRenderer), typeof(Image), typeof(RawImage), typeof(Text),
            typeof(TextMeshProUGUI), typeof(Mask), typeof(RectMask2D), typeof(Shadow), typeof(Outline),
            typeof(HorizontalLayoutGroup), typeof(VerticalLayoutGroup), typeof(GridLayoutGroup),
            typeof(ContentSizeFitter), typeof(AspectRatioFitter), typeof(LayoutElement)
        };

        internal bool Build(RectTransform screen, Vector2 resolution)
        {
            Dispose(); Error = null; Notes.Clear(); Resolution = resolution;
            if (!screen) { Error = "Select a screen with a RectTransform."; return false; }
            SourceCanvas = screen.GetComponentInParent<Canvas>(true);
            if (SourceCanvas) SourceCanvas = SourceCanvas.rootCanvas;
            if (!SourceCanvas) { Error = "This reference is not inside a Canvas."; return false; }
            if (SourceCanvas.renderMode == RenderMode.WorldSpace)
            { Error = "World-space Canvas editing is not supported by this screen-space editor. Use the existing Scene view."; return false; }
            try
            {
                utility = new PreviewRenderUtility();
                utility.camera.cameraType = CameraType.Game;
                utility.camera.orthographic = true;
                utility.camera.clearFlags = CameraClearFlags.SolidColor;
                utility.camera.backgroundColor = new Color(.065f, .075f, .085f, 1);
                utility.camera.nearClipPlane = .1f; utility.camera.farClipPlane = 3000;
                var sourceRoot = (RectTransform)SourceCanvas.transform;
                // Only copy the selected screen and its ancestor chain, never another screen.
                root = CopyBranch(sourceRoot, null, screen).gameObject;
                utility.AddSingleGO(root);
                var canvas = root.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.WorldSpace;
                canvas.worldCamera = utility.camera;
                canvas.additionalShaderChannels = SourceCanvas.additionalShaderChannels;
                canvas.referencePixelsPerUnit = SourceCanvas.referencePixelsPerUnit;
                canvas.pixelPerfect = SourceCanvas.pixelPerfect;
                float scale = Scale(SourceCanvas.GetComponent<CanvasScaler>(), resolution);
                LogicalSize = resolution / scale;
                var rect = (RectTransform)root.transform;
                rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f,.5f);
                rect.sizeDelta = LogicalSize; rect.localPosition = Vector3.zero;
                rect.localRotation = Quaternion.identity; rect.localScale = Vector3.one;
                canvas.scaleFactor = scale;
                foreach (var pair in Copies.ToArray()) CopyComponents(pair.Key, pair.Value);
                // Selection can reveal its inactive screen, but child visibility stays serialized.
                foreach (var pair in Copies)
                    pair.Value.gameObject.SetActive(pair.Key == sourceRoot || screen.IsChildOf(pair.Key) || pair.Key.gameObject.activeSelf);
                foreach (var original in screen.GetComponentsInChildren<RectTransform>(true))
                    if (Copies.ContainsKey(original)) Elements.Add(original);
                LayoutRebuilder.ForceRebuildLayoutImmediate(rect);
                foreach(var graphic in root.GetComponentsInChildren<Graphic>(true))
                    if (graphic.isActiveAndEnabled) { graphic.SetAllDirty(); graphic.Rebuild(CanvasUpdate.PreRender); }
                utility.camera.transform.position = new Vector3(0,0,-1000);
                utility.camera.transform.rotation = Quaternion.identity;
                utility.camera.orthographicSize = LogicalSize.y / 2;
                utility.camera.aspect = resolution.x / resolution.y;
                return true;
            }
            catch(Exception e) { Error = "Cannot preview this screen: " + e.Message; Dispose(); return false; }
        }

        RectTransform CopyBranch(RectTransform source, Transform parent, RectTransform screen)
        {
            var go = new GameObject(source.name, typeof(RectTransform), typeof(CanvasRenderer));
            go.hideFlags = HideFlags.HideAndDontSave; go.SetActive(false);
            var copy = (RectTransform)go.transform;
            copy.SetParent(parent, false);
            copy.anchorMin=source.anchorMin; copy.anchorMax=source.anchorMax; copy.pivot=source.pivot;
            copy.sizeDelta=source.sizeDelta; copy.anchoredPosition3D=source.anchoredPosition3D;
            copy.localRotation=source.localRotation; copy.localScale=source.localScale;
            Copies.Add(source,copy);
            foreach(Transform child in source)
                if(child is RectTransform rt && (rt==screen || screen.IsChildOf(rt) || rt.IsChildOf(screen))) CopyBranch(rt,copy,screen);
            return copy;
        }

        void CopyComponents(RectTransform source, RectTransform destination)
        {
            foreach(var component in source.GetComponents<Component>())
            {
                if (!component || !Allowed.Contains(component.GetType())) continue;
                if(component is CanvasRenderer) continue; // Native mesh state is rebuilt, never copied.
                var target = destination.GetComponent(component.GetType()) ?? destination.gameObject.AddComponent(component.GetType());
                EditorUtility.CopySerialized(component,target);
                target.hideFlags = HideFlags.HideAndDontSave;
                if(target is MaskableGraphic maskable) maskable.onCullStateChanged = new MaskableGraphic.CullStateChangedEvent();
                if(target is TextMeshProUGUI tmp)
                {
                    // The public linkedTextComponent setter can modify its old target.
                    // Clear copied links directly, without ever touching original text.
                    using(var data=new SerializedObject(tmp))
                    {
                        foreach(string field in new[]{"m_linkedTextComponent","parentLinkedComponent"})
                        { var link=data.FindProperty(field); if(link!=null) link.objectReferenceValue=null; }
                        data.ApplyModifiedPropertiesWithoutUndo();
                    }
                    if(tmp.overflowMode==TextOverflowModes.Linked)
                    { tmp.overflowMode=TextOverflowModes.Truncate; AddNote("Linked text overflow is not propagated in preview. Edit linked elements individually."); }
                    // Preview font objects are private; their atlases remain read-only.
                    tmp.font = CopyFont(tmp.font);
                    if(tmp.fontSharedMaterial)
                    {
                        var mat = Object.Instantiate(tmp.fontSharedMaterial); mat.hideFlags=HideFlags.HideAndDontSave;
                        if(tmp.font && tmp.font.atlasTexture) mat.mainTexture=tmp.font.atlasTexture;
                        ownedResources.Add(mat); tmp.fontSharedMaterial=mat;
                    }
                }
                if(target is Graphic graphic) graphic.raycastTarget=false;
            }
            foreach (var component in source.GetComponents<Component>())
                if(component && component is Graphic && !Allowed.Contains(component.GetType()))
                    AddNote("Unsupported custom graphic: " + component.GetType().Name + ". Use its original Inspector.");
            if(source.GetComponent<Animator>()) AddNote("Animations are not played; the stored UI appearance is shown.");
            if(source.GetComponent<RawImage>() is RawImage image && image.texture is RenderTexture)
                AddNote("Camera/render-texture content is not simulated. Its existing texture may be empty or stale.");
            if(source.GetComponent<Selectable>() is Selectable selectable && selectable.transition==Selectable.Transition.ColorTint && selectable.targetGraphic)
            {
                var graphic=destination.GetComponent<Graphic>();
                if(graphic && selectable.targetGraphic.gameObject==source.gameObject)
                    graphic.color *= (selectable.interactable ? selectable.colors.normalColor : selectable.colors.disabledColor) * selectable.colors.colorMultiplier;
            }
        }
        void AddNote(string text) { if(!Notes.Contains(text)) Notes.Add(text); }
        TMP_FontAsset CopyFont(TMP_FontAsset source)
        {
            if(!source) return null;
            if(fonts.TryGetValue(source,out var existing)) return existing;
            var copy=Object.Instantiate(source); copy.hideFlags=HideFlags.HideAndDontSave;
            fonts.Add(source,copy); ownedResources.Add(copy);
            var textures=source.atlasTextures;
            copy.atlasPopulationMode=AtlasPopulationMode.Static;
            if(textures!=null) copy.atlasTextures=textures.ToArray();
            if(source.atlasPopulationMode!=AtlasPopulationMode.Static)
                AddNote("Preview font atlases are read-only. Characters not already in the atlas may appear as missing glyphs.");
            if(source.material) { copy.material=Object.Instantiate(source.material); ownedResources.Add(copy.material); copy.material.hideFlags=HideFlags.HideAndDontSave; if(copy.atlasTexture)copy.material.mainTexture=copy.atlasTexture; }
            if(source.fallbackFontAssetTable!=null) copy.fallbackFontAssetTable=source.fallbackFontAssetTable.Select(CopyFont).ToList();
            return copy;
        }
        static float Scale(CanvasScaler scaler, Vector2 resolution)
        {
            if(!scaler || !scaler.enabled) return 1;
            if(scaler.uiScaleMode==CanvasScaler.ScaleMode.ConstantPixelSize) return Mathf.Max(.01f,scaler.scaleFactor);
            if(scaler.uiScaleMode==CanvasScaler.ScaleMode.ConstantPhysicalSize)
            {
                float units=scaler.physicalUnit==CanvasScaler.Unit.Centimeters ? 2.54f : scaler.physicalUnit==CanvasScaler.Unit.Millimeters ? 25.4f : scaler.physicalUnit==CanvasScaler.Unit.Points ? 72 : scaler.physicalUnit==CanvasScaler.Unit.Picas ? 6 : 1;
                return Mathf.Max(.01f,scaler.fallbackScreenDPI/units);
            }
            float x=resolution.x/Mathf.Max(1,scaler.referenceResolution.x), y=resolution.y/Mathf.Max(1,scaler.referenceResolution.y);
            if(scaler.screenMatchMode==CanvasScaler.ScreenMatchMode.Expand) return Mathf.Min(x,y);
            if(scaler.screenMatchMode==CanvasScaler.ScreenMatchMode.Shrink) return Mathf.Max(x,y);
            return Mathf.Pow(2,Mathf.Lerp(Mathf.Log(x,2),Mathf.Log(y,2),scaler.matchWidthOrHeight));
        }
        internal Texture Render()
        {
            if(utility==null || !root) return null;
            utility.BeginPreview(new Rect(0,0,Resolution.x,Resolution.y),GUIStyle.none);
            Texture result=null;
            try { utility.Render(false,false); }
            finally { result=utility.EndPreview(); }
            return result;
        }
        internal Rect Bounds(RectTransform original, Rect view)
        {
            if(!original || !Copies.TryGetValue(original,out var copy) || !copy) return Rect.zero;
            var corners=new Vector3[4]; copy.GetWorldCorners(corners);
            Vector2 min=Vector2.one*float.MaxValue,max=Vector2.one*float.MinValue;
            foreach(var corner in corners)
            {
                var p=Camera.WorldToViewportPoint(corner);
                var gui=new Vector2(view.x+p.x*view.width,view.y+(1-p.y)*view.height);
                min=Vector2.Min(min,gui); max=Vector2.Max(max,gui);
            }
            return Rect.MinMaxRect(min.x,min.y,max.x,max.y);
        }
        internal RectTransform Pick(Vector2 mouse, Rect view)
        {
            for(int i=Elements.Count-1;i>=0;i--)
            {
                var original=Elements[i];
                if(!original || !Copies.TryGetValue(original,out var copy) || !copy.gameObject.activeInHierarchy || !copy.GetComponent<Graphic>() || !Bounds(original,view).Contains(mouse)) continue;
                bool clipped=false;
                for(var p=original.parent as RectTransform;p;p=p.parent as RectTransform)
                    if((p.GetComponent<Mask>() is Mask mask && mask.enabled || p.GetComponent<RectMask2D>() is RectMask2D rectMask && rectMask.enabled) && !Bounds(p,view).Contains(mouse)) { clipped=true; break; }
                if(!clipped) return original;
            }
            return null;
        }
        public void Dispose()
        {
            if(utility!=null) { utility.Cleanup(); utility=null; root=null; }
            else if(root) Object.DestroyImmediate(root);
            // TMP destroys its atlas textures in OnDestroy. Detach the borrowed,
            // read-only assets before releasing our private font objects.
            foreach(var font in fonts.Values) if(font) font.atlasTextures=Array.Empty<Texture2D>();
            foreach(var resource in ownedResources) if(resource) Object.DestroyImmediate(resource);
            ownedResources.Clear(); fonts.Clear(); Copies.Clear(); Elements.Clear();
        }
    }
}
