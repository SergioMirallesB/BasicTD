using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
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

    [SerializeField] private RectTransform buyMenuRect;
    [SerializeField] private RectTransform infoMenuRect;

    private bool selectedBaseOnRight;

    private Vector2 buyMenuAnchorMin;
    private Vector2 buyMenuAnchorMax;

    private Vector2 infoMenuAnchorMin;
    private Vector2 infoMenuAnchorMax;


    private void Awake()
    {
        buyMenuAnchorMin = buyMenuRect.anchorMin;
        buyMenuAnchorMax = buyMenuRect.anchorMax;

        infoMenuAnchorMin = infoMenuRect.anchorMin;
        infoMenuAnchorMax = infoMenuRect.anchorMax;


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

        SetMenuPosition(selectedBase);

        BuyMenuTurretHolder.SetBoundBase(selectedBase);

        selectedBase.SetSelected(true);


        if (selectedBase.GetBuiltTurret() != null)
        {

            DisplayInfoTurret(selectedBase.GetBuiltTurret(), false);

        }
        else
        {


            SfxController.Play(SoundEffects.MenuOpenSfx);

            buyTurretMenu.SetActive(true);

        }

    }

    public void DisplayInfoTurret(GameObject turret, bool fromShop)
    {
        InfoTurretMenu infoMenu = infoTurretMenu.GetComponent<InfoTurretMenu>();

        infoMenu.SetShopOffsetDirection(!selectedBaseOnRight);

        infoMenu.Setup(turret, fromShop);


        SfxController.Play(SoundEffects.MenuOpenSfx);

        infoTurretMenu.SetActive(true);
    }

    public void CloseMenus()
    {

        SfxController.Play(SoundEffects.MenuCloseSfx);

        buyTurretMenu.SetActive(false);
        CloseInfoTurretMenu();

        Base currentSelectedBase = BuyMenuTurretHolder.GetBoundBase();

        if (currentSelectedBase != null)
        {
            currentSelectedBase.SetSelected(false);
        }
    }

    public void CloseInfoTurretMenu()
    {
        infoTurretMenu.SetActive(false);
    }

    private void SetMenuPosition(Base selectedBase)
    {
        Vector3 screenPosition = Camera.main.WorldToScreenPoint(
            selectedBase.transform.position
        );

        selectedBaseOnRight = screenPosition.x > Screen.width / 2f;

        bool menuOnRight = !selectedBaseOnRight;

        SetMenuAnchors(
            buyMenuRect,
            buyMenuAnchorMin,
            buyMenuAnchorMax,
            selectedBaseOnRight
        );

        SetMenuAnchors(
            infoMenuRect,
            infoMenuAnchorMin,
            infoMenuAnchorMax,
            selectedBaseOnRight
        );
    }

    private void SetMenuAnchors(
    RectTransform rect,
    Vector2 originalMin,
    Vector2 originalMax,
    bool flip)
    {
        if (flip)
        {
            rect.anchorMin = new Vector2(
                1f - originalMax.x,
                originalMin.y
            );

            rect.anchorMax = new Vector2(
                1f - originalMin.x,
                originalMax.y
            );
        }
        else
        {
            rect.anchorMin = originalMin;
            rect.anchorMax = originalMax;
        }
    }
    

}
