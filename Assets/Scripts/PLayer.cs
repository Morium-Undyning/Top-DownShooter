using UnityEngine;
using UnityEngine.EventSystems;

public class PLayer : MonoBehaviour
{
    Rigidbody body;

    [SerializeField] private float _speed = 10f;
    public int _HP = 100;

    private Vector3 moveDirection;

    private Camera MC;
    public LayerMask groundLayer;
    [SerializeField] private GameObject gun;

    [SerializeField] private GameObject ammo;
    public int[] ammoScope;
    [SerializeField] private float[] timeReload;
    [SerializeField] private float realoading = 0;
    [SerializeField] private Transform shoot;

    public int n=0;

    public enum Weapon
    {
        Pistol,
        AK,
        RPG
    }
    [SerializeField] private Weapon _weapon;

    void Shoot()
    {
        int numer = 0;
        if (_weapon == Weapon.Pistol)
        {
            numer = 0;
        }else if (_weapon == Weapon.AK)
        {
            numer = 1;
        }
        else if (_weapon == Weapon.RPG)
        {
            numer = 2;
        }
        if (ammoScope[numer] > 0 )
        {
            realoading = timeReload[numer];
            GameObject ammos = Instantiate(ammo);
            ammos.GetComponent<Ammo>().numGun = numer;
            ammos.GetComponent<Renderer>().material.color = gun.gameObject.GetComponentInChildren<Renderer>().material.color;
            ammoScope[numer]--;
            ammos.transform.position = shoot.position;
            ammos.transform.rotation = gun.transform.rotation;
        }
        
    }

    void Death()
    {
        this.GetComponent<Renderer>().material.color = Color.yellow;
        this.GetComponent<PLayer>().enabled = false;
    }

    void Controller()
    {
        if (Input.GetMouseButtonDown(0) &&realoading <=0)
        {
            Shoot();
        }
        else
        {
            realoading -= Time.deltaTime;
        }

        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            _weapon = Weapon.Pistol;
            gun.gameObject.GetComponentInChildren<Renderer>().material.color = new Color(1f,0f,1f);
            n = 0;
        }else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            _weapon = Weapon.AK;
            gun.gameObject.GetComponentInChildren<Renderer>().material.color = new Color(1f, 0f, 0f);
            n = 1;
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            _weapon = Weapon.RPG;
            gun.gameObject.GetComponentInChildren<Renderer>().material.color = new Color(0f, 0f, 0f);
            n = 2;
        }
    }

    void RotWeapon()
    {
        Vector3 mousePosition = MousePos();
      
        Vector3 direction = mousePosition - gun.transform.position;

        direction.y = 0;

        
        if (direction != Vector3.zero)
        {
            
            Quaternion targetRotation = Quaternion.LookRotation(direction);

            
            gun.transform.rotation = targetRotation;
        }

        
    }

    

    Vector3 MousePos()
    {
        Vector3 mouseScreenPosition = Input.mousePosition;
        Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(mouseScreenPosition);

        return mouseWorldPosition;
    }
    

    
    void Start()
    {
        body = GetComponent<Rigidbody>();
        MC = Camera.main;
        gun.gameObject.GetComponentInChildren<Renderer>().material.color = new Color(1f, 0f, 1f);
    }

    private void RotatePlayerToMouse() 
    {
        Ray ray = MC.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, Mathf.Infinity, groundLayer))
        {
            Vector3 pointToLook = hit.point;

            
            pointToLook.y = transform.position.y;


            transform.LookAt(pointToLook);
        }
    }

    private void Move()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        moveDirection = transform.TransformDirection(new Vector3(x, 0, z)) * _speed;


        body.linearVelocity = new Vector3(moveDirection.x, body.linearVelocity.y, moveDirection.z);

    }
    private void Update()
    {
        RotWeapon();
        RotatePlayerToMouse();
        Controller();
    }

    
    void FixedUpdate()
    {
        Move();
        if (_HP <=0)
        {
            Death();
        }
    }
}
