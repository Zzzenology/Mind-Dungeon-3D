using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

public static class CreeazaControllerMonstru
{
    [MenuItem("Tools/Create Game Controller for Monster")]
    public static void CreateController()
    {
        string basePath = "Assets/RPG Monster DUO PBR Polyart/Animations/TurtleShell/";
        string savePath = "Assets/RPG Monster DUO PBR Polyart/Animators/TurtleShellGame.controller";

        AnimationClip idleBattle = AssetDatabase.LoadAssetAtPath<AnimationClip>(basePath + "IdleBattle_TurtleShell_Anim.fbx");
        AnimationClip attack01  = AssetDatabase.LoadAssetAtPath<AnimationClip>(basePath + "Attack01_TurtleShell_Anim.fbx");
        AnimationClip attack02  = AssetDatabase.LoadAssetAtPath<AnimationClip>(basePath + "Attack02_TurtleShell_Anim.fbx");
        AnimationClip getHit    = AssetDatabase.LoadAssetAtPath<AnimationClip>(basePath + "GetHit_TurtleShell_Anim.fbx");
        AnimationClip die       = AssetDatabase.LoadAssetAtPath<AnimationClip>(basePath + "Die_TurtleShell_Anim.fbx");
        AnimationClip victory   = AssetDatabase.LoadAssetAtPath<AnimationClip>(basePath + "Victory_TurtleShell_Anim.fbx");

        if (idleBattle == null)
        {
            Debug.LogError("Nu am gasit animatiile! Verifica calea: " + basePath);
            return;
        }

        AssetDatabase.DeleteAsset(savePath);

        AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(savePath);
        controller.RemoveLayer(0);
        controller.AddLayer("Base Layer");
        AnimatorStateMachine sm = controller.layers[0].stateMachine;

        controller.AddParameter("Attack", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("GetHit", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("Die", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("Victory", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("AttackIndex", AnimatorControllerParameterType.Int);

        AnimatorState idleState = sm.AddState("IdleBattle");
        idleState.motion = idleBattle;
        idleState.writeDefaultValues = false;
        sm.defaultState = idleState;

        AddAnyStateTrigger(controller, sm, idleState, "Attack01", attack01, "Attack", "AttackIndex", 0);
        AddAnyStateTrigger(controller, sm, idleState, "Attack02", attack02, "Attack", "AttackIndex", 1);
        AddAnyStateTrigger(controller, sm, idleState, "GetHit",   getHit,   "GetHit",   null, 0);
        AddAnyStateTrigger(controller, sm, idleState, "Die",      die,      "Die",      null, 0);
        AddAnyStateTrigger(controller, sm, idleState, "Victory",  victory,  "Victory",  null, 0);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("Controller salvat la: " + savePath);
        Selection.activeObject = controller;
    }

    static void AddAnyStateTrigger(AnimatorController ctrl, AnimatorStateMachine sm,
        AnimatorState idle, string stateName, AnimationClip clip,
        string triggerName, string intParamName, int intValue)
    {
        AnimatorState state = sm.AddState(stateName);
        state.motion = clip;
        state.writeDefaultValues = false;

        AnimatorStateTransition tr = sm.AddAnyStateTransition(state);
        tr.canTransitionToSelf = false;
        tr.hasExitTime = false;
        tr.duration = 0.25f;
        tr.AddCondition(AnimatorConditionMode.If, 0, triggerName);

        if (!string.IsNullOrEmpty(intParamName))
        {
            tr.AddCondition(AnimatorConditionMode.Equals, intValue, intParamName);
        }

        AnimatorStateTransition exit = state.AddTransition(idle);
        exit.hasExitTime = true;
        exit.exitTime = 0.95f;
        exit.duration = 0.1f;
    }
}
