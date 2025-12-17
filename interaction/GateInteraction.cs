using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GateInteraction : MonoBehaviour
{
    bool once = false;
    private void OnEnable()
    {

        once = false;
    }
    public void intoGate()
    {
        GameObject gm = null;
        foreach (Star st in MakeMap.Instance.SelectMap.ListStar)
        {
            if (st.Index != MakeMap.Instance.SelectMap.HavPlayer.Index && (st.MapInfo.State & PlanetState.HavGate) != 0)
            { 
                gm = st.MapInfo.Planet;
            }
        }
        MakeMap.Instance.SelectMap.MoveGate(gm.transform.Find("Planet").gameObject);
    }
    private void Update()
    {
        if ((MakeMap.Instance.SelectMap.HavPlayer.MapInfo.State & PlanetState.HavQuest) == 0 && once == false)
        {
            Debug.Log("게이트 입장");
            StartCoroutine(MakeMap.Instance.SetEvent(Person.Com, "게이트를 발견했습니다. 입장하시겠습니까?", "네", intoGate, true));
            once = true;

        }
    }
}
