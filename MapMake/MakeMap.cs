using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
public class MakeMap : MonoBehaviour 
{
    #region 싱글턴
    private static MakeMap instance = null;

    public List<CommunicationManager> communicationManagers = new List<CommunicationManager>();
    void Awake()
    {
        if (null == instance)
        {
            //이 클래스 인스턴스가 탄생했을 때 전역변수 instance에 게임매니저 인스턴스가 담겨있지 않다면, 자신을 넣어준다.
            instance = this;

            //씬 전환이 되더라도 파괴되지 않게 한다.
            //gameObject만으로도 이 스크립트가 컴포넌트로서 붙어있는 Hierarchy상의 게임오브젝트라는 뜻이지만, 
            //나는 헷갈림 방지를 위해 this를 붙여주기도 한다.
            DontDestroyOnLoad(this.gameObject);
        }
        else
        {
            //만약 씬 이동이 되었는데 그 씬에도 Hierarchy에 GameMgr이 존재할 수도 있다.
            //그럴 경우엔 이전 씬에서 사용하던 인스턴스를 계속 사용해주는 경우가 많은 것 같다.
            //그래서 이미 전역변수인 instance에 인스턴스가 존재한다면 자신(새로운 씬의 GameMgr)을 삭제해준다.
            Destroy(this.gameObject);
        }
    }

    //게임 매니저 인스턴스에 접근할 수 있는 프로퍼티. static이므로 다른 클래스에서 맘껏 호출할 수 있다.
    public static MakeMap Instance
    {
        get
        {
            if (null == instance)
            {
                return null;
            }
            return instance;
        }
    }
    #endregion
    public Warping warp;

    
    public CameraManager CamManager;
    public MakeSelectMap SelectMap;
    private bool sel;
    public bool Selected;


    public SetToastAlarm toast;
   
    public PanelManager PanelM;

    public List<IconInfo> Icon;

    public List<Item> Items = new List<Item>();

    public Dictionary<string, Sprite> IconList = new Dictionary<string, Sprite>();

    public GameObject TradePanel;

    public MEEnemyControllor Enemy;

    public GameObject Player;
    public Transform PlayerPos;

    public Image CPanelCover;

    public BoostToggle BToggle;

    private Player pl;

    public GameObject FightPanel;

    public bool Turretcon = false;
    public void Start()
    {
        pl = FindObjectOfType<Player>();
    }
    public void setdic()
    {
        foreach (IconInfo ic in Icon)
        {
            IconList.Add(ic.IconName, ic.IconSprite);
        }
    }

    public void StartEventC((Person, string, string, UnityAction, string, UnityAction, bool) frame)
    {
        StartCoroutine(SetEvent(frame));
    }
    public void StartEventC(Person P, string T, string N, UnityAction A, bool B)
    {
        StartCoroutine(SetEvent(P, T, N, A, B));
    }

    public IEnumerator SetEvent((Person,string,string,UnityAction,string, UnityAction, bool) frame)
    {
        Debug.Log("work");
        PanelM.SetText(Person.Com, "수신중...");
        yield return new WaitForSeconds(0.7f);
        PanelM.SetText(Person.Com, "신호가 수신되었습니다.");
        yield return new WaitForSeconds(0.1f);
        PanelM.SetText(frame);
        yield return null;
    }

    public IEnumerator SetEvent(Person P, string T, string N, UnityAction A, bool B)
    {
        PanelM.SetText(Person.Com, "수신중...");
        yield return new WaitForSeconds(0.7f);
        PanelM.SetText(Person.Com, "신호가 수신되었습니다.");
        yield return new WaitForSeconds(0.1f);
        PanelM.SetText(P,T,N,A, B);
        yield return null;
    }
    public IEnumerator SetEvent(Person P, string T, string N, UnityAction A,Sprite spr, bool B)
    {
        PanelM.SetText(Person.Com, "수신중...");
        yield return new WaitForSeconds(0.7f);
        PanelM.SetText(Person.Com, "신호가 수신되었습니다.");
        yield return new WaitForSeconds(0.1f);
        PanelM.SetText(P, T, N, A, spr,B);
        yield return null;
    }
    public Item FindItems(string str)
    {
        foreach (var item in MakeMap.Instance.Items)
        {
            if (item.ore_name == str)
                return item;
        }
        return null;
    }



    public void SetBoost()
    {

        int u1 = Random.Range(1, 2);
        //int u1 = 30;
        int u2 = InventoryMain.instance.GetItemCount(FindItems("우라늄")) - u1;
        if (u2 > 0)
        {
            PanelM.SetText(Person.Com, string.Format(" 우라늄 {0}개 소모", u1), false);
            InventoryMain.instance.UpdateCount(FindItems("우라늄"), -u1);

        }
        else
        {
            PanelM.SetText(Person.Com, "우라늄 부족으로 부스트 종료", false);
            MakeMap.instance.BToggle.BoostChange = false;
            MakeMap.instance.SelectMap.BoostOn = false;
        }
    }


   

    protected void Update()
    {
        if (pl.currentState is Fight)
        {
            FightPanel.SetActive(true);
        }
        else
        {
            FightPanel.SetActive(false);
        }
    }
}
