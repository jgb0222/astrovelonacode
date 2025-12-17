using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MESaveShipEvent : MonoBehaviour
{
    public GameObject NPC;
    public MEEnemyControllor Enemy;
    private void OnEnable()
    {
        StartCoroutine(MakeMap.Instance.SetEvent((Person.Ship,
                    "구조를 요청한다. 해적들에게 습격받고 있다.",
                    "돕는다", Help
                    ,
                    "돕지 않는다", NoHelp
                    ,
                    true
        )));
    }

    private void Help()
    {
        NPC.gameObject.SetActive(true);
        MakeMap.Instance.SelectMap.HelpEvent();
        MakeMap.Instance.PanelM.SetText(Person.Pirate, "지원군이다 먼저 공격해", "전투를 시작한다.",() =>
        {
            
            
            Enemy.End = EndQuest;
            Enemy.gameObject.SetActive(true);
        }, false);
        
    }
    private void EndQuest()
    {
        MakeMap.Instance.PanelM.SetText(Person.Pirate, "피해가 심각하다 어서 후퇴해");
        MakeMap.Instance.PanelM.SetText(Person.Ship, string.Format("구해주셔서 감사합니다. 여기 보상입니다."), "보상 받기", EndME, true);
    }
    public Transform tr;
    public void EndME()
    {
        tr.GetComponent<MESaveShipEvent>().NPC.SetActive(false);
        tr.gameObject.SetActive(false);
        tr.parent.gameObject.SetActive(false);
    }
    private void NoHelp()
    {

        MakeMap.Instance.SelectMap.MoveEvent();
        transform.parent.gameObject.SetActive(false);

    }
}
