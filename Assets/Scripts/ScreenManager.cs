using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ScreenManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI txtLife;
    [SerializeField] private TextMeshProUGUI txtMoney;
    [SerializeField] private Button btnStartRound;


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

}
