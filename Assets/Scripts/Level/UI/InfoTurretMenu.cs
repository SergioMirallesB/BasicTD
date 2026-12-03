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
    private RectTransform rectTransform;
    private Vector2 initialAnchoredPosition;

    private Turret heldTurret;
    private GameObject displayTurret;
    private bool fromShop;
    private float shopOffsetDirection = -1f;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        initialAnchoredPosition = rectTransform.anchoredPosition;
    }

    private void OnEnable()
    {
        rectTransform.anchoredPosition = initialAnchoredPosition;

        if (fromShop)
        {
            float offset = rectTransform.rect.width + 20f;

            // La dirección se establecerá desde SCManager.
            rectTransform.anchoredPosition += new Vector2(
                shopOffsetDirection * offset,
                0f
            );
        }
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
    public void SetShopOffsetDirection(bool menuOnRight)
    {
        shopOffsetDirection = menuOnRight ? -1f : 1f;
    }
    public void Setup(GameObject turret, bool fromShop)
    {
        DiscardPreview();
        this.fromShop = fromShop;

        if (fromShop)
        {
            displayTurret = Instantiate(turret, BuyMenuTurretHolder.GetBoundBase().transform);

            displayTurret.GetComponent<SpriteRenderer>().sortingOrder += 1;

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

        EventsManager.InvokeSellTurret(displayTurret);

    }

    public void CloseThis()
    {

        SfxController.Play(SoundEffects.MenuCloseSfx);
        this.gameObject.SetActive(false);
    }

}
