using UnityEngine;
using UnityEngine.TextCore.Text;

public class CharacterHasAmmoCondition : ACustomCondition
{
    [SerializeField] protected  CharacterInteractor character;
    protected override bool conditionMethod()
    {
        return character.getGun().getBullets() > 0;
    }
    protected override bool Validate()
    {
        return character != null && character.getGun() != null;
    }
}
