using System.Collections;
using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public int MoveX;


    [field: SerializeField] public Vector2 calcVelocity;

    [SerializeField] BoxCollider2D groundCast;
    [SerializeField] private Rigidbody2D rb2d;
    [field: SerializeField] public PlayerInput playerInput { get; private set; }
    [field: SerializeField] public PlayerLife playerLife {  get; private set; }
    [field: SerializeField] public PlayerInteractor playerInteractor { get; private set; }
        
    [field: SerializeField] public float maxSpeed { get; private set; }
    [field: SerializeField] public float acceleration { get; private set; }
    [field: SerializeField] public float groundDecceleration {  get; private set; }
    [field: SerializeField] public float turnDecceleration { get; private set; }
    [field: SerializeField] public float airDecceleration { get; private set; }
    [SerializeField] float jumpForce;
    [SerializeField] float jumpForceSlowDownMagnitude;
    public float JumpForce => timeMagnitude == 1 ? jumpForce : jumpForce * jumpForceSlowDownMagnitude;

    [field: SerializeField] public float normalGravity { get; private set; }
    [field: SerializeField] public float fallGravity { get; private set; }
    [field: SerializeField] public float jumpCutProportion { get; private set; }
    [field: SerializeField] public float afterFallVelocityCutProportion { get; private set; } = 0.9f;



    [Header("Roll")]
   // [field: SerializeField] public float rollAcceleration { get; private set; }
    [field: SerializeField] public float maxRollSpeed { get; private set; }

    [field: SerializeField] public float rollTime { get; private set; }
    [field:SerializeField] public float _rollRechargeTime { get; private set; }
    public float CurrentRollRechargeTime { get; set; }

    [field: SerializeField, Range(0.00f, 1.00f)] public float rollAccelerationEndTimeProportion { get; private set; }
    [field: SerializeField, Range(0.00f, 1.00f)] public float rollMaxSpeedEndTimeProportion { get; private set; }
    [field: SerializeField, Range(0.00f, 1.00f)] public float rollIFramesStartTimeProportion { get; private set; }
    [field: SerializeField, Range(0.00f, 1.00f)] public float rollIFramesDurationProportion { get; private set; }

    public bool DEBUG_endOnWalkSpeed;
    public bool DEBUG_dodgewhenwalkspeedismax;
    public bool DEBUG_canDodgeHeavy;

    [Header("")]

    


    [SerializeField] LayerMask groudLayers;

    public bool onGround;
    [SerializeField] bool jumpPressed;


    [field: SerializeField] public float coyoteTime { get; private set; }

    [field: SerializeField] public float jumpBufferTime { get; private set; }
    [field: SerializeField] public float rollBufferTime { get; private set; }


    [SerializeField] bool jumping, falling;


  public  float coyoteTimeCurrent { get; set; }
  public  float jumpBufferTimeCurrent { get; set; }
    public float rollBufferTimeCurrent { get; set; }
    public bool dodgeRollOnAirAvailable { get; set; }

    [field:SerializeField] public float maxFallVelocity { get;private set; }
    [SerializeField] GameObject Head;
    [SerializeField] GameObject gunOBJ;
    PlayerInteractor shoot;

    [Header("Animator")]
    public Animator anim;
    //public Animator headAnim;
    //public Animator armAnim;
    //public Animator parentAnim;
    //[SerializeField] public Dictionary<string, Animator> Animators;

   public float timeMagnitude { get; private set; }

    IGun gun;
    public int runningDirection { get; private set; }

    Vector3 initialPos;

    [SerializeField] GameObject particles;

  public  StateMachine playerMoveStateMachine { get; private set; }
    //ParticleSystem dustWalk, dustJump,
    //    dustFall;
    bool isRotating;

    bool canMove;

   public RaycastHit2D hitGround { get; private set; }

   public LayerMask layerGoThroughOnDodge;

    private void Awake()
    {
        initialPos = transform.position;
    }
    void setUpMoveStateMachine()
    {
        playerMoveStateMachine = new StateMachine();
        PlayerIdleState idle = new PlayerIdleState(this);
        PlayerWalkState walk = new PlayerWalkState(this);
        PlayerJumpState jump = new PlayerJumpState(this);
        PlayerFallState fall = new PlayerFallState(this);
        PlayerDodgeRollState roll = new PlayerDodgeRollState(this);
        PlayerExecuteState execute = new PlayerExecuteState(this);


        FuncPredicate canJump = new FuncPredicate(() => coyoteTimeCurrent > 0 && jumpBufferTimeCurrent > 0);
        FuncPredicate canRoll = new FuncPredicate(() => CurrentRollRechargeTime <= 0 && rollBufferTimeCurrent > 0 && dodgeRollOnAirAvailable);


        FuncPredicate anyMove = new FuncPredicate(() => MoveX != 0);
        FuncPredicate noMove = new FuncPredicate(() => MoveX == 0);

        FuncPredicate onGround = new FuncPredicate(() => {  return hitGround; });
        FuncPredicate notOnGround = new FuncPredicate(() => {  return !hitGround; });


        playerMoveStateMachine.AddTransition(idle, walk, anyMove);
        playerMoveStateMachine.AddTransition(walk, idle, noMove);
        
        playerMoveStateMachine.AddTransition(idle, jump, canJump); 
        playerMoveStateMachine.AddTransition(walk, jump, canJump);
        playerMoveStateMachine.AddTransition(walk, roll, canRoll);
        playerMoveStateMachine.AddTransition(idle, roll, canRoll);
        playerMoveStateMachine.AddTransition(jump, roll, canRoll);
        playerMoveStateMachine.AddTransition(fall, roll, canRoll);

        playerMoveStateMachine.AddEndTransition(roll, fall, notOnGround);
        playerMoveStateMachine.AddEndTransition(roll, walk, anyMove);
        playerMoveStateMachine.AddEndTransition(roll, idle, noMove);
        playerMoveStateMachine.AddEndTransition(execute, fall, notOnGround);
        playerMoveStateMachine.AddEndTransition(execute, walk, anyMove);
        playerMoveStateMachine.AddEndTransition(execute, idle, noMove);


        playerMoveStateMachine.AddTransition(jump, fall, new FuncPredicate(() =>rb2d.linearVelocity.y<0 ));
        playerMoveStateMachine.AddTransition(jump, fall, new FuncPredicate(() => playerInput.JumpUp),true, "JumpUp");


        playerMoveStateMachine.AddTransition(idle, fall, notOnGround);
        playerMoveStateMachine.AddTransition(walk, fall, notOnGround);
        playerMoveStateMachine.AddTransition(fall, idle, onGround,true,"FromFall");


        playerMoveStateMachine.setDefaultState(idle);
        playerMoveStateMachine.restart();

    }
    // Start is called before the first frame update
    void Start()
    {
        setUpMoveStateMachine();
        timeMagnitude = 1;
        rb2d = GetComponent<Rigidbody2D>();
        playerInput=GetComponent<PlayerInput>();
        playerLife = GetComponent<PlayerLife>();
        playerInteractor = GetComponent<PlayerInteractor>();

        //dustWalk = GetComponentsInChildren<ParticleSystem>()[0];
        //dustJump = GetComponentsInChildren<ParticleSystem>()[1];
        //dustFall = GetComponentsInChildren<ParticleSystem>()[2];
        shoot = GetComponent<PlayerInteractor>();
        //dustWalk.gameObject.SetActive(false);
        //dustJump.gameObject.SetActive(false);
        //dustFall.gameObject.SetActive(false);
        ServiceLocator.Instance.Get<ILevelController>().subscribeToRestart(restart);
        ServiceLocator.Instance.Get<IGameState>().subscribeToStateChange(changeState);
        ServiceLocator.Instance.Get<ITimeManager>().subscribeToTimeChange(changeTimeMagnitude);

    }
    public void changeSpawnPoint(Vector3 pos)
    {
        initialPos = pos;
    }
    public void beOnGround()
    {
        rb2d.linearVelocity = new Vector2(rb2d.linearVelocity.x, 0);
        rb2d.gravityScale = 0;
        coyoteTimeCurrent = coyoteTime;
        dodgeRollOnAirAvailable = true;
        //AnimatorExtensions.UpdateAnimatorBool(Animators, "isGround", true);
        anim.SetBool("isGround", true);
    }
    // Update is called once per frame
    void Update()
    {
        if (canMove)
        {
            if (playerInput.JumpDown)
            {
                jumpBufferTimeCurrent = jumpBufferTime;
            }
            if (playerInput.RollDown) {
                rollBufferTimeCurrent = rollBufferTime; 
            }
            hitGround = Physics2D.BoxCast(groundCast.transform.position, groundCast.size, 0, Vector2.down, groundCast.size.y / 4, groudLayers);
            playerMoveStateMachine.Update();
            coyoteTimeCurrent -= Time.deltaTime * timeMagnitude;
            jumpBufferTimeCurrent -= Time.deltaTime * timeMagnitude;
            rollBufferTimeCurrent -= Time.deltaTime * timeMagnitude;
            CurrentRollRechargeTime -= Time.deltaTime * timeMagnitude;
        }
      


    }
    private void FixedUpdate()
    {
        if (canMove)
        {
            playerMoveStateMachine.FixedUpdate();
            //AnimatorExtensions.UpdateAnimatorFloat(Animators, "velocity", calcVelocity.x);
            anim.SetFloat("velocity", calcVelocity.x);
            //AnimatorExtensions.UpdateAnimatorFloat(Animators, "verticalVelocity", calcVelocity.y);
            anim.SetFloat("verticalVelocity", calcVelocity.y);
        }
    }


    public IEnumerator rotateParticle(bool direction)
    {
        isRotating = true;
        if (direction)
        {
            for (int i = 0; i < 10; i++)
            {
                yield return (new WaitForSeconds(.5f / 10));
                //dustWalk.transform.eulerAngles += new Vector3(0, 18, 0);
            }
            //dustWalk.transform.eulerAngles = new Vector3(0, 180, 0);
            isRotating = false;
        }
        else
        {
            for (int i = 0; i < 10; i++)
            {
                yield return (new WaitForSeconds(.5f / 10));
                //dustWalk.transform.eulerAngles -= new Vector3(0, 18, 0);
            }
            //dustWalk.transform.eulerAngles = new Vector3(0, 0, 0);
            isRotating = false;
        }


    }
    public void restart()
    {
     //   print("plyerRestart");
        transform.position = initialPos;
        gameObject.SetActive(true);
        anim.gameObject.SetActive(true);
        Head.SetActive(true);
        gunOBJ.SetActive(true);
        GetComponentInChildren<IGun>().restart();
        playerInteractor.restart();
        playerLife.restart();
        playerMoveStateMachine.restart();

        canMove = true;
        rb2d.linearVelocity = Vector2.zero;
    }
    void changeState(object sender, stateData data)
    {
        switch (data.currentState)
        {
            case IGameState.gameState.NormalTime:
                canMove = true;


                break;
            case IGameState.gameState.SlowDown:
                canMove = true;

                break;
            default:
                canMove = false;
                rb2d.linearVelocity = new Vector2(0, rb2d.linearVelocity.y);
                //AnimatorExtensions.UpdateAnimatorBool(Animators, "isRunning", false);
                anim.SetBool("isRunning", false);
                break;


        }
    }
    void changeTimeMagnitude(object sender, timeData data)
    {
        float trueMagnitude = settingManager.Instance.gameConfiguration.slowDownTimeMagnitudeAgatha;
        float use = data.currentMagnitude == 1 ? 1 : trueMagnitude;
        timeMagnitude = use;

        //if (use == 1) {
        //    Vector2 vel = rb2d.linearVelocity / new Vector2(trueMagnitude, 1);
        //    vel = new Vector2(Mathf.Clamp(vel.x, 0, 999), Mathf.Clamp(vel.y, 0, 999));
        //    if (float.IsNaN(vel.x)) {
        //        print("hola");
        //        vel.x = 0;
        //    }
        //    rb2d.linearVelocity = vel;
        //} else {
        //    rb2d.linearVelocity *= new Vector2(trueMagnitude, 1);

        //}
        anim.speed =  use;
       
    }

    public void setGoThroughEnemies(bool goThroughEnemies)
    {
        if (goThroughEnemies)
        {
            GetComponent<Collider2D>().excludeLayers = rb2d.excludeLayers | layerGoThroughOnDodge;
        }
        else
        {
            GetComponent<Collider2D>().excludeLayers = rb2d.excludeLayers & ~layerGoThroughOnDodge;

        }
    }

}

