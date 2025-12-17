using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Schema;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class TradeShopManager : MonoBehaviour
{
    public float Ironvalue;
    public float Titanumvalue;
    public float Coppervalue;
    public float Uranumvalue;
    public float Diamondvalue;
    public float BluePrintvalue;
    public GameObject Canvas;
    public TMP_Text LeftTurn;

    public List<TradeShopTile> Tile = new List<TradeShopTile> ();

    private int ResetTurn = 0;

    public Dictionary<string, float> Tradevalue = new Dictionary<string, float>();

    public InvenControllor invensss;

    public void OffCanvas()
    { 
        Canvas.SetActive (false);
    }

    // Start is called before the first frame update
    void Start()
    {
        Tradevalue.Add("철", Ironvalue);
        Tradevalue.Add("티타늄", Titanumvalue);
        Tradevalue.Add("구리", Coppervalue);
        Tradevalue.Add("우라늄", Uranumvalue);
        Tradevalue.Add("다이아", Diamondvalue);
        Tradevalue.Add("업그레이드 아이템", BluePrintvalue);
        
    }

    // Update is called once per frame
    void Update()
    {
        if(ResetTurn - MakeMap.Instance.SelectMap.TurnFlow  <= 0)
        {
            ResetTurn = MakeMap.Instance.SelectMap.TurnFlow+3;
            ResettradeOption();

        }
        LeftTurn.text = "변경까지 남은 시간 : "+ (ResetTurn - MakeMap.Instance.SelectMap.TurnFlow).ToString();
    }
    private void ResettradeOption()
    {
        
        List<int> arrayType = new List<int>();
        bool once = false;
        for (int i = 0; i < 3; i++)
        {
            int total;
            do
            {
                total = MakeNum();
                if (!once  && i != 0)
                { 
                    total = arrayType[i-1];
                    once = true;
                }
            }
            while (arrayType.Contains(total));
            arrayType.Add(total);
            SetIcon(i, total);
        }
        invensss.UpdateInven();
        List<int> arrays = arrayType.ToList();
        for (int j = 0; j < 3; j++)
        {
            if (InventoryMain.instance.GetItemCount(MakeMap.Instance.FindItems(ChangeNum(arrays[j] / 10))) < int.Parse(Tile[j].Firstcount.text))
            {
                Tile[j].Change.interactable = false;
            }
            else
            {
                Tile[j].Change.interactable = true;
            }
        }
        for (int i = 0; i < 3; i++)
        {
            Tile[i].Change.onClick.AddListener(() =>
            {
                List<int> arrays = arrayType.ToList();
                for (int j = 0; j < 3; j++)
                {
                    if (InventoryMain.instance.GetItemCount(MakeMap.Instance.FindItems(ChangeNum(arrays[j] / 10))) < int.Parse(Tile[j].Firstcount.text))
                    {
                        Tile[j].Change.interactable = false;
                    }
                    else
                    {
                        Tile[j].Change.interactable = true;
                    }
                }
            }
            
            );
        }
    }

    private void SetIcon(int value, int total)
    {
        Tile[value].Change.onClick.RemoveAllListeners();
        Tile[value].first.sprite = MakeMap.Instance.FindItems(ChangeNum(total/10)).Image;

        Tile[value].second.sprite = MakeMap.Instance.FindItems(ChangeNum(total % 10)).Image;
        int Index = Random.Range(1, 4);

        if (Tradevalue[ChangeNum(total / 10)] > Tradevalue[ChangeNum(total % 10)])
        {
            Tile[value].Firstcount.text = Index.ToString();
            Tile[value].Secondcount.text = Mathf.FloorToInt(Index * Tradevalue[ChangeNum(total / 10)] / Tradevalue[ChangeNum(total % 10)] * 0.8f).ToString();
        }
        else 
        {
            Tile[value].Firstcount.text = Mathf.FloorToInt(Index * Tradevalue[ChangeNum(total % 10)] / Tradevalue[ChangeNum(total / 10)] * 1.2f).ToString();
            Tile[value].Secondcount.text = Index.ToString();
        }
        ButtonRun n = new ButtonRun(ChangeNum(total / 10), ChangeNum(total % 10), int.Parse(Tile[value].Firstcount.text), int.Parse(Tile[value].Secondcount.text));
        if (InventoryMain.instance.GetItemCount(MakeMap.Instance.FindItems(ChangeNum(total / 10))) < Tradevalue[ChangeNum(total / 10)])
        {
            Tile[value].Change.interactable = false;
        }
        else
        {
            Tile[value].Change.interactable = true;
        }
        Tile[value].Change.onClick.AddListener(n.Run);
        Tile[value].Change.onClick.AddListener(() =>
        {
            invensss.UpdateInven();
            




            
        });
    }
    void UpDateButton() 
    { 
        
    }


    class ButtonRun
    {
        string first;
        string second;
        int firstnum;
        int secondnum;
        public ButtonRun(string f, string s , int fn, int sn)
        { 
            first = f;
            second = s;
            firstnum = fn;
            secondnum = sn;
        }
        public void Run()
        {
            //아이템 추가 및 제거
            InventoryMain.instance.UpdateCount(MakeMap.Instance.FindItems(first), -firstnum);
            InventoryMain.instance.AcquireItem(MakeMap.Instance.FindItems(second), secondnum);
        }
    }

    private int MakeNum()
    {
        int[] copy = { 0, 0, 0, 0, 0, 0 };
        int first = Random.Range(0, copy.Count())+1;
        copy[first-1] = -1;
        int second = 0;
        do
        {
            second = Random.Range(0, copy.Count())+1;

        }
        while (copy[second-1] < 0);
        return first * 10 + second;
    }
    private string ChangeNum(int num)
    {
        switch (num)
        {
            case 1:
                return "철";
            case 2:
                return "티타늄";
            case 3:
                return "구리";
            case 4:
                return "우라늄";
            case 5:
                return "다이아";
            case 6:
                return "업그레이드 아이템";
        }
        return "";
    }

}
