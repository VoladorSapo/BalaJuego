using System;

public interface ITimeManager : IService
{
    public void changeTimeMagnitude(float newMagnitude,bool inf = false);

    public void subscribeToTimeChange(EventHandler<timeData> response);

    public void unSubscribeToTimeChange(EventHandler<timeData> response);

    public void subscribeToTimeLeftEvent(Action<float> response);

    public void unSubscribeToTimeLeftEvent(Action<float> response);
    public void AddExtraTimeStop(float add);
    public void RemoveExtraTimeStop(float remove);

    public float getMagnitude();
    public float getMaxTimeStopDuration();
    public void endSlow();


}
