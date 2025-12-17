using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SetToastAlarm : MonoBehaviour
{
    CirculerList<Animator> Anilist = new CirculerList<Animator>();
    // Start is called before the first frame update
    void Start()
    {
        foreach (Transform tr in transform)
        {
            Anilist.AddList( tr.GetComponent<Animator>());
        }
    }

    public void ToastON(string str)
    {

        Anilist.Value.SetTrigger("event");
        Anilist.Value.transform.GetChild(0).GetChild(0).GetComponent<TMP_Text>().text = "중요 메세지가 수신되었습니다.\r\n대상 : " + str;
        Anilist = Anilist.Next;
        
    }
}
