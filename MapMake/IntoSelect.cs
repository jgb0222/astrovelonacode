using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class IntoSelect : MonoBehaviour, IPointerClickHandler
{

    private void Start()
    {

    }
    public void OnPointerClick(PointerEventData eventData)
    {
        if (!MakeMap.Instance.Selected && !MakeMap.Instance.SelectMap.isSelect)
        {

                MakeMap.Instance.SelectMap.IntoSelect();
            
            
        }
    }
}
