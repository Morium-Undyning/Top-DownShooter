using UnityEngine;

public class Ammo : MonoBehaviour
{
    public int _speed = 5;
    [SerializeField] float timer = 3f;
    public int numGun;
    private int numColl = 0;
    private int lim = 3;
   void Start()
    {
        
    }
    void Move()
    {
        transform.Translate(Vector3.forward * _speed * Time.deltaTime);
    }

    
    void Update()
    {
        Move();
        if (timer > 0)
        {
            timer -= Time.deltaTime;

        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Enemy")
        {
            
           
            if (numGun == 0)
            {
                other.gameObject.GetComponent<Enemy>()._HP -= 40f;
                Destroy(gameObject);
            }
            else if (numGun == 1)
            {
                other.gameObject.GetComponent<Enemy>()._HP -= 80f;
                Destroy(gameObject);
            }
            else
            {
                Destroy(other.gameObject);
                numColl++;
                if (numColl >= lim)
                {
                    Destroy(gameObject);
                }
            }
                
        }
        
    }
}
