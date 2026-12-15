public class PlayerHasAmmoCondition : CharacterHasAmmoCondition
{


    public override void Start() {
        character = ServiceLocator.Instance.Get<ILevelController>().getPlayer().GetComponent<CharacterInteractor>();
        base.Start();
    }
}
