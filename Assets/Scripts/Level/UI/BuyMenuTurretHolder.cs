using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BuyMenuTurretHolder : MonoBehaviour
{
    [SerializeField] private GameObject holdingTurret;
    [SerializeField] private TextMeshProUGUI txtPrice;
    [SerializeField] private Image image;
    private static Base boundBase;

    public void Awake()
    {
        image.sprite = holdingTurret.GetComponent<SpriteRenderer>().sprite;
        txtPrice.text = holdingTurret.GetComponent<Turret>().GetPrice().ToString();
    }

    public static void SetBoundBase(Base selectedBase)
    {
        boundBase = selectedBase;
    }
    public static Base GetBoundBase()
    {
        return boundBase;
    }

    public void BuyTurret()
    {
        EventsManager.InvokeDisplayInfoTurret(holdingTurret, true);

    }

}
