public class PlayerHasFreeHandCondition : CharacterHasFreeHandCondition {


    public override void Start() {
        print(ServiceLocator.Instance.Get<ILevelController>());
        print(ServiceLocator.Instance.Get<ILevelController>().getPlayer());
        print(ServiceLocator.Instance.Get<ILevelController>().getPlayer().GetComponent<CharacterInteractor>());
        character = ServiceLocator.Instance.Get<ILevelController>().getPlayer().GetComponent<CharacterInteractor>();
        base.Start();
    }
}
