using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoostOFF : MonoBehaviour
{
    private void OnEnable()
    {
        if (MakeMap.Instance != null)
        {
            MakeMap.Instance.SelectMap.BoostOn = false;
            MakeMap.Instance.SelectMap.Movingdistance = MakeMap.Instance.SelectMap.Repairdistance;
        }
       
    }
}
