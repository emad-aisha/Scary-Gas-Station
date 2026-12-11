using UnityEngine;

public class Fuse : DraggableItem {


    override protected void OnOverlappingGoodObject() {
        Debug.Log("in fuse box");
    }

}
