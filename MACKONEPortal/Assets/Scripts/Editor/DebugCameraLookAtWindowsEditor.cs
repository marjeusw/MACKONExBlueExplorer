using System;
using System.Runtime.InteropServices;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(DebugCameraLookAtWindows))]
public class DebugCameraLookAtWindowsEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DebugCameraLookAtWindows handler = target as DebugCameraLookAtWindows;

        if (!Application.isPlaying)
            base.OnInspectorGUI();
        else
        {
            EditorGUILayout.BeginHorizontal();

            EditorGUILayout.BeginVertical();
            if (GUILayout.Button("Next")) handler.LookAt(DebugCameraLookAtWindows.MackDepartments.Next);
            if (GUILayout.Button("Magic")) handler.LookAt(DebugCameraLookAtWindows.MackDepartments.Magic);
            EditorGUILayout.EndVertical();

            EditorGUILayout.BeginVertical();
            if (GUILayout.Button("Emotioneers")) handler.LookAt(DebugCameraLookAtWindows.MackDepartments.Emotioneers);
            if (GUILayout.Button("Studios")) handler.LookAt(DebugCameraLookAtWindows.MackDepartments.Studios);
            EditorGUILayout.EndVertical();

            EditorGUILayout.EndHorizontal();
            if (GUILayout.Button("Reset")) handler.LookAway();
        }
    }
}
