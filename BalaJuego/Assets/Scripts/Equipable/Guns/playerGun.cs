using UnityEngine;

public class playerGun: BaseGun
{
    PlayerInteractor playerShoot;
   //[SerializeField] private new Animator anim;

    public override void endShootAnim()
    {
        base.endShootAnim();
        playerShoot.endShootAnimation();
    }
    protected override void Awake()
    {
        base.Awake();
        playerShoot = gameObject.GetComponentInParent<PlayerInteractor>();
    }
    protected override void shootAnim()
    {
        anim.Play("gunShoot", anim.GetLayerIndex("B_Arm_Actions"));
    }

}