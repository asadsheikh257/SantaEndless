using System;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace InfiniteRunnerEngine3D.EditorTools
{
    internal static class IRE3DUIEditing
    {
        static readonly Dictionary<Type, HashSet<string>> Allowed = new Dictionary<Type, HashSet<string>>
        {
            {typeof(RectTransform),new HashSet<string>{"m_AnchoredPosition","m_SizeDelta","m_AnchorMin","m_AnchorMax","m_Pivot"}},
            {typeof(Text),new HashSet<string>{"m_Text","m_Color","m_FontData.m_FontSize","m_FontData.m_Alignment"}},
            {typeof(TextMeshProUGUI),new HashSet<string>{"m_text","m_fontSize","m_fontColor","m_HorizontalAlignment","m_VerticalAlignment"}},
            {typeof(Image),new HashSet<string>{"m_Sprite","m_Color"}},
            {typeof(RawImage),new HashSet<string>{"m_Texture","m_Color"}}
        };

        internal static bool Editable(Component target)
        {
            return target && !EditorApplication.isPlayingOrWillChangePlaymode && !EditorUtility.IsPersistent(target)
                && target.gameObject.scene.IsValid() && target.gameObject.scene.isLoaded
                && !EditorSceneManager.IsPreviewScene(target.gameObject.scene)
                && PrefabStageUtility.GetPrefabStage(target.gameObject)==null
                && (target.hideFlags & HideFlags.NotEditable)==0;
        }
        internal static Object Controller(RectTransform rect, string property)
        {
            if(!rect) return null;
            if(rect.GetComponent<Canvas>() is Canvas canvas && canvas && canvas.isRootCanvas) return canvas;
            if(rect.drivenByObject) return rect.drivenByObject;
            var group=rect.parent ? rect.parent.GetComponent<LayoutGroup>() : null;
            var element=rect.GetComponent<LayoutElement>();
            if(group && group.enabled && !(element && element.enabled && element.ignoreLayout)) return group;
            var fitter=rect.GetComponent<ContentSizeFitter>();
            if(fitter && fitter.enabled && (fitter.horizontalFit!=ContentSizeFitter.FitMode.Unconstrained || fitter.verticalFit!=ContentSizeFitter.FitMode.Unconstrained)
                && property=="m_SizeDelta") return fitter;
            var aspect=rect.GetComponent<AspectRatioFitter>();
            if(aspect && aspect.enabled && aspect.aspectMode!=AspectRatioFitter.AspectMode.None) return aspect;
            // Serialized control geometry is owned by the control, even on inactive screens.
            for(Transform t=rect;t;t=t.parent)
            {
                if(t.GetComponent<Slider>() is Slider slider && slider.enabled && (slider.fillRect==rect || slider.handleRect==rect)) return slider;
                if(t.GetComponent<ScrollRect>() is ScrollRect scroll && scroll.enabled && scroll.content==rect) return scroll;
                if(t.GetComponent<Scrollbar>() is Scrollbar bar && bar.enabled && bar.handleRect==rect) return bar;
            }
            return null;
        }
        internal static string Restriction(Component target, string property)
        {
            if(!Editable(target)) return "Read-only: edits are limited to scene instances outside Play Mode and Prefab Mode.";
            if(target is RectTransform rt && Controller(rt,property) is Object controller && controller)
                return "Controlled by " + controller.GetType().Name + ". Use its Inspector.";
            if(target is Text text && property=="m_FontData.m_FontSize" && text.resizeTextForBestFit) return "Font size is controlled by Best Fit.";
            if(target is TMP_Text tmp && property=="m_fontSize" && tmp.enableAutoSizing) return "Font size is controlled by Auto Size.";
            return null;
        }
        internal static bool Write(Component target, string property, Action<SerializedProperty> change)
        {
            if(!target || !Allowed.TryGetValue(target.GetType(),out var allowed) || !allowed.Contains(property) || Restriction(target,property)!=null) return false;
            using(var data=new SerializedObject(target))
            {
                data.Update(); var p=data.FindProperty(property); if(p==null) return false;
                Undo.SetCurrentGroupName("Edit UI " + target.name);
                change(p);
                bool changed=data.ApplyModifiedProperties();
                if(changed) IRE3DEditorSafety.Changed(target);
                return changed;
            }
        }
        internal sealed class RectProposal
        {
            internal readonly RectTransform Target;
            readonly Transform parent;
            readonly Vector2 beforePosition, beforeSize, anchorMin,anchorMax,pivot;
            readonly Quaternion rotation;
            readonly Vector3 scale;
            readonly Matrix4x4 parentMatrix;
            internal Vector2 Position, Size;
            internal RectProposal(RectTransform target)
            {
                Target=target; parent=target.parent;
                Position=beforePosition=target.anchoredPosition; Size=beforeSize=target.sizeDelta;
                anchorMin=target.anchorMin; anchorMax=target.anchorMax; pivot=target.pivot;
                rotation=target.localRotation; scale=target.localScale;
                parentMatrix=parent ? parent.localToWorldMatrix : Matrix4x4.identity;
            }
            internal bool Valid => Editable(Target) && Target.parent==parent && Target.anchoredPosition==beforePosition
                && Target.sizeDelta==beforeSize && Target.anchorMin==anchorMin && Target.anchorMax==anchorMax
                && Target.pivot==pivot && Target.localRotation==rotation && Target.localScale==scale
                && (!parent || parent.localToWorldMatrix==parentMatrix);
            internal bool Apply(bool resize)
            {
                if(!Valid || Restriction(Target,resize ? "m_SizeDelta":"m_AnchoredPosition")!=null) return false;
                // A drag writes exactly one serialized Vector2; anchored Z is untouched.
                return Write(Target,resize ? "m_SizeDelta":"m_AnchoredPosition",p=>p.vector2Value=resize ? Size : Position);
            }
        }
    }
}
