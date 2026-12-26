using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class LevelAreaController : MonoBehaviour
{
    [SerializeField] public List<AEnemyBehaviour> enemies;
    [SerializeField] int aliveEnemies;

    [SerializeField] List<Throwable> botellas;
    public int intactBottles;

    [SerializeField] GameObject colliders;

    Unity.Cinemachine.CinemachineVirtualCamera virtCamera;


    bool started;
    [field: SerializeField] public BoxCollider2D startCollider { get; private set; }
    [field: SerializeField] public BoxCollider2D endCollider { get; private set; }

    [field: SerializeField] public BoxCollider2D startTrigger { get; private set; }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            print("START");
            print(collision.name);
            started = true;
            ServiceLocator.Instance.Get<ILevelController>().startArea(this);

            startCollider.gameObject.SetActive(true);
            endCollider.gameObject.SetActive(true);
            startTrigger.gameObject.SetActive(false);

            enemyDie(null);

        }
    }
    public void enemyDie(AEnemyBehaviour enemy)
    {
        if (enemy != null && enemy.gameObject.activeSelf)
        {
            aliveEnemies--;
            ServiceLocator.Instance.Get<IsoftLock>().checkAll();
        }
        if (started && aliveEnemies == 0)
        {
            endCollider.gameObject.SetActive(false);
            startTrigger.gameObject.SetActive(false);
            started = false;
            ServiceLocator.Instance.Get<ILevelController>().endArea(this);
        }
    }
    public void destroyBottle(ABaseEquipable botel)
    {
        if (botel.gameObject.activeSelf)
        {
            intactBottles--;
            ServiceLocator.Instance.Get<IsoftLock>().checkAll();

        }
    }
    private void Start()
    {
        ServiceLocator.Instance.Get<ILevelController>().subscribeToRestart(restart);
    }
    private void OnDestroy() {
        ServiceLocator.Instance.Get<ILevelController>().unSubscribeToRestart(restart);

    }
    [ContextMenu("Auto Find Enemies")]
    public void findAllEnemies() {
        if (!Application.isPlaying) {

            PolygonCollider2D tempPoly = gameObject.AddComponent<PolygonCollider2D>();
            tempPoly.isTrigger = true;
            List<Vector2> points = new List<Vector2>();

            points.Add(transform.InverseTransformPoint(new Vector2(startCollider.transform.position.x, startCollider.transform.position.y + startCollider.size.y / 2)));
            points.Add(transform.InverseTransformPoint(new Vector2(startCollider.transform.position.x, endCollider.transform.position.y - startCollider.size.y / 2)));
            points.Add(transform.InverseTransformPoint(new Vector2(endCollider.transform.position.x, startCollider.transform.position.y - startCollider.size.y / 2)));
            points.Add(transform.InverseTransformPoint(new Vector2(endCollider.transform.position.x, endCollider.transform.position.y + startCollider.size.y / 2)));
            tempPoly.points = points.ToArray();

            List<Collider2D> results = new List<Collider2D>();
            tempPoly.Overlap(ContactFilter2D.noFilter, results);



            DestroyImmediate(tempPoly);
            enemies.Clear();

            foreach (Collider2D coll in results) {
                AEnemyBehaviour enemy = coll.GetComponent<AEnemyBehaviour>();
                if (enemy != null && !enemies.Contains(enemy)) {
                    enemies.Add(enemy);
                }

            }
        }
        aliveEnemies = enemies.Count;
    }

    void restart()
    {
        aliveEnemies = enemies.Count;
        started = false;
        foreach (AEnemyBehaviour enem in enemies)
        {
           // print(enem.name);
            enem.gameObject.SetActive(true);
            enem.restart(this);
        }
        foreach (Throwable botel in botellas)
        {
            //botel.gameObject.SetActive(true);
            //botel.resTart(this);
        }
      //  print("restae");
        startTrigger.gameObject.SetActive(true);
        startCollider.gameObject.SetActive(false);
        endCollider.gameObject.SetActive(false);
    }
}
