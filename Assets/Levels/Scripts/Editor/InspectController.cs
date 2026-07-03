using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;

public class InspectController
{
    [MenuItem("Tools/Inspect Pebble Controller")]
    public static void Go()
    {
        var path = "Assets/Levels/Animations/Enemy/Pebble/pebble.controller";
        var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
        if (controller == null)
        {
            Debug.LogError("Controller not found!");
            return;
        }

        foreach (var layer in controller.layers)
        {
            Debug.Log($"Layer: {layer.name}");
            InspectStateMachine(layer.stateMachine);
        }
    }

    private static void InspectStateMachine(AnimatorStateMachine stateMachine)
    {
        foreach (var state in stateMachine.states)
        {
            Debug.Log($"  State: {state.state.name}");
            foreach (var trans in state.state.transitions)
            {
                string conds = "";
                foreach (var cond in trans.conditions)
                {
                    conds += $"{cond.parameter} {cond.mode} {cond.threshold}, ";
                }
                Debug.Log($"    Transition to {trans.destinationState?.name ?? "Exit"} | Conditions: {conds}");
            }
        }
    }
}
