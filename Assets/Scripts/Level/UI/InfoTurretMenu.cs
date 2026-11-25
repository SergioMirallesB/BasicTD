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
    [SerializeField] private Button btnClose;
    private Vector3 initialPosition;

    private Turret heldTurret;
    private GameObject displayTurret;
    private bool fromShop;

    private void Awake()
    {
        initialPosition = transform.position;
    }

    private void DiscardPreview()
    {
        if (fromShop && displayTurret != null && !displayTurret.GetComponent<Turret>().GetCanFire())
        {
            Destroy(displayTurret);
        }

        displayTurret = null;
        heldTurret = null;
    }

    public void Setup(GameObject turret, bool fromShop)
    {
        DiscardPreview();
        this.fromShop = fromShop;

        if (fromShop)
        {
            displayTurret = Instantiate(turret, BuyMenuTurretHolder.GetBoundBase().transform);

        } else
        {

            displayTurret = turret;

        }

        heldTurret = displayTurret.GetComponent<Turret>();

        heldTurret.SetVisibleRange(true);

        txtName.text = heldTurret.GetTurretName();

        txtAttackSpd.text = "Attacks/S: " + heldTurret.GetAtksSpd();

        txtRange.text = "Range: " + heldTurret.GetRange();

        imageHolder.sprite = turret.GetComponent<SpriteRenderer>().sprite;

        btnBuy.gameObject.SetActive(fromShop);
        btnSell.gameObject.SetActive(!fromShop);



    }
    private void OnEnable()
    {
        if (fromShop)
        {
            transform.position = initialPosition - new Vector3(
                GetComponent<RectTransform>().rect.width + 20f,
                0f,
                0f
            );
        }
        else
        {
            transform.position = initialPosition;
        }
    }

    private void OnDisable()
    {
        if (fromShop)
        {
            DiscardPreview();

        } else
        {
            heldTurret.GetComponent<Turret>().SetVisibleRange(false);

        }

    }

    public void BuyTurret()
    {

        EventsManager.InvokeBuyTurret(displayTurret);

    }

    public void SellTurret()
    {

        // TODO EventsManager.InvokeSellTurret(displayTurret);

    }

    public void CloseThis()
    {
        this.gameObject.SetActive(false);
    }

}
