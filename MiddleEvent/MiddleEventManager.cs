using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MiddleEventManager : MonoBehaviour
{
    private void OnEnable()
    {
        int child = Random.Range(0, transform.childCount);
        transform.GetChild(child).gameObject.SetActive(true);
    }
}
