using UnityEngine;

public class Spawn : MonoBehaviour
{
    [SerializeField] private Transform[] overSpawntransform;
    [SerializeField] private Transform[] spawntransform;

    private float TimeRespawn;
    [SerializeField] private float Totimerespawn = 3f;

    [SerializeField] private Vector3 spawns;

    [SerializeField] private GameObject enemys;
    void Start()
    {
        TimeRespawn = Totimerespawn;
        spawns = FindTransformSpawn();
    }

    void SpawnEnemy()
    {
        if(TimeRespawn < 0)
        {
            spawns = FindTransformSpawn();
            GameObject enemy = Instantiate(enemys);
            enemy.transform.position = spawns;
            enemy.gameObject.GetComponent<Enemy>().num = Random.Range(0,2);
            TimeRespawn = Totimerespawn;
        }
        else
        {
            TimeRespawn -= Time.deltaTime;
        }
        
    }

    Vector3 FindTransformSpawn()
    {
        int posX= (int)Random.Range(spawntransform[1].position.x, spawntransform[0].position.x);
        int posY= (int)Random.Range(spawntransform[1].position.z, spawntransform[0].position.z);
        for (int i = 0; i < 0; i++)
        {
            posX = (int) Random.Range(spawntransform[1].position.x, spawntransform[0].position.x);
            
            if(posX < overSpawntransform[1].position.x && posX > overSpawntransform[0].position.x)
            {
                break;
            }
        }
        for (int i = 0; i < 0; i++)
        {
            posY = (int)Random.Range(spawntransform[1].position.z, spawntransform[0].position.z);

            if (posY < overSpawntransform[1].position.z && posY > overSpawntransform[0].position.z)
            {
                break;
            }
        }
 
        return new Vector3(posX, 0, posY);
    }

    // Update is called once per frame
    void Update()
    {
        SpawnEnemy();
    }
}
