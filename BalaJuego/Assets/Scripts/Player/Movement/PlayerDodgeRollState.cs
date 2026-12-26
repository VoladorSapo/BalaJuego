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
    public override void OnEnter() {
        base.OnEnter();
        Debug.Log($"START ROLL {rb2d.linearVelocity}" );
        player.anim.Play("roll");

        player.playerInteractor.setCanShoot(false);
        player.CurrentRollRechargeTime = player._rollRechargeTime;
        dodgeRollDirection = player.MoveX == 0 ? -(int)player.transform.localScale.x : player.MoveX;
        objspeed = player.maxRollSpeed * dodgeRollDirection;
        rollPhase = 1;
        player.rollBufferTimeCurrent = 0;
        player.dodgeRollOnAirAvailable = false;
        rb2d.gravityScale = player.fallGravity * player.timeMagnitude;
        timePassed = 0;
        Vector2 proportions = new Vector2(player.rollAccelerationEndTimeProportion, player.rollMaxSpeedEndTimeProportion);
        phasesTimes = proportions * player.rollTime;

        dodgeRollIFramesTimes = new Vector2(player.rollIFramesStartTimeProportion, player.rollIFramesDurationProportion);
        dodgeRollIFramesTimes *= player.rollTime;
        useAcell = player.maxRollSpeed / phasesTimes[0];
        Debug.Log($"RollPhase {rollPhase} {timePassed} {phasesTimes[0]}");
    }
    public override void FixedUpdate()
    {
        base.FixedUpdate();

        Vector2 tangent = new Vector2(player.hitGround.normal.y, -player.hitGround.normal.x);
        if (tangent.x == 0)
        {
            tangent.x = 1;
        }
        float realobjspeed = objspeed * player.timeMagnitude;
        Debug.Log("realobjspeed" + realobjspeed);

        float currentvelocity;
        if (tangent.x > 0.01f)
        {
            currentvelocity = player.calcVelocity.x / tangent.x;
        }
        else
        {
            currentvelocity = player.calcVelocity.x;
        }
        Debug.Log("oldcurrentvelocity" + currentvelocity);
        Debug.Log("acceleration" + (useAcell * Time.fixedDeltaTime * player.timeMagnitude));
        currentvelocity = Mathf.MoveTowards(currentvelocity, realobjspeed, useAcell * Time.fixedDeltaTime * player.timeMagnitude);
        Debug.Log("currentvelocity" + currentvelocity);

        player.calcVelocity.x = currentvelocity * tangent.x;
        player.calcVelocity.y = currentvelocity * tangent.y;
        rb2d.linearVelocity = player.calcVelocity;
        timePassed += Time.fixedDeltaTime * player.timeMagnitude;
        switch (rollPhase)
        {
            case 1:
                if (timePassed >= phasesTimes[0])
                {
                   Debug.Log($"RollPhase {rollPhase} {timePassed} {phasesTimes[1]}");

                    rollPhase = 2;
                    //Debug.Log($"RollPhaseChange: {rollPhase}");

                }
                break;
            case 2:
                //Debug.Log($"RollPhase {rollPhase} {timeInCurrentPhase} {phasesTimes[rollPhase - 1]}");

                if (timePassed >= phasesTimes[1])
                {
                    Debug.Log($"RollPhase {rollPhase} {timePassed} {player.rollTime}");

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
                    useAcell = (player.maxRollSpeed - player.maxSpeed) / (player.rollTime * (1- player.rollMaxSpeedEndTimeProportion));

                    Debug.Log($"RollPhaseChange ACELERATION: {useAcell}");

                }
                break;
            case 3:
                //Debug.Log($"RollPhase {rollPhase} {timeInCurrentPhase} {phasesTimes[rollPhase - 1]}");

                if ((timePassed >= player.rollTime))
                {
                    Debug.Log($"RollPhase {rollPhase} {timePassed} {player.rollTime}");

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
