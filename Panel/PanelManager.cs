using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class PanelManager : MonoBehaviour
{
    // Start is called before the first frame update
    public CommunicationManager Communication;
    public CirculerList<CommunicationManager> CommunicationList = new CirculerList<CommunicationManager>();
    public CirculerList<CommunicationManager> CommunicationPos = new CirculerList<CommunicationManager>();
    public CirculerList<CommunicationManager> CommunicationLastPos = new CirculerList<CommunicationManager>();
    public int savevalue
    {
        set {
            MakeList(value);
        }
    }
    void Start()
    {
        savevalue = 30;
    }
    private void MakeList(int num)
    {

        if (CommunicationList.Value == null)
        {
            for (int i = 0; i < num; i++)
            {
                GameObject temp = Instantiate(Communication.gameObject, transform);
                temp.gameObject.SetActive(false);
                CommunicationList.AddList(temp.GetComponent<CommunicationManager>());
            }
        }
        else 
        {
            int num2 = CommunicationList.CountAll();
            if (num2 < num)
            {
                for (int i = num2; i < num; i++)
                {
                    GameObject temp = Instantiate(Communication.gameObject, transform);
                    CommunicationList.AddList(temp.GetComponent<CommunicationManager>());
                }
            }
            else if (num2 > num)
            {
                for (int i = num; i < num2; i++)
                {
                    Destroy( CommunicationList.RemoveList().gameObject);
                }
            }
        }
        CommunicationPos = CommunicationList;
    }
    public void SetText()
    {
        CommunicationPos.Value.gameObject.SetActive(true);
        CommunicationPos.Value.transform.SetAsLastSibling();
        CommunicationLastPos = CommunicationPos;
        CommunicationPos = CommunicationPos.Next;
    }
    public void SetText(Person P, string text,bool popup = false)
    {


        CommunicationPos.Value.Maketext(P, text, popup);
        SetText();

    }
    public void SetText(Person P, string text, string ac1t,UnityAction ac1, string ac2t, UnityAction ac2, bool popup)
    {


        CommunicationPos.Value.Maketext(P, text, ac1t, ac1, ac2t, ac2, popup);
        SetText();
    }    
    public void SetText((Person, string, string, UnityAction, string, UnityAction, bool) frame)
    {


        CommunicationPos.Value.Maketext(frame.Item1, frame.Item2, frame.Item3, frame.Item4, frame.Item5, frame.Item6, frame.Item7);
        SetText();
    }
    public void SetText(Person P, string info, string B, UnityAction A, bool b)
    {


        CommunicationPos.Value.Maketext(P, info, B, A, b);
        SetText();
    }
    public void SetText(Person P, string info, string B, UnityAction A,Sprite spr, bool b)
    {


        CommunicationPos.Value.Maketext(P, info, B, A, spr,b);
        SetText();
    }
    public void SetText(Person P, string info,  Sprite spr, bool b)
    {


        CommunicationPos.Value.Maketext(P, info,spr, b);
        SetText();
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
