using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ScreenManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI txtLife;
    [SerializeField] private TextMeshProUGUI txtMoney;
    [SerializeField] private Button btnStartRound;

        // Base Menús
    [SerializeField] private GameObject buyTurretMenu;
    [SerializeField] private GameObject turretInfoMenu;

    private void OnEnable()
    {
        EventsManager.BaseSelected += DisplayMenu;
    }

    private void OnDisable()
    {
        EventsManager.BaseSelected -= DisplayMenu;
    }

    private void Awake()
    {
        CloseMenus();

    }

    public void UpdateMoney(int money)
    {

        txtMoney.text = "Money: " + money;

    }

    public void UpdateLife(int lifes)
    {

        txtLife.text = "Lifes: " + lifes;

    }

    public void EnableStartButton(bool enable)
    {
        btnStartRound.enabled = enable;
    }

    private void DisplayMenu(Base selectedBase)
    {

        buyTurretMenu.SetActive(false);
        //turretInfoMenu.SetActive(false);


        if (selectedBase.GetBuiltTurret() != null)
        {
            SetupInfoMenu(selectedBase.GetBuiltTurret());

            turretInfoMenu.SetActive(true);
        }
        else
        {
            buyTurretMenu.SetActive(true);
        }

    }

    private void SetupInfoMenu(GameObject turret)
    {

        // TODO

    }

    public void CloseMenus()
    {

        buyTurretMenu.SetActive(false);
        //turretInfoMenu.SetActive(false);
    }

}
