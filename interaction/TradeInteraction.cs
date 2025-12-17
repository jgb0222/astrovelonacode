using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TradeInteraction : MonoBehaviour
{
    bool once = true;
    // Start is called before the first frame update
    private void OnEnable()
  {
        once = false;
        

    }
  public void IntoTradePanel()
  {
        //if(Vector3.Distance(MakeMap.Instance.Player))
        MakeMap.Instance.TradePanel.SetActive(true);
        MakeMap.Instance.PanelM.SetText(Person.Shipyard, "자원을 교환하시겠습니까?", "네", IntoTradePanel, true);
  }
  public void Cancel()
  {

  }
    private void Update()
    {
        if ((MakeMap.Instance.SelectMap.HavPlayer.MapInfo.State & PlanetState.HavQuest) == 0 && once == false)
        {
            StartCoroutine(MakeMap.Instance.SetEvent(Person.Shop, "자원을 교환하시겠습니까?", "네", IntoTradePanel, true));
            once = true;

        }
    }
}
