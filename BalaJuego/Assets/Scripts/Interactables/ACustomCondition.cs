using System;
using UnityEngine;

public abstract class ACustomCondition : MonoBehaviour
{
    //Para permitir negar ciertas condiciones.
    [SerializeField] protected bool Opposite;
    [SerializeField] protected bool DefaultWhenUnvalid = false;
   protected Action<bool> conditionChangeDetected;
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
    public void subscribeConditionChange(Action<bool> conditionChangeDetected) {
        this.conditionChangeDetected += conditionChangeDetected;
    }
}

