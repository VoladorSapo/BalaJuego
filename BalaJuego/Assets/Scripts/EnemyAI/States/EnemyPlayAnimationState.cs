using System;
using UnityEngine;

/// <summary>
/// States that consists of an animation and optional endAnimation. The logic for ending the animation can 
/// </summary>
public class EnemyPlayAnimationState: BaseEnemyState
{
    protected string animName { get; set; }
    bool animationEnded;

    public EnemyPlayAnimationState(AEnemyBehaviour _enemy, string AnimName)
    {
        enemy = _enemy;
        this.animName = AnimName;
    }
    public override void OnEnter()
    {
        animationEnded = false;
        Debug.Log(animName);
        enemy.playAnimation(animName, () => animationEnded = true);
    }


    public override bool hasPreExitAction()
    {
        return enemy.checkHasAnimation(animName + "End");
    }
    public override void preExit(Action action)
    {
        enemy.playAnimation(animName + "End", action);
    }
    protected override string generateIdCode()
    {
        return this.GetType().ToString()+animName + StateName;
    }
    public override bool ShouldEnd()
    {
        return animationEnded;
    }
}
public class EnemyWaitTimeState: BaseEnemyState
{
    float _timeLeft;
    float _totalTime;
    public override void OnEnter() {
        _timeLeft = _totalTime;
    }
    public override void Update()
    {
        base.Update();
        _timeLeft -= Time.deltaTime;
    }
    public override bool ShouldEnd()=>  _timeLeft <= 0;

    public EnemyWaitTimeState(AEnemyBehaviour _enemy, float waitTime)
    {
        enemy = _enemy;
        _totalTime = waitTime;
    }
}