using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

[CustomPropertyDrawer(typeof(CustomConditionWrapper))]
public class ECustomConditionWrapper : PropertyDrawer
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public override VisualElement CreatePropertyGUI(SerializedProperty property)
    {
        var root = new VisualElement();
        SerializedProperty defaultCondition = property.FindPropertyRelative("hasCustomCondition");
        SerializedProperty condition = property.FindPropertyRelative("condition");

        var defaultField = new PropertyField(defaultCondition);
        var conditionField = new PropertyField(condition);

        root.Add(defaultField);
        root.Add(conditionField);
        
        conditionField.style.display = defaultCondition.boolValue ? DisplayStyle.Flex : DisplayStyle.None;
        defaultField.RegisterValueChangeCallback(evt =>
        {
            conditionField.style.display = evt.changedProperty.boolValue
                ? DisplayStyle.Flex
                : DisplayStyle.None;
        });
        return root;
    }

}
