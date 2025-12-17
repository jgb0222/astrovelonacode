using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class StarInfo : MonoBehaviour,IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    public int Index;
    public bool CanMove = false;
    public Image HavQuest;
    public Image QuestEndPoint;
    public Image HavStructure;
    public Sprite Quest;
    public Sprite QuestEnd;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (!MakeMap.Instance.SelectMap.isMoving && CanMove && MakeMap.Instance.SelectMap.isSelect)
        {
            MakeMap.Instance.SelectMap.MovePosition(gameObject);
            foreach (CommunicationManager com in MakeMap.Instance.communicationManagers)
            { 
                com.ButtonRemove();
            }
            MakeMap.Instance.communicationManagers.Clear();
        }
        else
        {
            if (!MakeMap.Instance.Selected && !MakeMap.Instance.SelectMap.isSelect)
            {
                MakeMap.Instance.SelectMap.IntoSelect();

            }
        }
    }

    public void SetIcon(PlanetState st, bool on)
    {
        if ((int)(st & PlanetState.HavQuest) == (int)PlanetState.HavQuest)
        {
            HavQuest.gameObject.SetActive(on);

           HavQuest.sprite = Quest;

        }
        else
        {
            HavQuest.gameObject.SetActive(false);
        }
        if ((int)(st & PlanetState.QuestPos) == (int)PlanetState.QuestPos)
        {
            QuestEndPoint.gameObject.SetActive(true);

        }
        else
        {
            QuestEndPoint.gameObject.SetActive(false);
        }
        foreach (PlanetState sts in System.Enum.GetValues(typeof(PlanetState)))
        {
            if (sts == PlanetState.None || sts == PlanetState.HavQuest || sts == PlanetState.QuestPos)
            {
                continue;
            }
            if ((st & sts) != 0)
            {
                StationIconSet(sts,on);
            }
        }

    }
    private void StationIconSet(PlanetState st,bool on)
    {
        switch (st)
        {
            case PlanetState.HavGate:
                HavStructure.gameObject.SetActive(on);
                HavStructure.sprite = MakeMap.Instance.IconList["Gate"];
                break;
            case PlanetState.HavStartPoint:
                HavStructure.gameObject.SetActive(on);
                HavStructure.sprite = MakeMap.Instance.IconList["Startpoint"];
                break;
            case PlanetState.HavShipyard:
                HavStructure.gameObject.SetActive(on);
                HavStructure.sprite = MakeMap.Instance.IconList["ShipYard"];
                break;
            case PlanetState.HavTradeShop:
                HavStructure.gameObject.SetActive(on);
                HavStructure.sprite = MakeMap.Instance.IconList["TradeShop"];
                break;
            case PlanetState.HavBoss:
                HavStructure.gameObject.SetActive(on);
                HavStructure.sprite = MakeMap.Instance.IconList["Boss"];
                break;
            default:
                HavStructure.gameObject.SetActive(false);
                break;
        }
    }
    public void OnPointerEnter(PointerEventData eventData)
    { 
        
    }
    public void OnPointerExit(PointerEventData eventData)
    { 
    
    }
}
