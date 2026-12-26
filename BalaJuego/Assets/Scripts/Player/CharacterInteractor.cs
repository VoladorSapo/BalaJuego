using System;
using UnityEngine;
using UnityEngine.Events;

public class CharacterInteractor:MonoBehaviour, IDetectable
{
    public IGun shoot { get; protected set; }

    [field:SerializeField] public Transform backequipmentParent { get; private set; }
    [field: SerializeField] public Transform frontequipmentParent { get; private set; }


    protected UnityEvent<characterGunChangeData> playerGunChangeEvent;
    [SerializeField] protected GameObject currentEquipment;

    [SerializeField] protected gunRotate gunRotate;
    AnimatorLayerManager animatorLayerManager;
    public void changePlayerGun(bool _hasAnything, IEquipable _equipment = null)
    {
        var anim = GetComponentsInChildren<Animator>(true)[1];
        if (anim != null)
        {
            if (_equipment == null)
            {
                if (shoot.getBullets() == 0)
                {
                    anim.GetComponent<AnimatorLayerManager>().ResetPickfromLayers();
                }
                else
                {
                    anim.GetComponent<AnimatorLayerManager>().PickLayer("Base_gun");
                }
            }
        }

        playerGunChangeEvent.Invoke(new characterGunChangeData(_hasAnything, _equipment));
    }
    public void subscribeToPlayerGunChange(UnityAction<characterGunChangeData> response)
    {
        playerGunChangeEvent?.AddListener(response);

    }
    public void unSubscribeToPlayerGunChange(UnityAction<characterGunChangeData> response)
    {
        playerGunChangeEvent?.RemoveListener(response);

    }
    protected virtual void Start()
    {
        shoot = GetComponentInChildren<IGun>();

    }

    public virtual void setEquipment(GameObject interactableObj)
    {
        print(interactableObj);
        IEquipable equipable = interactableObj.GetComponent<IEquipable>();
        changePlayerGun(true, equipable);
        currentEquipment = interactableObj;
        gunRotate.frontArmOn = equipable.isFrontArmed();
        animatorLayerManager.SwapAnim(equipable.GetAnimator());
        animatorLayerManager.PickLayer(equipable.getAnimatorLayerName());
    }

    internal void loseEquipment()
    {
        IEquipable equipable = currentEquipment.GetComponent<IEquipable>();
        equipable.resetLayers();
        currentEquipment.transform.parent = null;
        currentEquipment = null;
        animatorLayerManager.ResetPickfromLayers();
        gunRotate.frontArmOn = false;   
        changePlayerGun(shoot.getBullets()>0);
    }

    public GameObject getObj() => gameObject;

    protected virtual void Awake()
    {
        animatorLayerManager = GetComponentInChildren<AnimatorLayerManager>();
        gunRotate = GetComponentInChildren<gunRotate>();
    }

    public virtual IGun getGun() => shoot;
    public virtual IEquipable getEquipment() {
        if (currentEquipment == null)
            return null;
        return currentEquipment.GetComponent<IEquipable>();
    }
}