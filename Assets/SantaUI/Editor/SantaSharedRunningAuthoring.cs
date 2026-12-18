using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace SantaEndless.Editor
{
    // Explicit authoring step, not an automatic import hook. Run after the
    // supplied source files have imported and a restore point has been made.
    public static class SantaSharedRunningAuthoring
    {
        const string Folder="Assets/Runner/Characters/SharedMotion/";
        static readonly string[] Controllers={
            "Assets/Runner/Characters/Santa/Athletic/SantaAthletic.controller",
            "Assets/3D Runner Engine/Animators/CharacterAnimationGame.controller"
        };

        [MenuItem("Santa/Gameplay/Install shared running animations")]
        public static void Install()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Exit Play Mode before authoring animations.");
            // Validate both current graphs before modifying a controller.
            var graphs=Controllers.Select(ValidateController).ToArray();
            var run=Import("Shared_Run_InPlace.fbx","Shared_Run",true,false);
            var intro=Import("Shared_TurnToRun_InPlace.fbx","Shared_TurnToRun",false,false);
            var flip=Import("Shared_ForwardFlip_InPlace.fbx","Shared_ForwardFlip",false,true);
            foreach(var graph in graphs)
            {
                Apply(graph,run,intro,flip);
                AssetDatabase.SaveAssetIfDirty(graph.controller);
            }
            SantaSharedContactAuthoring.CalibratePlayers();
            Debug.Log("[Santa] Shared running clips installed on both existing player controllers. Verify all eight characters and native contacts before approval.");
        }

        static AnimationClip Import(string file,string clipName,bool loop,bool trimFlip)
        {
            string path=Folder+file;
            var importer=AssetImporter.GetAtPath(path) as ModelImporter;
            if(!importer) throw new InvalidOperationException("Missing supplied motion: "+path);
            importer.importAnimation=true;
            importer.animationType=ModelImporterAnimationType.Human;
            importer.avatarSetup=ModelImporterAvatarSetup.CreateFromThisModel;
            importer.SaveAndReimport();
            importer=(ModelImporter)AssetImporter.GetAtPath(path);
            var defaults=importer.defaultClipAnimations;
            if(defaults.Length!=1)
                throw new InvalidOperationException("Expected one source take: "+path);
            var cfg=defaults[0];
            cfg.name=clipName;
            // The original 34-frame flip contains lead-in steps and landing
            // recovery. Start at original frame 10, finish at frame 28 so the
            // airborne rotation follows the existing jump impulse.
            if(trimFlip)
            {
                float first=cfg.firstFrame;
                if(cfg.lastFrame-first<27) throw new InvalidOperationException("Unexpected flip frame range: "+path);
                cfg.firstFrame=first+9;
                cfg.lastFrame=first+27;
            }
            if(clipName=="Shared_TurnToRun")
            {
                // In the supplied 52-frame take the body is already facing
                // the road at frame 30. The remaining frames contain ordinary
                // running steps, which must begin with real world movement.
                if(cfg.lastFrame-cfg.firstFrame<29)
                    throw new InvalidOperationException("Unexpected turn frame range: "+path);
                cfg.lastFrame=cfg.firstFrame+29;
            }
            cfg.loopTime=loop;
            cfg.loopPose=loop;
            cfg.lockRootRotation=true;
            cfg.lockRootPositionXZ=true;
            cfg.lockRootHeightY=true;
            cfg.keepOriginalOrientation=true;
            cfg.keepOriginalPositionXZ=true;
            cfg.keepOriginalPositionY=true;
            cfg.heightFromFeet=false;
            importer.clipAnimations=new[]{cfg};
            importer.SaveAndReimport();
            var clip=AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>()
                .FirstOrDefault(x=>x.name==clipName);
            var avatar=AssetDatabase.LoadAllAssetsAtPath(path).OfType<Avatar>().FirstOrDefault();
            if(!clip || !clip.humanMotion || !avatar || !avatar.isValid || !avatar.isHuman)
                throw new InvalidOperationException("Humanoid import was not valid: "+path+"; configure source Avatar before continuing.");
            return clip;
        }

        sealed class Graph
        {
            public AnimatorController controller;
            public AnimatorStateMachine machine;
            public AnimatorState run,jump;
            public BlendTree runMagnet;
            public int runChild;
        }
        static Graph ValidateController(string path)
        {
            var c=AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
            if(!c || c.layers.Length==0 || c.layers[0].stateMachine==null)
                throw new InvalidOperationException("Unexpected player controller: "+path);
            var m=c.layers[0].stateMachine;
            var run=Find(m,"Rum");var jump=Find(m,"Jump");
            var blend=run?run.motion as BlendTree:null;
            if(!run || !jump || !blend || blend.blendParameter!="IsMagnet" ||
                !c.parameters.Any(p=>p.name=="JumpSpeed") ||
                !c.parameters.Any(p=>p.name=="AnimationGrounded"))
                throw new InvalidOperationException("Existing run / magnet / jump graph differs: "+path);
            var children=blend.children;
            int normal=Array.FindIndex(children,x=>Mathf.Approximately(x.threshold,0f));
            if(normal<0 || children.Length!=2)
                throw new InvalidOperationException("Could not isolate normal locomotion branch: "+path);
            return new Graph {controller=c,machine=m,run=run,jump=jump,runMagnet=blend,runChild=normal};
        }
        static AnimatorState Find(AnimatorStateMachine machine,string name)
            => machine.states.Select(x=>x.state).FirstOrDefault(x=>x.name==name);

        static void Apply(Graph g,AnimationClip run,AnimationClip intro,AnimationClip flip)
        {
            // Keep the existing magnet branch and all original states, jump
            // clips, equipment, action transitions and parameters.
            Undo.RecordObject(g.runMagnet,"Install normal running clip");
            var children=g.runMagnet.children;
            var child=children[g.runChild];
            child.motion=run;
            child.timeScale=1.50f;
            children[g.runChild]=child;
            g.runMagnet.children=children;
            EditorUtility.SetDirty(g.runMagnet);

            var turn=Find(g.machine,"SantaRunIntro")??g.machine.AddState("SantaRunIntro");
            Undo.RecordObject(turn,"Set run intro");
            turn.motion=intro;
            turn.speed=.93f;
            turn.speedParameterActive=false;
            turn.iKOnFeet=false;
            turn.writeDefaultValues=g.run.writeDefaultValues;
            // The HUD controls start, pause and release of the movement gate.
            // This state must not independently fire an early gameplay start.
            foreach(var transition in turn.transitions) turn.RemoveTransition(transition);
            EditorUtility.SetDirty(turn);

            var action=Find(g.machine,"SantaRunningFlip")??g.machine.AddState("SantaRunningFlip");
            Undo.RecordObject(action,"Set forward flip");
            action.motion=flip;
            action.speed=1f;
            action.speedParameter="JumpSpeed";
            action.speedParameterActive=true;
            action.iKOnFeet=false;
            action.writeDefaultValues=g.jump.writeDefaultValues;
            foreach(var transition in action.transitions) action.RemoveTransition(transition);
            var landing=action.AddTransition(g.run);
            landing.hasExitTime=false;
            landing.hasFixedDuration=true;
            landing.duration=.10f;
            landing.AddCondition(AnimatorConditionMode.If,0,"AnimationGrounded");
            EditorUtility.SetDirty(action);
            EditorUtility.SetDirty(g.machine);
            EditorUtility.SetDirty(g.controller);
        }
    }
}
