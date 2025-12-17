using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class IntoCommuni : MonoBehaviour, IPointerClickHandler
{
    public  Image img;
    // Start is called before the first frame update
    public void OnPointerClick(PointerEventData eventData)
    {
        if (!MakeMap.Instance.Selected || transform.parent.tag == "toast")
        {
            MakeMap.Instance.CamManager.CamOn(MakeMap.Instance.CamManager.Ccam);
            img.raycastTarget = false;
            MakeMap.Instance.Selected = true;
        }
       
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            img.raycastTarget = true;
        }
    }
}
