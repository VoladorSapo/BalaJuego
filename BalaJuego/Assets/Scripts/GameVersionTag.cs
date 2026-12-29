using System;
using System.Globalization;
using TMPro;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

[RequireComponent(typeof(TMP_Text))]
public class GameVersionTMP : MonoBehaviour
{
    [SerializeField] private string prefix = "prototype";
    [SerializeField] private string dateFormat = "dd/MM/yy";

    private TMP_Text _label;

#if UNITY_EDITOR
    [ContextMenu("Stamp Version & Date Now")]
    public void StampVersionAndDateEditor()
    {
        if (_label == null)
            _label = GetComponent<TMP_Text>();

        string dateStr = DateTime.Now.ToString(dateFormat, CultureInfo.InvariantCulture);
        string stampedText = $"{prefix} {Application.version} - {dateStr}";

        Undo.RecordObject(_label, "Stamp Game Version");
        _label.text = stampedText;
        EditorUtility.SetDirty(_label);
    }
#endif
}