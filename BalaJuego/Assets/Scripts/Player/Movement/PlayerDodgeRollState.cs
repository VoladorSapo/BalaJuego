using Unity.VisualScripting;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;

public class PlayerDodgeRollState : PlayerBaseState
{
    int dodgeRollDirection;
    float useAcell;
    float objspeed;

    //1 acel, 2 maxspeed, 3 decel
    int rollPhase;
    float timePassed;
    Vector3 phasesTimes;
    Vector2 dodgeRollIFramesTimes;
    public PlayerDodgeRollState(PlayerMove player) : base(player)
    {
    }
    public override void OnEnter()
    {
        base.OnEnter();
        Debug.Log("START ROLL");
        player.anim.Play("roll");
        player.playerInteractor.setCanShoot(false);

        dodgeRollDirection = player.MoveX == 0 ? -(int)player.transform.localScale.x : player.MoveX;
        objspeed = player.maxRollSpeed * dodgeRollDirection;
        rollPhase = 1;
        Debug.Log($"RollPhaseChange: {rollPhase}");
        rb2d.gravityScale = player.fallGravity * player.timeMagnitude;
        timePassed = 0;
        Vector3 proportions = new Vector3(player.rollAccelerationTimeProportion, player.rollMaxSpeedTimeProportion, player.rollDeccelerationTimeProportion);
        float sum = proportions.x + proportions.y + proportions.z;
        proportions = proportions / sum;
        for (int i = 1; i < 3; i++)
        {
            proportions[i] = proportions[i] + proportions[i - 1];
        }
        phasesTimes = proportions * player.rollTime;

        dodgeRollIFramesTimes = new Vector2(player.rollIFramesStartTimeProportion, player.rollIFramesDurationProportion);
        dodgeRollIFramesTimes *= player.rollTime;
        useAcell = player.maxRollSpeed / phasesTimes[0];

    }
    public override void FixedUpdate()
    {
        base.FixedUpdate();

        Vector2 tangent = new Vector2(player.hitGround.normal.y, -player.hitGround.normal.x);
        if (tangent.x == 0)
        {
            tangent.x = 1;
        }
        Debug.Log("tangent" + tangent);
        float realobjspeed = objspeed * player.timeMagnitude;
        float currentvelocity;
        if (tangent.x > 0.01f)
        {
            currentvelocity = player.calcVelocity.x / tangent.x;
        }
        else
        {
            currentvelocity = player.calcVelocity.x;
        }
        currentvelocity = Mathf.MoveTowards(currentvelocity, realobjspeed, useAcell * Time.fixedDeltaTime * player.timeMagnitude);

        player.calcVelocity.x = currentvelocity * tangent.x;
        player.calcVelocity.y = currentvelocity * tangent.y;
        rb2d.linearVelocity = player.calcVelocity;
        timePassed += Time.fixedDeltaTime * player.timeMagnitude;
        switch (rollPhase)
        {
            case 1:
                //Debug.Log($"RollPhase {rollPhase} {timeInCurrentPhase} {phasesTimes[rollPhase - 1]}");
                if (timePassed >= phasesTimes[rollPhase - 1])
                {

                    rollPhase = 2;
                    //Debug.Log($"RollPhaseChange: {rollPhase}");

                }
                break;
            case 2:
                //Debug.Log($"RollPhase {rollPhase} {timeInCurrentPhase} {phasesTimes[rollPhase - 1]}");

                if (timePassed >= phasesTimes[rollPhase - 1])
                {
                    rollPhase = 3;
                    //useAcell = dodgeRollDirection * player.rollAcceleration;
                    if (player.DEBUG_endOnWalkSpeed)
                    {
                        objspeed = player.maxSpeed * dodgeRollDirection;
                    }
                    else
                    {
                        objspeed = 0;
                    }
                    useAcell = player.maxRollSpeed /(phasesTimes[2] - phasesTimes[1]);

                    //Debug.Log($"RollPhaseChange: {rollPhase}");

                }
                break;
            case 3:
                //Debug.Log($"RollPhase {rollPhase} {timeInCurrentPhase} {phasesTimes[rollPhase - 1]}");

                if ((timePassed >= phasesTimes[rollPhase - 1]))
                {
                    rollPhase = 4;
                }
                break;
            default: break;
        }
        if (!player.playerLife.isInvincible())
        {
            if (timePassed >= dodgeRollIFramesTimes.x)
            {
                player.playerLife.setInvincibility(true);
                if (player.DEBUG_canDodgeHeavy)
                    player.setGoThroughEnemies(true);
            }
        }
        else
        {
            if (timePassed >= dodgeRollIFramesTimes.y)
            {
                player.playerLife.setInvincibility(false);
                if (player.DEBUG_canDodgeHeavy)
                    player.setGoThroughEnemies(false);
            }
        }

    }
    public override bool ShouldEnd()
    {
        return rollPhase == 4;
    }
    public override void OnExit()
    {
        base.OnExit();
        player.playerLife.setInvincibility(false);
        if (player.DEBUG_canDodgeHeavy)
            player.setGoThroughEnemies(false);
        player.playerInteractor.setCanShoot(true);

    }
}
