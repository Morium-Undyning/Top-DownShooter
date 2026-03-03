using UnityEngine;

public class FloorObjext : MonoBehaviour
{
    public enum ammo
    {
        Pistol,
        AK,
        RPG,
        HP
    }

    [SerializeField] private ammo _am;

    public int numOBJ;
    void Start()
    {
        Numeration();
    }
    void Numeration()
    {
        if (numOBJ == 0)
        {
            _am = ammo.Pistol;
        }else if (numOBJ == 1)
        {
            _am = ammo.AK;
        }else if (numOBJ == 2)
        {
            _am = ammo.RPG;
        }
        else if (numOBJ == 3)
        {
            _am= ammo.HP;
        }
    }



    private void OnTriggerEnter(Collider other)
    {

        if (other.tag=="Player")
        {
            if (_am==ammo.HP)
            {
                other.GetComponent<PLayer>()._HP += 50;
            }
            else if(_am == ammo.Pistol)
            {
                other.GetComponent<PLayer>().ammoScope[0] += 15;
            }
            else if (_am == ammo.AK)
            {
                other.GetComponent<PLayer>().ammoScope[1] += 45;
            }
            else if (_am == ammo.RPG)
            {
                other.GetComponent<PLayer>().ammoScope[2] += 5;
            }
            Destroy(gameObject);
        }
        
    }



    // Update is called once per frame
    void Update()
    {
        
    }
}
