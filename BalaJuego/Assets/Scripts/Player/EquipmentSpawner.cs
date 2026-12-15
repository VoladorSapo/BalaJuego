using UnityEngine;

public class EquipmentSpawner : MonoBehaviour {
   [SerializeField] ABaseEquipable equipment;

    public void spawnEquipment() {
        print("SPAWN EQUIPMENT");
      ABaseEquipable equipable =  Instantiate(equipment, transform.position,Quaternion.identity);
        equipable.GetComponent<DestroyRespawnController>().setRespawn(false);

    }
}