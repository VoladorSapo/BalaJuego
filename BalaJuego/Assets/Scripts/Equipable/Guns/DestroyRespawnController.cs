using System;
using System.Collections;
using UnityEngine;

public class DestroyRespawnController : MonoBehaviour
{
    [SerializeField] bool respawn;
    Action respawnAction;
    ITimeManager timer;
    Vector3 startPosition;
    Transform startParent;
    Vector3 startRotation;
    SpriteRenderer spriteRenderer;
    Coroutine destroy;
    private void Awake()
    {
        respawnAction = () => { };

    }
    private void Start()
    {
        SetTransform();

        timer = ServiceLocator.Instance.Get<ITimeManager>();
        ServiceLocator.Instance.Get<ILevelController>().subscribeToRestart(InvokeRespawn);
        if (respawn)
        {
            respawnAction += () => gameObject.SetActive(true);
        }
        else
        {
            respawnAction += () => Destroy(this.gameObject);
        }

    }
    public void SetTransform() {

        startPosition = transform.position;
        startRotation = transform.eulerAngles;
        startParent = transform.parent;
    }
    public void InvokeRespawn()
    {
        if (destroy != null)
            StopCoroutine(destroy);
        transform.parent = startParent;
        transform.position = startPosition;
        transform.eulerAngles = startRotation;

        respawnAction.Invoke();
    }
    public void Destroy(float time = 0)
    {
        destroy = StartCoroutine(delayDestroy(time));
    }
    IEnumerator delayDestroy(float time = 0)
    {
        yield return new WaitForSeconds(time / timer.getMagnitude());
        if (respawn)
        {
            this.gameObject.SetActive(false);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void OnDestroy()
    {
        ServiceLocator.Instance.Get<ILevelController>().unSubscribeToRestart(InvokeRespawn);
    }
    public void subscribeToRespawnAction(Action action)
    {
        if (respawn)
            respawnAction += action;
    }
    public void unsubscribeToRespawnAction(Action action)
    {
        if (respawn)
            respawnAction -= action;
    }

    public void setRespawn(bool respawn) {
        this.respawn = respawn;
    }

}