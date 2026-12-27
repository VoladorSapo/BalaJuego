using UnityEngine;
using UnityEngine.UI;

public class TimeStopBar : MonoBehaviour {
    [SerializeField] Image Bar;
    ITimeManager timemanager;
    private void Start() {
        timemanager = ServiceLocator.Instance.Get<ITimeManager>();
     timemanager.subscribeToTimeLeftEvent(setBar);

    }

    private void setBar(float obj) {
        Bar.fillAmount = obj / timemanager.getMaxTimeStopDuration();
    }
}