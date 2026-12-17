using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;

/// One thing the player can buy. Set these up in the Shop's Inspector.

[Serializable]
public class ShopItem {
    public string itemName = "Fuse";
    public int price = 10;
    public Button buyButton;

    [Tooltip("Optional: text that shows the name and price, e.g. 'Fuse - $10'")]
    public TMP_Text label;

    [Tooltip("Optional: where the item appears (fuse panel, snack station). Can't buy if it's already full.")]
    public ItemSlots restockSlots;

    [Tooltip("Optional: anything else to do when bought (e.g. add a battery to the flashlight)")]
    public UnityEvent onPurchased;
}

/// The shop tab on the laptop: shows money, buys items, and has a Camera tab button.
public class Shop : MonoBehaviour {
    [Header("Items")]
    [SerializeField] List<ShopItem> items = new();

    [Header("UI")]
    [SerializeField] TMP_Text moneyText;
    [Tooltip("Optional: short feedback like 'Bought Fuse' or 'Not enough money'")]
    [SerializeField] TMP_Text messageText;
    [SerializeField] float messageDuration = 2f;

    [Header("Camera Tab")]
    [SerializeField] Button cameraTabButton;
    [Tooltip("Mathurin hooks the camera switch up here")]
    public UnityEvent onCameraTabClicked;

    float messageTimer;


    #region Setup
    void Awake() {
        foreach (ShopItem item in items) {
            if (item.buyButton == null) continue;

            ShopItem captured = item;   // each button buys its own item
            item.buyButton.onClick.AddListener(() => Buy(captured));
        }

        if (cameraTabButton != null) cameraTabButton.onClick.AddListener(() => onCameraTabClicked.Invoke());
    }

    void OnEnable() {
        MoneyManager.OnMoneyChanged += OnMoneyChanged;
        if (messageText != null) messageText.text = "";
        RefreshMoney();
        RefreshItems();
    }

    void OnDisable() { MoneyManager.OnMoneyChanged -= OnMoneyChanged; }

    void Update() {
        // Slots empty out as the player uses items, so keep the buttons up to date
        RefreshItems();

        if (messageTimer > 0f) {
            messageTimer -= Time.unscaledDeltaTime;
            if (messageTimer <= 0f && messageText != null) messageText.text = "";
        }
    }
    #endregion


    #region Buying
    public void Buy(ShopItem item) {
        if (item.restockSlots != null && !item.restockSlots.HasSpace) {
            ShowMessage($"{item.itemName} is already full");
            return;
        }

        if (!MoneyManager.TrySpend(item.price)) {
            ShowMessage("Not enough money");
            return;
        }

        if (item.restockSlots != null) item.restockSlots.Restock();
        item.onPurchased?.Invoke();

        ShowMessage($"Bought {item.itemName}");
    }
    #endregion


    #region Private Helpers
    void OnMoneyChanged(int newAmount) { RefreshMoney(); }

    void RefreshMoney() {
        if (moneyText != null) moneyText.text = $"${MoneyManager.Money}";
    }

    void RefreshItems() {
        foreach (ShopItem item in items) {
            if (item.label != null) item.label.text = $"{item.itemName}  -  ${item.price}";

            if (item.buyButton != null) {
                bool hasSpace = item.restockSlots == null || item.restockSlots.HasSpace;
                item.buyButton.interactable = MoneyManager.CanAfford(item.price) && hasSpace;
            }
        }
    }

    void ShowMessage(string message) {
        if (messageText == null) return;
        messageText.text = message;
        messageTimer = messageDuration;
    }
    #endregion


    #region Debug (right-click the component header in Play Mode)
    [ContextMenu("Debug/Add $50")]
    void DebugAddMoney() { MoneyManager.AddMoney(50); }
    #endregion
}
