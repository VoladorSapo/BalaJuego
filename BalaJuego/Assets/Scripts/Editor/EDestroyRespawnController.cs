using UnityEngine;
using UnityEditor;
[CustomEditor(typeof(DestroyRespawnController))]

public class EDestroyRespawnController : Editor
{
    public override void OnInspectorGUI() {
        base.OnInspectorGUI();
        DestroyRespawnController data = (DestroyRespawnController)target;
        if (Application.isPlaying) {
            if (GUILayout.Button("Update Respawn Position")) {
                data.SetTransform();
                data.setRespawn(true);
            }
            if (GUILayout.Button("Restart")) {
                data.InvokeRespawn();
            }
        }
    }
}