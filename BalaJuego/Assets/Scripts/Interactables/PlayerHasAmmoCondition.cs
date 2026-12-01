public class PlayerHasAmmoCondition : CharacterHasAmmoCondition
{
    private void Start()
    {
        character = ServiceLocator.Instance.Get<ILevelController>().getPlayer().GetComponent<CharacterInteractor>();
    }
}
