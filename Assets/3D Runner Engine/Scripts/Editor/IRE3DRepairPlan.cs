using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace InfiniteRunnerEngine3D.EditorTools
{
    internal sealed class IRE3DRepairAction
    {
        internal Component Owner;
        internal Object Candidate;
        internal string Property, Snapshot, CandidateSnapshot, Location;
        internal Transform Root;
        internal Scene Scene;
        internal bool CreateAnimator, Selected;
        internal string Proposal => CreateAnimator ? "1. Create Animator on this object → 2. Assign m_Animator → 3. Validate" :
            "1. Assign " + (Candidate ? Candidate.name : "unavailable") + " → 2. Validate (depends on the same unique candidate)";
    }

    internal sealed class IRE3DRepairPlan
    {
        internal readonly List<IRE3DRepairAction> Actions = new List<IRE3DRepairAction>();
        internal string Summary = "Preview only. Nothing has been changed. Select the corrections to apply.";
        internal bool Consumed;
        internal static bool Editable(Component owner) => owner && !EditorUtility.IsPersistent(owner) &&
            owner.gameObject.scene.IsValid() && owner.gameObject.scene.isLoaded &&
            !EditorSceneManager.IsPreviewScene(owner.gameObject.scene) &&
            PrefabStageUtility.GetPrefabStage(owner.gameObject) == null;

        internal static IRE3DRepairPlan Create(IEnumerable<Component> owners)
        {
            var plan = new IRE3DRepairPlan();
            foreach (var owner in owners.Where(Editable).Distinct())
                foreach (string path in IRE3DEditorSafety.MissingReferences(owner))
                {
                    var candidate = IRE3DEditorSafety.Candidate(owner, path);
                    bool create = owner is D3AnimationManager && path == "m_Animator" &&
                        owner.GetComponents<Animator>().Length == 0 && owner.GetComponents<D3AnimationManager>().Length == 1;
                    if (!candidate && !create) continue;
                    plan.Actions.Add(new IRE3DRepairAction {
                        Owner = owner, Property = path, Candidate = candidate, CreateAnimator = create,
                        Root = owner.transform.root, Scene = owner.gameObject.scene,
                        Snapshot = EditorJsonUtility.ToJson(owner), CandidateSnapshot = candidate ? EditorJsonUtility.ToJson(candidate) : "",
                        Location = owner.gameObject.scene.name + " / " + AnimationUtility.CalculateTransformPath(owner.transform, null)
                    });
                }
            return plan;
        }

        internal bool IsCurrent(out string reason)
        {
            reason = "";
            if (Consumed || EditorApplication.isPlayingOrWillChangePlaymode) { reason = "Refresh the preview in Edit Mode."; return false; }
            foreach (var action in Actions.Where(a => a.Selected))
            {
                if (!Editable(action.Owner) || action.Owner.transform.root != action.Root || action.Owner.gameObject.scene != action.Scene ||
                    EditorJsonUtility.ToJson(action.Owner) != action.Snapshot)
                { reason = "An object or its scene/context changed. Refresh the preview; nothing was applied."; return false; }
                using (var so = new SerializedObject(action.Owner))
                {
                    var property = so.FindProperty(action.Property);
                    if (property == null || property.propertyType != SerializedPropertyType.ObjectReference || property.objectReferenceValue)
                    { reason = "The property is no longer an empty reference. Refresh the preview."; return false; }
                }
                if (action.CreateAnimator)
                {
                    if (action.Owner.GetComponents<Animator>().Length != 0 || action.Owner.GetComponents<D3AnimationManager>().Length != 1)
                    { reason = "Animator context changed. Refresh the preview."; return false; }
                }
                else if (!action.Candidate || IRE3DEditorSafety.Candidate(action.Owner, action.Property) != action.Candidate ||
                    EditorJsonUtility.ToJson(action.Candidate) != action.CandidateSnapshot)
                { reason = "The candidate changed or became ambiguous. Refresh the preview."; return false; }
            }
            return true;
        }

        internal bool Apply(Action<int> testAfterAction = null)
        {
            if (!IsCurrent(out var reason)) { Summary = reason; return false; }
            var selected = Actions.Where(a => a.Selected).ToArray();
            if (selected.Length == 0) { Summary = "No corrections selected. Nothing changed."; return false; }
            var dirty = selected.Select(a => a.Scene).Distinct().ToDictionary(s => s, s => s.isDirty);
            var completed = new List<string>();
            Undo.IncrementCurrentGroup(); int group = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("IRE3D Scene Health corrections");
            try
            {
                Undo.RegisterCompleteObjectUndo(selected.Select(a => (Object)a.Owner).Distinct().ToArray(), "IRE3D Scene Health corrections");
                for (int i = 0; i < selected.Length; i++)
                {
                    var action = selected[i];
                    Object value = action.CreateAnimator ? Undo.AddComponent<Animator>(action.Owner.gameObject) : action.Candidate;
                    if (!value) throw new InvalidOperationException("Could not create/resolve the component.");
                    using (var so = new SerializedObject(action.Owner))
                    {
                        var property = so.FindProperty(action.Property);
                        if (property == null || property.objectReferenceValue) throw new InvalidOperationException("The reference changed during application.");
                        property.objectReferenceValue = value;
                        so.ApplyModifiedProperties();
                    }
                    IRE3DEditorSafety.Changed(action.Owner);
                    using (var verify = new SerializedObject(action.Owner))
                        if (verify.FindProperty(action.Property)?.objectReferenceValue != value) throw new InvalidOperationException("Reference validation failed.");
                    completed.Add(action.Location + " / " + action.Property + (action.CreateAnimator ? " (created Animator, assigned and validated)" : " (assigned and validated)"));
                    testAfterAction?.Invoke(i);
                }
                Undo.FlushUndoRecordObjects(); Undo.CollapseUndoOperations(group);
                Summary = "Applied " + completed.Count + " corrections in one Undo group. No scene or asset was saved.\n" + string.Join("\n", completed);
                Consumed = true;
                return true;
            }
            catch (Exception ex)
            {
                try
                {
                    Undo.FlushUndoRecordObjects(); Undo.RevertAllDownToGroup(group);
                    bool restored = selected.All(a => a.Owner && EditorJsonUtility.ToJson(a.Owner) == a.Snapshot &&
                        (!a.CreateAnimator || a.Owner.GetComponents<Animator>().Length == 0));
                    Summary = "Application failed: " + ex.Message + "\n" + (restored ? "All recorded corrections were reverted and verified." :
                        "Rollback could not be fully verified. Inspect affected objects; nothing was saved.") +
                        "\nOperations reached before rollback: " + completed.Count + "\n" + string.Join("\n", completed);
                    if (dirty.Any(s => !s.Value && s.Key.isDirty))
                        Summary += "\nUnity retained a scene dirty flag after Undo rollback. No scene was saved; review it before saving.";
                }
                catch (Exception rollback)
                { Summary = "Application failed: " + ex.Message + "\nRollback failed: " + rollback.Message + "\nInspect these objects before continuing:\n" + string.Join("\n", selected.Select(a => a.Location + " / " + a.Property)); }
                Consumed = true;
                return false;
            }
        }
    }
}
