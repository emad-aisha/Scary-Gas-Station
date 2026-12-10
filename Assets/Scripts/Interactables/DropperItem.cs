using UnityEngine;

public class DropperItem : MonoBehaviour {

    enum DraggableItemTypes {
        Snack,
        Fuse
    }

    [SerializeField] DraggableItemTypes prefferedType;

    public bool isGoodItem(DraggableItem itemToTest) {
        switch (prefferedType) {
            case DraggableItemTypes.Snack: if ((Snack)itemToTest != null) return true; break;
            case DraggableItemTypes.Fuse: if ((Fuse)itemToTest != null) return true; break;

            default: Debug.Log("Missing a case for DraggableItemTypes"); break;
        }


        return false;
    }


}
