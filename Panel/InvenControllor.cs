using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InvenControllor : MonoBehaviour
{
    public List<TradeInven> trade = new List<TradeInven>();
    // Start is called before the first frame update
    void Start()
    {
        for (int i = 0; i < trade.Count; i++)
        {
            trade[i].Icon.sprite = MakeMap.Instance.Items[i].Image;
        }
    }

    // Update is called once per frame
    void Update()
    {
    }
    public void UpdateInven()
    {
        for (int i = 0; i < trade.Count; i++)
        {
            trade[i].Count.text = InventoryMain.instance.GetItemCount(MakeMap.Instance.Items[i]).ToString();
        }
    }
}
