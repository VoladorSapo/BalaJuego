using UnityEngine;

public class AnimatorLayerManager : MonoBehaviour
{
    [SerializeField] string[] pickfromLayers;
    Animator anim;
    PlayerInteractor player;

    private void Start()
    {
        anim = GetComponent<Animator>();
        player = GetComponentInParent<PlayerInteractor>();
    }
    public void PickLayer(string targetLayer)
    {
      //  Debug.Log("PICK LAYER" + targetLayer);
        ResetPickfromLayers();
        anim.SetLayerWeight(anim.GetLayerIndex(targetLayer), 1);
    }
    
    public void ResetPickfromLayers()
    {
      //  print("resetpickfromlayers");
        foreach (var layer in pickfromLayers)
        {
            anim.SetLayerWeight(anim.GetLayerIndex(layer), 0);
        }
    }

     public void SwapAnim(RuntimeAnimatorController runtimeAnimatorController)
    {
        var info = anim.GetCurrentAnimatorStateInfo(0);
        int hash = info.fullPathHash;
        float t = info.normalizedTime;

        anim.runtimeAnimatorController = runtimeAnimatorController;
        anim.Play(hash, 0, t);
        anim.Update(0f);
    }
    private void OnEnable() {
        if (player != null) {
            player.recoverPlayerGun();
        }
    }
}
