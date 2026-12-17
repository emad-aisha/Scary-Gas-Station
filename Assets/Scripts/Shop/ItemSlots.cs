using System;
using System.Collections.Generic;
using UnityEngine;

/// A set of spots where shop items appear (fuse box side panel, snack station).
/// Each slot has a spawn point and the prefab that goes there.
/// The Shop calls Restock() when the player buys this item.

public class ItemSlots : MonoBehaviour {
    public enum RestockMode {
        OneItem,   // buying adds one item (fuses)
        FillAll    // buying fills every empty slot (snack restock)
    }

    [Serializable]
    public class Slot {
        public Transform point;
        public GameObject prefab;
        [HideInInspector] public GameObject current;
    }

    [SerializeField] RestockMode mode = RestockMode.OneItem;
    [SerializeField] List<Slot> slots = new();

    [Tooltip("How many slots are filled when the night starts. -1 = all of them.")]
    [SerializeField] int startingItems = 0;

    ///True if at least one slot is empty
    public bool HasSpace {
        get {
            foreach (Slot slot in slots) {
                if (IsEmpty(slot)) return true;
            }
            return false;
        }
    }


    #region Setup
    void Start() {
        if (startingItems < 0) FillAll();
        else for (int i = 0; i < startingItems; i++) AddOne();
    }
    #endregion


    #region Public
    ///Called by the Shop when this item is bought
    public void Restock() {
        if (mode == RestockMode.OneItem) AddOne();
        else FillAll();
    }

    ///Spawns one item in the first empty slot. Returns false if all are full
    public bool AddOne() {
        foreach (Slot slot in slots) {
            if (!IsEmpty(slot)) continue;

            Spawn(slot);
            return true;
        }
        return false;
    }

    public void FillAll() {
        foreach (Slot slot in slots) {
            if (IsEmpty(slot)) Spawn(slot);
        }
    }
    #endregion


    #region Private Helpers
    // A slot is empty once its item was used up (draggable items destroy themselves when dropped)
    bool IsEmpty(Slot slot) => slot.point != null && slot.prefab != null && slot.current == null;

    void Spawn(Slot slot) {
        slot.current = Instantiate(slot.prefab, slot.point.position, slot.point.rotation);
    }
    #endregion
}
