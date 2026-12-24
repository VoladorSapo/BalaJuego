using System;
using UnityEngine;

public abstract class ABaseEquipable : MonoBehaviour, IEquipable
{
    [SerializeField] LevelAreaController area;

    [SerializeField] Vector3 initialPos;

    [SerializeField] Vector3 positionWhenEquipped;
    [SerializeField] Vector3 rotationWhenEquipped;
    Vector3 regularScale;

    [SerializeField] RuntimeAnimatorController animatorForAgatha;
    [SerializeField] bool frontArmed;
    [SerializeField] string animatorLayerName;

    SpriteRenderer spriteRenderer;
    string defaultsortinglayer;
    int defaultsortingorder;
    DestroyRespawnController respawnController;

    protected Animator anim;

    Action onGrab;

    public CharacterInteractor owner { get;private set; }
  
    protected virtual void Start()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>(true);
        regularScale = Vector3.one;
        anim = GetComponentInChildren<Animator>();
        if(anim == null) {
            anim = GetComponentInParent<Animator>();
        }
        if (spriteRenderer != null)
        {
            defaultsortinglayer = spriteRenderer.sortingLayerName;
            defaultsortingorder = spriteRenderer.sortingOrder;
        }
        respawnController = GetComponent<DestroyRespawnController>();
        if (respawnController != null)
        {
            respawnController.subscribeToRespawnAction(restart);
            Rigidbody2D rigidbody = GetComponent<Rigidbody2D>();
            if (rigidbody != null)
            {
                respawnController.subscribeToRespawnAction(() => rigidbody.bodyType = RigidbodyType2D.Kinematic);
            }
        }
    }
    public virtual void Grab(CharacterInteractor character)
    {
        anim.Play("onGrab");
        musicManager.Instance.PlaySoundPitch("snd_pick", 0.2f);
        setAsEquipment(frontArmed ? character.frontequipmentParent : character.backequipmentParent);
        character.setEquipment(gameObject);
        transform.localScale = regularScale;
        owner = character;
        onGrab?.Invoke();
    }

    public virtual void setAsEquipment(Transform equipmentParent)
    {
        transform.parent = equipmentParent;
        transform.localPosition = positionWhenEquipped;
        transform.localEulerAngles = rotationWhenEquipped;
    }

    public GameObject getObj() => gameObject;
    public abstract void Action(CharacterInteractor interactor, float angle);

    public void DestroyEquipment()
    {
        transform.parent = null;
        owner.loseEquipment();

        if (respawnController != null)
        {
            respawnController.Destroy(0.5f);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void throwOut()
    {
      
        transform.parent = null;
        owner.loseEquipment();
        DropOutEquipmentController throwOut = GetComponent<DropOutEquipmentController>();
        if (throwOut != null)
        {
            Debug.Log("throOut");
            throwOut.throwOut(owner);
        }
        owner = null;
    }

    public bool isFrontArmed() => frontArmed;
    public RuntimeAnimatorController GetAnimator() => animatorForAgatha;

    public string getAnimatorLayerName() => animatorLayerName;

    public void setLayers(string layerName, int layerOrder)
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.sortingLayerName = layerName;
            spriteRenderer.sortingOrder = layerOrder;
        }
    }

    void restart()
    {
        anim.Play("Idle");
        resetLayers();
    }
   public void resetLayers()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.sortingLayerName = defaultsortinglayer;
            spriteRenderer.sortingOrder = defaultsortingorder;
        }
    }

    public void subscribeToOnGrab(Action action) {
        onGrab += action;

    }
    public void unsubscribeFromOnGrab(Action action) { onGrab -= action; }
}
