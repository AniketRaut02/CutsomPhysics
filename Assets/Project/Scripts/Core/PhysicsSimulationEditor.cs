using UnityEngine;
using UnityEditor;
[CustomEditor(typeof(PhysicsSimulation))]
public class PhysicsSimulationEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        PhysicsSimulation sim = (PhysicsSimulation)target;
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Simulation Control", EditorStyles.boldLabel);

        if(GUILayout.Button("Step One tick(0.02s)", GUILayout.Height(30)))
        {
            sim.TriggerStep();
        }
        if (sim.isPaused)
        {
            EditorGUILayout.HelpBox("Simulation is PAUSED. Use the button to step.", MessageType.Info);
        }
    }
}
