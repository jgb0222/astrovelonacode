using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoostOn : MonoBehaviour
{
    private void OnEnable()
    {
        MakeMap.Instance.SelectMap.BoostOn = true;
        MakeMap.Instance.SelectMap.Movingdistance = MakeMap.Instance.SelectMap.Repairdistance;
    }
}
