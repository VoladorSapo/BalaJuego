public class PlayerHasFreeHandCondition : CharacterHasFreeHandCondition {


    public override void Start() {
        character = ServiceLocator.Instance.Get<ILevelController>().getPlayer().GetComponent<CharacterInteractor>();
        base.Start();
    }
}
