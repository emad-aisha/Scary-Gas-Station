using UnityEngine;

public class Snack : DraggableItem {

    [SerializeField] PlayerDataManager.SnackOptions snackOption;

    override protected void Start() {
        base.Start();
        prefferedClass = "ShoppingCart";
    }


    override protected void OnOverlappingGoodObject() {
        Debug.Log("in shopping cart");
        PlayerDataManager.instance.AddToShoppingCart(snackOption);
    }

}
