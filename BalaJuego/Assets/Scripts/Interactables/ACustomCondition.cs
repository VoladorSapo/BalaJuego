using UnityEngine;

public abstract class ACustomCondition : MonoBehaviour
{
    //Para permitir negar ciertas condiciones.
    [SerializeField] protected bool Opposite;
    [SerializeField] protected bool DefaultWhenUnvalid = false;

    public bool Check()
    {
        if (Validate())
        {
            return Opposite ? !conditionMethod() : conditionMethod();
        }
        else
        {
            return DefaultWhenUnvalid;
        }
    }
    protected abstract bool conditionMethod();
    protected abstract bool Validate();

}

