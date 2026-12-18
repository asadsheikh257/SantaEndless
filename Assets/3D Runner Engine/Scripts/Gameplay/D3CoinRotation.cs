using UnityEngine;

public class D3CoinRotation : MonoBehaviour {


    void OnTriggerEnter(Collider col)
    {
        if (!col.CompareTag("Item") || !col.TryGetComponent<D3Item>(out var item)) return;

        if (item.itemRotate != null) item.itemRotate.PlayCoin();
        if (item.typeItem == D3Item.TypeItem.Moving_Obstacle) item.UseMovingItem();
    }
	
}
