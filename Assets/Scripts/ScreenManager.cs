using TMPro;
using UnityEngine;

public class ScreenManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI txtLife;
    [SerializeField] private TextMeshProUGUI txtMoney;


    public void UpdateMoney(int money)
    {

        txtMoney.text = "Money: " + money;

    }

    public void UpdateLife(int lifes)
    {

        txtLife.text = "Lifes: " + lifes;

    }


}
