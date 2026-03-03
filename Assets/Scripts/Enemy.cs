using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class Enemy : MonoBehaviour
{
    Rigidbody body;

    [SerializeField] private float _speed = 10f;
    public float _HP = 100f;

    [SerializeField] private Vector3 moveDirection;

    [SerializeField] private Transform player;
    [SerializeField] private PLayer Statplayer;

    [SerializeField] private float timereload;
    [SerializeField] private float Uptimereload = 2f;

    [SerializeField] private bool IsCollision = false;

    [SerializeField] private Renderer rd;

    [SerializeField] private GameObject Buf;

    public int num;

    void Start()
    {
        player = FindFirstObjectByType<PLayer>().transform;
        Statplayer = FindFirstObjectByType<PLayer>();
        rd = GetComponent<Renderer>();
        Spawns();
        timereload = 1f;
    }

    void Spawns()
    {
        if (num == 0)
        {
            rd.material.color = Color.black;
            _speed = 5f;

        }
        else
        {
            rd.material.color = Color.red;
        }
    }

    void Death()
    {
        if(_HP <= 0)
        {
            int i = Random.Range(0, 9);
            if (i < 4)
            {
                GameObject _buf = Instantiate(Buf);
                _buf.transform.position = transform.position;
                _buf.GetComponent<FloorObjext>().numOBJ = i;
            }
            Destroy(gameObject);
        }
    }

    void Timering()
    {
        if(timereload > 0)
            timereload -= Time.deltaTime;
    }

    void Attack()
    {
        if (IsCollision && timereload <= 0)
        {
            Statplayer._HP -= 20;
            timereload = Uptimereload;
        }
    }

    void AttackBlack()
    {
        if (IsCollision && timereload <= 0)
        {
            Statplayer._HP -= 50;
            Destroy(gameObject);
        }
    }
    private void Move()
    {
        transform.LookAt(player);
        transform.Translate(Vector3.forward * _speed * Time.deltaTime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision != null)
        {
            if(collision.gameObject.tag == "Player")
            {
                IsCollision = true;
            }
        }
    }
    private void OnCollisionExit(Collision collision)
    {
        if (collision != null)
        {
            if (collision.gameObject.tag == "Player")
            {
                IsCollision = false;
            }
        }
    }



    // Update is called once per frame
    void Update()
    {
        Move();
        Timering();
        if (num==0)
        {
            AttackBlack();
        }else
            Attack();
        Death();
    }
}
