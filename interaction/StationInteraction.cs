using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StationInteraction : MonoBehaviour
{
    // Start is called before the first frame update
    bool once = true;
    private void OnEnable()
    {
        once = false;
    }
    public void IntoShipYard()
    {
        MakeMap.Instance.PanelM.SetText(Person.Shipyard, "조선소입니다.\n 서비스를 제공받으시겠습니까?", "네", IntoShipYard, true);
    }
    public void Cancel()
    { 
        
    }

    // Update is called once per frame
    void Update()
    {
        if ((MakeMap.Instance.SelectMap.HavPlayer.MapInfo.State & PlanetState.HavQuest) == 0 && once == false)
        {
            StartCoroutine(MakeMap.Instance.SetEvent(Person.Shipyard, "조선소입니다.\n 서비스를 제공받으시겠습니까?", "네", IntoShipYard, true));
            once = true;
        }
    }
}
