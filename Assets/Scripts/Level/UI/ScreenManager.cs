using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ScreenManager : MonoBehaviour
{
    // HUD variables
    [SerializeField] private TextMeshProUGUI txtLife;
    [SerializeField] private TextMeshProUGUI txtMoney;
    [SerializeField] private Button btnStartRound;

    // Shop & Stats menú
    [SerializeField] private GameObject buyTurretMenu;
    [SerializeField] private GameObject infoTurretMenu;

    private void Awake()
    {

        CloseMenus();
    
    }


    public void UpdateMoney(int money)
    {

        txtMoney.text = "Money: " + money;

    }

    public void UpdateHP(int lifes)
    {

        txtLife.text = "Lifes: " + lifes;

    }

    public void EnableStartButton(bool enable)
    {
        btnStartRound.enabled = enable;
    }

    public void DisplayMenu(Base selectedBase)
    {

        CloseMenus();

        if (selectedBase.GetBuiltTurret() != null)
        {
            DisplayInfoTurret(selectedBase.GetBuiltTurret(), false);

            infoTurretMenu.SetActive(true);
        }
        else
        {
            BuyMenuTurretHolder.SetBoundBase(selectedBase);

            buyTurretMenu.SetActive(true);
        }

    }

    public void DisplayInfoTurret(GameObject turret, bool fromShop)
    {

        infoTurretMenu.GetComponent<InfoTurretMenu>().Setup(turret, fromShop);

    }

    public void CloseMenus()
    {

        buyTurretMenu.SetActive(false);
        CloseInfoTurretMenu();
    }

    public void CloseInfoTurretMenu()
    {
        infoTurretMenu.SetActive(false);
    }

}
