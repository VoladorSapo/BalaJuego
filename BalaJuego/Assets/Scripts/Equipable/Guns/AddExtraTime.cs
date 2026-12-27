using UnityEngine;

public class AddExtraTime : MonoBehaviour {
    ITimeManager timaManager;
   [SerializeField] private float _extraTimeToAdd;
    private void Start() {
        timaManager = ServiceLocator.Instance.Get<ITimeManager>();
    }
    public void addExtraTime() {
        timaManager.AddExtraTimeStop(_extraTimeToAdd);
    }
}