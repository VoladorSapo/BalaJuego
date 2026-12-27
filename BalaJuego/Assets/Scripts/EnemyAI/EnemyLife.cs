using UnityEngine;

public class EnemyLife : ACharacterLife
{
    [SerializeField] GameObject gun;
    [SerializeField] GameObject head;
    [SerializeField] GameObject countText;
    [SerializeField] Vector3 bodyMovePos;

    [field:SerializeField] public Transform agathaExecutionEndPosition {  get; private set; }

    AEnemyBehaviour behaviour;
    public override void Die()
    {
        dead = true;
        behaviour.stateMachine.ForceSetState(new EnemyDeadState(behaviour),false);
        GetComponent<AEnemyBehaviour>().stunedCollider.enabled = false;
        // collider.gameObject.SetActive(false);
        if (melee)
        {

            spriteParent.SetActive(true);
            if (GetComponent<GunEnemyBehaviour>() != null)
            {
                countText.SetActive(false);
                //gun.SetActive(false);
                head?.SetActive(false);
            }
            //Sprite muerto melee
            //anim.Play("enemyDeadMelee");
            musicManager.Instance.StopHeavyWalking();

            finishDeathAnim();
        }
        else
        {
            if (GetComponent<GunEnemyBehaviour>() != null)
            {
                countText.SetActive(false);
                //gun.SetActive(false);
                head?.SetActive(false);
            }
            if (GetComponent<HeavyEnemyBehaviour>() != null)
            {
                head?.SetActive(false);
            }
            anim.Play("enemyDie");
            //hitParticles.Play();
            //Animacion morir
        }
    }
    public override void finishDeathAnim()
    {
        base.finishDeathAnim();
        print("enemyfinishdeathanim");
        if (melee)
        {
            PlayerMove player = ServiceLocator.Instance.Get<ILevelController>().getPlayer().GetComponent<PlayerMove>();
            transform.position = player.transform.position + new Vector3(bodyMovePos.x * -player.transform.localScale.x, bodyMovePos.y, bodyMovePos.z);
            int scalex = player.transform.position.x > transform.position.x ? -1 : 1;
            transform.localScale = new Vector3(scalex, 1, 1);
            GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
        }
        if (GetComponent<AEnemyBehaviour>().area != null)
        {
            GetComponent<AEnemyBehaviour>().area.enemyDie(GetComponent<AEnemyBehaviour>());
        }
        GetComponent<AEnemyBehaviour>().setColor(false);
        GetComponent<AEnemyBehaviour>().enabled = false;
        GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;

        // gameObject.SetActive(false);
    }
    public override void restart()
    {
        base.restart();

        if (GetComponent<GunEnemyBehaviour>() != null)
        {
            countText.SetActive(true);
            gun.SetActive(true);
            head?.SetActive(true);
        }
        if (GetComponent<HeavyEnemyBehaviour>() != null)
        {
            head?.SetActive(true);
        }
        GetComponent<AEnemyBehaviour>().enabled = true;
        GetComponent<AEnemyBehaviour>().setColor(false);
        GetComponent<AEnemyBehaviour>().stunedCollider.enabled = true;
        GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;



    }
    //int checkPlayerDir()
    //{
    //    if(FindObjectOfType<PlayerMove>().transform.position.x > gameObject.transform.position.x)
    //    {
    //        return 1;
    //    }
    //    return -1;
    //}
    public override void Execute(GameObject executioner)
    {
        base.Execute(executioner);
        GetComponent<AEnemyBehaviour>().setColor(false);
        behaviour.stateMachine.ForceSetState(new EnemyDeadState(behaviour),false);
        dead = true;
        transform.localScale = new Vector3(getDirectionForMelee(transform.position,executioner.transform.position,transform.localScale.z),1,1);
        anim.Play("melee");
    }
    private float getDirectionForMelee(Vector3 enemy, Vector3 player,float defaultScale) {
        print(enemy.x + " " + player.x);
        if(enemy.x > player.x)
            return 1;
        if (enemy.x < player.x)
            return -1;
        return defaultScale;
    }
    public override void getStuned()
    {
        behaviour.startStunState();
    }
    public override void endStun()
    {
        behaviour.endStunState();

    }
    protected override void Start()
    {
        base.Start();
        behaviour = GetComponent<AEnemyBehaviour>();
    }
}
