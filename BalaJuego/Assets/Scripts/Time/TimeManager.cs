using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.PlayerLoop;

public class TimeManager : MonoBehaviour,ITimeManager
{
 [SerializeField]   private float timeMagnitude;
    [SerializeField] float timeStopLimit;
    float _currentTimeStopLeft;

    public event EventHandler<timeData> onTimeChange;
    public event Action<float> timeLeftEvent;

    Coroutine waiting;

    bool hasChanged;

    timeData currentTimeData;

    IGameState.gameState gameState;
    void Start()
    {
        ServiceLocator.Instance.Get<IGameState>().subscribeToStateChange(changeState);
        ServiceLocator.Instance.Get<ILevelController>().subscribeToRestart(restart);

    }
    public void Instantiate()
    {
        timeMagnitude = 1;

    }

    public void changeTimeMagnitude(float newMagnitude, bool inf = false)
    {

       // Debug.Log("Change Time " + newMagnitude);
        float cacheMagnitude = timeMagnitude;
        timeMagnitude = newMagnitude;
        currentTimeData = new timeData(cacheMagnitude, newMagnitude);
        onTimeChange?.Invoke(this,currentTimeData);
        musicManager.Instance.changeTimeMagnitude(newMagnitude);

        if (newMagnitude < 1 && !inf)
        {
           // waiting = StartCoroutine(timeLimitReset());
        }
    }

    public void subscribeToTimeChange(EventHandler<timeData> response)
    {
        onTimeChange += response;
        if (currentTimeData != null)
        {
            response(this, currentTimeData);
        }
    }

    public void unSubscribeToTimeChange(EventHandler<timeData> response)
    {
        onTimeChange -= response;

    }
    public void subscribeToTimeLeftEvent(Action<float> response) {
        timeLeftEvent += response;
        //if (currentTimeData != null) {
            response(_currentTimeStopLeft);
       // }
    }

    public void unSubscribeToTimeLeftEvent(Action<float> response) {
        timeLeftEvent -= response;

    }
    public float getMagnitude() => timeMagnitude;

    public void restart()
    {
        changeTimeMagnitude(1);
        _currentTimeStopLeft = timeStopLimit;

    }
    public void changeState(object sender, stateData data)
    {
        gameState = data.currentState;
        switch (data.currentState)
        {
            case IGameState.gameState.Paused:
                
                break;
            case IGameState.gameState.NormalTime:
                if (waiting != null)
                {
                    StopCoroutine(waiting);
                }
                hasChanged = true;
                break;
            case IGameState.gameState.Cinematic:
                if (waiting != null)
                {
                    StopCoroutine(waiting);
                }
                hasChanged = true;
                break;
            case IGameState.gameState.SlowDown:
                if (waiting != null)
                {
                    StopCoroutine(waiting);
                }

                break;
            case IGameState.gameState.Death:
                if (waiting != null)
                {
                    StopCoroutine(waiting);
                }
                hasChanged = true;

                break;
            case IGameState.gameState.Win:
                if (waiting != null)
                {
                    StopCoroutine(waiting);
                }
                hasChanged = true;

                break;
            default:
                if (waiting != null)
                {
                    StopCoroutine(waiting);
                }
                hasChanged = true;

                break;
        }
    }
    void Update() {
        switch (gameState) {
            case IGameState.gameState.NormalTime:
                AddExtraTimeStop(Time.deltaTime);
                break;
         
            case IGameState.gameState.SlowDown:
                RemoveExtraTimeStop(Time.deltaTime);
                break;
            default:
                break;
        }
        timeLeftEvent?.Invoke(_currentTimeStopLeft);
    }

    public void AddExtraTimeStop(float add) {
        _currentTimeStopLeft = MathF.Min(_currentTimeStopLeft + (add), timeStopLimit);
    }
    public void RemoveExtraTimeStop(float remove) {
        _currentTimeStopLeft = MathF.Max(_currentTimeStopLeft - (remove), 0);
        if (_currentTimeStopLeft <= 0) {
            changeTimeMagnitude(1);
        }
    }
    //IEnumerator timeLimitReset() 
    //{
    //    //hasChanged = false;
    //    //int rounds = 10;
    //    //for (int i = 0; i < rounds; i++)
    //    //{
    //    //    yield return new WaitForSeconds(timeStopLimit / rounds);
    //    //    if(hasChanged)
    //    //    {
    //    //        yield break;
    //    //    }
    //    //}
    //    //if (!hasChanged)
    //    //{
    //    //   changeTimeMagnitude(1);
    //    //}
    //}

    public void endSlow()
    {
        if (!hasChanged)
        {
           changeTimeMagnitude(1);
        }
    }

    public float getMaxTimeStopDuration() => timeStopLimit;
}
