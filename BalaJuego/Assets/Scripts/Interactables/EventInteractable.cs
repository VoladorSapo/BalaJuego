using System;
using System.Drawing;
using System.Reflection;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// La gran mayoría de elementos interactuables utilizan esta clase
/// Permite usar eventos de Unity para que las acciones de interactuar, hover y demás se establezcan en el editor.
/// Evitando tener que crear una clase específica por objeto
/// </summary>
public class EventInteractable : MonoBehaviour, IInteractable {
    public UnityEvent<PlayerInteractor> interactEvent;
    public UnityEvent interactableEvent;
    public UnityEvent notInteractableEvent;
    public UnityEvent mouseEnterEvent;
    public UnityEvent mouseLeaveEvent;
    public UnityEvent<bool> onTimeStopEvent;
    bool isSelect;
    [SerializeField] CustomConditionWrapper customCondition;
    [SerializeField] private bool interactableActive;

    [SerializeField] private bool onlyInteractableOnce = true;

    private bool canInteractDefault;

    public GameObject getObj() => gameObject;

    public bool inSelect() => isSelect;

    public void interact(PlayerInteractor player) {
        if (onlyInteractableOnce) {
            interactableActive = false;
            mouseLeaveEvent?.Invoke();
        }
        interactEvent.Invoke(player);
    }
    public void setOnRadius(bool set) {
        isSelect = set;
        _checkInteractable();
    }

    private void Start() {
        canInteractDefault = interactableActive;
        restart();
        if (customCondition != null && customCondition.condition != null) {
            customCondition.condition.subscribeConditionChange((bool valid) => { _checkInteractable(); });
        }
        DestroyRespawnController respawnController = GetComponentInParent<DestroyRespawnController>();
        if (respawnController != null) {
            respawnController.subscribeToRespawnAction(()=> { restart(); isSelect = false; });
        }
        ServiceLocator.Instance.Get<IGameState>().subscribeToStateChange(onStateChange);
    }
    //Fully restart, automatically unselected
    public void restart() {
        interactableActive = canInteractDefault;
        _checkInteractable();
    }


    private void onStateChange(object sender, stateData e) {
        switch (e.currentState) {
            case IGameState.gameState.SlowDown:
                if (CanInteract())
                    onTimeStopEvent?.Invoke(true);
                break;
            case IGameState.gameState.NormalTime:
            case IGameState.gameState.Tutorial:
                onTimeStopEvent?.Invoke(false);
                break;
        }
    }

    //private void OnMouseOver()
    //{
    //    if (inSelect() && CanInteract())
    //    {
    //        print("mouseEnter");
    //        mouseEnter?.Invoke();
    //    }
    //}
    //private void OnMouseExit()
    //{
    //    print("mouseExit");
    //    mouseLeave?.Invoke();
    //}
    void _checkInteractable() {
        if (CanInteract() && isSelect) {
            interactableEvent.Invoke();
        } else {
            notInteractableEvent.Invoke();
            mouseLeaveEvent?.Invoke();
        }
    }
    public bool CanInteract() {
        if (customCondition != null && customCondition.hasCustomCondition && customCondition.condition != null) {
            return interactableActive && customCondition.condition.Check();
        }
        return interactableActive;
    }

    public void setInteractable(bool set) {
        interactableActive = set;
        _checkInteractable();
    }

    public void mouseOver(bool isOver) {
        if (isOver) {
            if (inSelect() && CanInteract()) {
                mouseEnterEvent?.Invoke();
            }
        } else {
            mouseLeaveEvent?.Invoke();
        }
    }
}

