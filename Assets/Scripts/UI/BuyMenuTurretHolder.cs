using UnityEngine;
using UnityEngine.UI;

public class BuyMenuTurretHolder : MonoBehaviour
{
    [SerializeField] private GameObject holdingTurret;
    [SerializeField] private Image image;

    public void Awake()
    {
        this.image.sprite = holdingTurret.GetComponent<SpriteRenderer>().sprite;

    }
    public void BuyTurret()
    {

        EventsManager.InvokeBuyTurret(holdingTurret);

    }

}
