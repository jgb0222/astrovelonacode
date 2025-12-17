using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Delivery : QuestTemp
{
    bool Queston = false;
    public Delivery(Delivery copy): base(copy)
    {
        Type = QuestType.Delevery;
    }
    public Delivery() : base()
    {
        Type = QuestType.Delevery;
    }
    // Start is called before the first frame update
    public override void QuestStart()
    {
        reward = new Reward();
        if (!Queston)
        {
            MakeMap.Instance.StartEventC((Person.Ship, "함선이 고장나서 말입니다. 이 물건좀 날라주실 수 있으신가요?",
        "네",
        SetPath,
        "아니요",
        QuestEnd,
        true));
            SetReward();
            List<int> num = new List<int>();    
            for (int i = 0; i < MakeMap.Instance.SelectMap.CountofStar; i++)
            {
                num.Add(i);
            }
            List<int> PathList = num.Where(x => x != FindWithType(PlanetState.QuestPos)).ToList();
            do
            {
                path = PathList[ Random.Range(0, PathList.Count)];
                Debug.Log("도착 경로 : " + path);

            }
            while (path == MakeMap.Instance.SelectMap.PlayerPos);
        }
        else
        {
            MakeMap.Instance.StartEventC(Person.Ship, "완료하셨습니까?",
        "죄송하지만 못할 것 같습니다.",
        QuestEnd,
        true);
        }
        
    }
    private int FindWithType(PlanetState a)
    {
        MakeSelectMap m = MakeMap.Instance.SelectMap;

        foreach (Star s in m.ListStar)
        {
            if ((s.MapInfo.State & a) != 0)
            {
                return s.Index;
            }
        }
        return -1;
    }
    public Item FindItems(string str)
    {
        foreach (var item in MakeMap.Instance.Items)
        {
            if(item.ore_name == str)
                return item;
        }
        return null;
    }
    private void SetReward()
    {
        reward.RewardList.Clear();
        int num = Random.Range(0, 4);
        switch (num)
        { 
            case 0:
                reward.AddNums(FindItems("티타늄"), Random.Range(7, 15));
                break;
            case 1:
                reward.AddNums(FindItems("구리"), Random.Range(5, 10));
                break;
            case 2:
                reward.AddNums(FindItems("철"), Random.Range(10, 18));
                break;
            case 3:
                reward.AddNums(FindItems("우라늄"), Random.Range(3, 6));
                break;
        }
    }
    public void SetPath()
    {
        Queston = true;
        Accept();
        MakeMap.Instance.PanelM.SetText(Person.Ship, "감사합니다. 도착 장소는 지도에 표시해드리겠습니다.");
    }
    public override void QuestEnd()
    {
        Queston = false;
        Decline();

        MakeMap.Instance.PanelM.SetText(Person.Ship, "다른 배를 찾아봐야겠군요");
    }
    public override void GetReward()
    {
        Queston = false;
        MakeMap.Instance.PanelM.SetText(Person.Ship, "감사합니다. 여기 보상입니다.");
        foreach ((Item, int) a in reward.RewardList)
        {
            MakeMap.Instance.PanelM.SetText(Person.Com, $"{a.Item1.ore_name} {a.Item2}개 획득");
            //여기에 아이템 추가
            InventoryMain.instance.AcquireItem(a.Item1,a.Item2);
        }
        
        
    }

}
