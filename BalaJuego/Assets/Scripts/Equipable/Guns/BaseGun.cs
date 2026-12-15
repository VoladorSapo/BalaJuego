using UnityEngine;
using UnityEngine.Assertions;
using TMPro;
using UnityEngine.Rendering;
using System;

public class BaseGun : ABaseEquipable, IGun {

    [SerializeField] protected int startBullets;
    [SerializeField] protected int currentBullets;


    [SerializeField] public Transform spawnPoint;
    [SerializeField] protected GameObject character;

    [SerializeField] protected bool shooting;

    [SerializeField] protected GameObject bullet;

   [SerializeField] protected TMP_Text bulletCount;

   protected gunRotate rotate;

    GunEnemyBehaviour gunEnemyController;

    [SerializeField] bool DestroyWhenOutOfBullets = false;

    private Action<int> _gunShoot;
    protected virtual void Awake()
    {
        Assert.IsNotNull(bullet);
        Assert.IsNotNull(bullet.GetComponent< IEffectSource>());
        _gunShoot = (int i) => { };
        rotate = GetComponent<gunRotate>();
        gunEnemyController = GetComponentInParent<GunEnemyBehaviour>();
        if (bulletCount != null)
        {
            bulletCount.text = currentBullets.ToString();
        }
       
    }

    protected override void Start()
    {
        base.Start();
        DestroyRespawnController respawnController = GetComponent<DestroyRespawnController>();
        if (respawnController != null)
        {
            respawnController.subscribeToRespawnAction(restart);
        }
    }
    public virtual void addBullets(int bul)
    {
        shooting = false;
        currentBullets += bul;
        bulletCount.text = currentBullets.ToString();

    }

    public virtual bool shoot()
    {

        if (!shooting)
        {
            if (currentBullets > 0)
            {
                shooting = true;
                shootAnim();
                return true;
            }
            runOutOfBullets();
            return false;
        }
        return false;
    }
    protected virtual void shootAnim()
    {
        if (gunEnemyController != null)
        {
            gunEnemyController.playAnimation("Load");
        }
        else
        {
            anim.Play("weaponShoot", anim.GetLayerIndex("B_Arm_Actions"));
        }
    }
    public virtual void spawnBullet()
    {
        currentBullets--;
        if( currentBullets <= 0)
        {
            runOutOfBullets();
        }
        bulletCount.text = currentBullets.ToString();
        IProyectile bul =   Instantiate(bullet, spawnPoint.position, Quaternion.identity).GetComponent<IProyectile>();
        //print(bul == null);
        //print(character == null);
        //print(rotate == null);
        //print(spawnPoint == null);
        bul.ActivateProyectileMovement(character.GetComponent<CharacterInteractor>(), spawnPoint.position, transform.eulerAngles.z);
    }
    
    public virtual void endShootAnim()
    {
        shooting = false;
    }
    public virtual void restart()
    {
        shooting = false;
        currentBullets = startBullets;
        if (bulletCount)
            bulletCount.text = currentBullets.ToString();
        //if(anim.HasState("gunIdle")) anim.Play("gunIdle");

    }
    public virtual int getBullets() => currentBullets;

    public virtual void setBullets(int bul)
    {
        currentBullets = bul;
        bulletCount.text = currentBullets.ToString();
    }

    public Animator getAnim() => anim;

    public virtual void setShooting(bool _shoot)
    {
        shooting = _shoot;
    }

    private void OnValidate()
    {
        if(bullet != null && bullet.GetComponent<IProyectile>() == null)
        {
            Debug.LogError("The bullet should implement the IProyectile interface");
            bullet = null;
        }
    }



    //public void setOwner(PlayerInteractor shoot, bool resetToStartingBullets = true)
    //{
    //    bulletCount = shoot.GetComponentInChildren<TMP_Text>();
    //    if (resetToStartingBullets)
    //    {
    //        setBullets(startBullets);
    //    }
    //}
    public override void Grab(CharacterInteractor character)
    {
        this.character = character.gameObject;
        base.Grab(character);
        anim = character.GetComponent<PlayerInteractor>().anim;
        bulletCount = character.GetComponentInChildren<TMP_Text>();
        bulletCount.text = currentBullets.ToString();

        // setBullets(startBullets);
    }

    public override void Action(CharacterInteractor interactor, float angle)
    {
        shoot();
    }

    public virtual void runOutOfBullets()
    {
        if (DestroyWhenOutOfBullets)
        {
            DestroyEquipment();
        }
    }

    public void subscribeToGunShoot(Action<int> action) {
        _gunShoot += action;
    }

    public void unsubscribeToGunShoot(Action<int> action) {
        _gunShoot -= action;
    }
}
