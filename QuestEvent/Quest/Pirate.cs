using BehaviorDesigner.Runtime.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Events;

public class Pirate : QuestTemp
{
    Reward re;
    public Pirate(Pirate copy) : base(copy)
    {
        Type = QuestType.Pirate;
    }
    public Pirate() : base()
    {
        Type = QuestType.Pirate;
    }
    public override void QuestStart()
    {
        MakeMap.Instance.SelectMap.isSelect = true;
        MakeMap.Instance.SelectMap.CantMove = true;
        MakeMap.Instance.CamManager.CamOn(MakeMap.Instance.CamManager.Acam);
        MakeMap.Instance.Selected = false;
        MakeMap.Instance.CPanelCover.raycastTarget = true;
        reward = new Reward();
        re = SetPay();
            MakeMap.Instance.StartEventC((Person.Pirate, "이구역은 우리가 접수했다 지나가려면 자원을 바쳐라",
        "맞서 싸운다",
        Fight,
        $"자원을 지불한다.({re.RewardList[0].Item1.ore_name} {re.RewardList[0].Item2}개 지불)",
         RemoveItem,
        true));
        
    }

    private void Fight()
    { 
        
        MakeMap.Instance.Enemy.End = GetReward;
        MakeMap.Instance.Enemy.gameObject.SetActive(true);
    }
    private void SetReward()
    {
        reward.RewardList.Clear();
        int num = Random.Range(0, 4);
        switch (num)
        {
            case 0:
                reward.AddNums(MakeMap.Instance.FindItems("티타늄"), Random.Range(7, 15));
                break;
            case 1:
                reward.AddNums(MakeMap.Instance.FindItems("구리"), Random.Range(5, 10));
                break;
            case 2:
                reward.AddNums(MakeMap.Instance.FindItems("철"), Random.Range(10, 18));
                break;
            case 3:
                reward.AddNums(MakeMap.Instance.FindItems("우라늄"), Random.Range(3, 6));
                break;
        }
    }
    private Reward SetPay()
    {
        Reward rew = new Reward();
        int num = Random.Range(0, 5);
        switch (num)
        {
            case 0:
                rew.AddNums(MakeMap.Instance.FindItems("티타늄"), Random.Range(7, 15));
                break;
            case 1:
                rew.AddNums(MakeMap.Instance.FindItems("구리"), Random.Range(5, 10));
                break;
            case 2:
                rew.AddNums(MakeMap.Instance.FindItems("철"), Random.Range(10, 18));
                break;
            case 3:
                rew.AddNums(MakeMap.Instance.FindItems("우라늄"), Random.Range(3, 6));
                break;
            case 4:
                rew.AddNums(MakeMap.Instance.FindItems("다이아"), Random.Range(1, 2));
                break;
        }
        return rew;
    }

    public void RemoveItem()
    {
        if (InventoryMain.instance.GetItemCount(re.RewardList[0].Item1) < re.RewardList[0].Item2)
        {
            MakeMap.Instance.PanelM.SetText(Person.Com, "자원이 부족합니다.", false);
            MakeMap.Instance.PanelM.SetText(Person.Pirate, "분명 더 있을 것이다 공격해", "전투 시작", Fight, false);
        }
        else
        {
            InventoryMain.instance.UpdateCount(re.RewardList[0].Item1, -re.RewardList[0].Item2);
            MakeMap.Instance.PanelM.SetText(Person.Pirate, "이제 지나가도 좋다.",false);
            MakeMap.Instance.SelectMap.isSelect = false;
            MakeMap.Instance.SelectMap.CantMove = false;
        }
    }
    public override void QuestEnd()
    {
       
    }
    public Person ReturnPserson()
    {
        PlanetState st = MakeMap.Instance.SelectMap.HavPlayer.MapInfo.State;
        if ((st & PlanetState.HavShipyard) != 0)
        {
            return Person.Shipyard;
        }
        else if ((st & PlanetState.HavTradeShop) != 0)
        {
            return Person.Shop;
        }
        else
        {
            return Person.Struct;
        }
    }
    public override void GetReward()
    {
        SetReward();
        MakeMap.Instance.PanelM.SetText(ReturnPserson(), "구해주셔서 감사합니다. 여기 보상입니다.", true);
        foreach ((Item, int) a in reward.RewardList)
        {
            MakeMap.Instance.PanelM.SetText(Person.Com, $"{a.Item1.ore_name} {a.Item2}개 획득");
            //여기에 아이템 추가
            InventoryMain.instance.AcquireItem(a.Item1, a.Item2);
        }
        MakeMap.Instance.SelectMap.isSelect = false;
        MakeMap.Instance.SelectMap.CantMove = false;
        Decline();
    }
}