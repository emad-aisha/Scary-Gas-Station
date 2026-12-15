using System;
using UnityEngine;

/// The player's money during a night. Stored in the save data (GameManager.Data.money),
/// so it carries over between nights and rolls back if a night is lost.
/// Static - nothing needs to be placed in a scene.
///
/// Customers:  MoneyManager.AddMoney(amount)
/// Shop:       MoneyManager.TrySpend(price)
/// UI:         subscribe to MoneyManager.OnMoneyChanged (unsubscribe in OnDisable!)

public static class MoneyManager {
    /// Fires with the new total whenever money changes
    public static event Action<int> OnMoneyChanged;

    // Used when testing a scene directly without the GameManager (no save data)
    static int testMoney = 50;

    public static int Money => GameManager.instance != null ? GameManager.instance.Data.money : testMoney;

    public static bool CanAfford(int price) => price >= 0 && Money >= price;

    public static void AddMoney(int amount) {
        if (amount <= 0) return;
        SetMoney(Money + amount);
    }

    /// Spends money if the player can afford it. Returns false if not
    public static bool TrySpend(int price) {
        if (!CanAfford(price)) return false;

        SetMoney(Money - price);
        return true;
    }

    static void SetMoney(int value) {
        value = Mathf.Max(0, value);

        if (GameManager.instance != null) GameManager.instance.Data.money = value;
        else testMoney = value;

        OnMoneyChanged?.Invoke(value);
    }
}
