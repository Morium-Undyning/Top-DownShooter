using UnityEngine;
using TMPro;
public class UI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI HP;
    [SerializeField] private TextMeshProUGUI Ammo;
    [SerializeField] private PLayer pl;
    void Start()
    {
        
    }

    void HPUp()
    {
        HP.text = "HP = " + pl._HP;
    }

    void AmmoUp()
    {
        Ammo.text = "Ammo = " + pl.ammoScope[pl.n];
    }


    // Update is called once per frame
    void Update()
    {
        HPUp();
        AmmoUp();
    }
}
