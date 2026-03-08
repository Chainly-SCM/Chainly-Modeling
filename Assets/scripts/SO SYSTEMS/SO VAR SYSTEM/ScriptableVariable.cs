using UnityEngine;

public abstract class ScriptableVariable : ScriptableObject
{
    public abstract void ResetValue();
}

[System.Serializable]
public class IntReference
{
    public bool useConstant = true;
    public int constantValue;
    public IntVariable variable;

    public int Value
    {
        get => useConstant ? constantValue : variable.Value;
        set
        {
            if (useConstant)
                constantValue = value;
            else
                variable.Value = value;
        }
    }
}

[CreateAssetMenu(menuName = "Scriptable Variables/Int")]
public class IntVariable : ScriptableVariable
{
    public int Value;
    public int defaultValue;

    public override void ResetValue()
    {
        Value = defaultValue;
    }
}

[CreateAssetMenu(menuName = "Scriptable Variables/Float")]
public class FloatVariable : ScriptableVariable
{
    public float Value;
    public float defaultValue;

    public override void ResetValue()
    {
        Value = defaultValue;
    }
}

[CreateAssetMenu(menuName = "Scriptable Variables/Bool")]
public class BoolVariable : ScriptableVariable
{
    public bool Value;
    public bool defaultValue;

    public override void ResetValue()
    {
        Value = defaultValue;
    }
}

[CreateAssetMenu(menuName = "Scriptable Variables/String")]
public class StringVariable : ScriptableVariable
{
    public string Value;
    public string defaultValue;

    public override void ResetValue()
    {
        Value = defaultValue;
    }
}

[CreateAssetMenu(menuName = "Scriptable Variables/Vector3")]
public class Vector3Variable : ScriptableVariable
{
    public Vector3 Value;
    public Vector3 defaultValue;

    public override void ResetValue()
    {
        Value = defaultValue;
    }
}