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
    [SerializeField] private GameObject turretInfoMenu;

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

        buyTurretMenu.SetActive(false);
        //turretInfoMenu.SetActive(false);


        if (selectedBase.GetBuiltTurret() != null)
        {
            SetupInfoMenu(selectedBase);

            turretInfoMenu.SetActive(true);
        }
        else
        {
            BuyMenuTurretHolder.SetBoundBase(selectedBase);

            buyTurretMenu.SetActive(true);
        }

    }

    private void SetupInfoMenu(Base selectedBase)
    {

        // TODO

    }

    public void CloseMenus()
    {

        buyTurretMenu.SetActive(false);
        //turretInfoMenu.SetActive(false);
    }

}
