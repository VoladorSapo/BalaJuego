using UnityEngine;

public class CharacterHasFreeHandCondition : ACustomCondition {
    [SerializeField] protected CharacterInteractor character;
    protected override bool conditionMethod() {
        return character.getEquipment() == null;
    }
    protected override bool Validate() {
        return character != null;
    }
    public virtual void Start() {
        character.subscribeToPlayerGunChange((characterGunChangeData data) => conditionChangeDetected?.Invoke(Check()));
    }
}
