using UnityEditor;
using UnityEngine;
[CustomEditor(typeof(LevelAreaController))]

public class ELevelAreaController : Editor
{
    public override void OnInspectorGUI() {
        LevelAreaController data = target as LevelAreaController;
        base.OnInspectorGUI();
        if (!Application.isPlaying) {
            if (GUILayout.Button("Auto Find Enemies")) {
                Undo.RecordObject(data, "Auto Find Enemies");
                data.findAllEnemies();
                PrefabUtility.RecordPrefabInstancePropertyModifications(data);
            }
        }
    }
}
