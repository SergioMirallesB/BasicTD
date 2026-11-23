using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InfoTurretMenu : MonoBehaviour
{

    [SerializeField] private TextMeshProUGUI txtName;
    [SerializeField] private TextMeshProUGUI txtAttackSpd;
    [SerializeField] private TextMeshProUGUI txtRange;
    [SerializeField] private Image imageHolder;
    [SerializeField] private Button btnBuy;
    [SerializeField] private Button btnSell;

    private Turret heldTurret;

    public void Setup(GameObject turret, bool fromShop)
    {
        heldTurret = turret.GetComponent<Turret>();

        heldTurret.SetVisibleRange(true);

        txtName.text = heldTurret.GetTurretName();

        txtAttackSpd.text = "Attacks/S: " + heldTurret.GetAtksSpd();

        txtRange.text = "Range: " + heldTurret.GetRange();

        imageHolder.sprite = turret.GetComponent<SpriteRenderer>().sprite;

        btnBuy.gameObject.SetActive(fromShop);
        btnSell.gameObject.SetActive(!fromShop);

    }

    private void OnDisable()
    {
        heldTurret.GetComponent<Turret>().SetVisibleRange(false);
    }

}
