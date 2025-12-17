using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public enum Person
{ 
    Com,
    Shipyard,
    Pirate,
    Ship,
    Shop,
    Struct,
    None
}

public class CommunicationManager : MonoBehaviour
{
    // Start is called before the first frame update
    public Person per = Person.None;
    public TMP_Text Name;
    public TMP_Text Detail;
    public Button Y;
    public Button N;
    public Image Img;
    public void Maketext(Person p, string D, bool Popup = false)
    {
        Name.text = MakeName(p);
        if (Popup)
        {
            MakeMap.Instance.toast.ToastON(Name.text);
        }
        Detail.text = D;
        Y.gameObject.SetActive(false);
        N.gameObject.SetActive(false);
        Img.transform.parent.gameObject.SetActive(false);



    }
    public void Maketext(Person p, string D, string ystring, UnityAction Yac, bool Popup = false)
    {

        Y.onClick.RemoveAllListeners();

        Maketext(p, D, Popup);
        Y.gameObject.SetActive(true);

        Y.onClick.AddListener(Yac);

        Y.onClick.AddListener(() => {
            Y.gameObject.SetActive(false);
            N.gameObject.SetActive(false);
        });
       
        Y.transform.GetChild(0).GetComponent<TMP_Text>().text = ystring;

        MakeMap.Instance.SelectMap.commu.Add(this);

    }
    public void Maketext(Person p, string D, string ystring, UnityAction Yac, string nstring, UnityAction Nac, bool Popup = false)
    {

        N.onClick.RemoveAllListeners();
        Maketext(p, D, ystring, Yac, Popup);
       
        N.gameObject.SetActive(true);
       
        N.onClick.AddListener(Nac);
        
        N.onClick.AddListener(() => { N.gameObject.SetActive(false);
            Y.gameObject.SetActive(false);
        });
        
        N.transform.GetChild(0).GetComponent<TMP_Text>().text = nstring;


    }
    public void Maketext(Person p, string D, string ystring, UnityAction Yac, string nstring, UnityAction Nac, Sprite Image, bool Popup = false)
    {
        Maketext(p, D, ystring, Yac, nstring, Nac, Popup);
        Img.transform.parent.gameObject.SetActive(true);
        Img.sprite = Image;

    }
    public void Maketext(Person p, string D,Sprite Image, bool Popup = false)
    {
        Maketext(p, D, Popup);
        Img.transform.parent.gameObject.SetActive(true);
        Img.sprite = Image;

    }
    public void Maketext(Person p, string D,string Y,UnityAction YA,  Sprite Image, bool Popup = false)
    {
        Maketext(p, D,Y,YA, Popup);
        Img.transform.parent.gameObject.SetActive(true);
        Img.sprite = Image;

    }
    public void ButtonRemove()
    {
        Y.onClick.RemoveAllListeners();
        N.onClick.RemoveAllListeners();
    }
    private string MakeName(Person p)
    {
        switch (p)
        {
            case Person.Com:
                return "시스템";
            case Person.Shipyard:
                return "조선소";
            case Person.Pirate:
                return "해적";
            case Person.Ship:
                return "화물선";
            case Person.Shop:
                return "상점";
            case Person.Struct:
                return "우주정거장";
            default:
                return " ";
                
        }
    }
}
