using System.Collections;
using System.Collections.Generic;
using System.Linq;

using UnityEngine;
using UnityEngine.UI;


public enum QuestType
{ 
    Delevery,
    Find,
    Pirate,
    None
}

public enum PlanetState
{
    None = 0,
    HavShipyard = 2,
    HavQuest = 4,
    HavStartPoint = 8,
    HavTradeShop = 16,
    HavGate = 32,
    HavBoss = 64,
    QuestPos = 128,

}
public class Star
{
    public Star(Vector3 p)
    {
        Pos = p;
    }
    public Vector3 Pos;
    public List<Star> Connected = new List<Star>();
    public int Index;
    public List<LineRenderer> Lines = new List<LineRenderer>();
    public ActivateMapInfo MapInfo = new ActivateMapInfo();


}

public class MakeSelectMap : MonoBehaviour
{

    Color32[] ColorList = { Color.red, Color.green, Color.white, Color.cyan, new Color32(255, 127, 0, 255), Color.yellow, new Color32(255, 192,203, 255) };

    public List<PlanetInfo> StarInfos = new List<PlanetInfo>();
    public List<ActivateMap> MapobjectList = new List<ActivateMap>();
    public Dictionary<PlanetState, ActivateMap> MaptypeObjects = new Dictionary<PlanetState, ActivateMap>();
    public GameObject StarPrefab;
    public GameObject LineRenderer;
    public GameObject MapOBJ;
    public GameObject PlayerCHprefab;
    protected GameObject PlayerCH;
    private float MaxHeight;
    private float MaxWidth;
    public int CountofStar;
    public GameObject LineParent;
    protected Star[,] Stars;
    protected int MoveIndex;
    public float Movingdistance = 0;
    public float Movedistance = 0;
    public float Eventdistance;
    public float EventdistanceBackup;
    public float Repairdistance;
    public bool Event = false;
    public bool isSelect = false;
    private List<QuestSet> Elist = new List<QuestSet>();
    public List<CommunicationManager> commu = new List<CommunicationManager>();
    public bool CantMove = false;

    public List<GameObject> MapPoint = new List<GameObject>();



    public Vector3 endpos = new Vector3();
    public Vector3 mmovepos = new Vector3();
    public Vector3 movepos = new Vector3();
    public float PlayerSpeed = 0.3f;
    public float PlayerspeedBackup = 0.3f;
    public bool isMoving = false;
    int a = 0;
    public List<Star> ListStar {
        get { return Chang2List(Stars); }
    }
    protected Star HavPlayerPos;
    public int PlayerPos
    {
        get
        {
            return  HavPlayerPos.Index;
        }
    }
    public Star HavPlayer
    {
        get
        {
            return HavPlayerPos;
        }
        set
        { 
            HavPlayerPos = value;
            foreach (QuestSet q in Elist)
            {
                if (q.QuestT == QuestType.Delevery)
                {
                    if (q.StartPos == value.Index)
                    {
                        q.EventFinish();
                    }
                }
            }

        }
    }
    public List<Star> Chang2List(Star[,] Stars)
    {
        List<Star> list = new List<Star>();
        for (int i = 0; i < Stars.GetLength(0); i++)
        {
            for (int j = 0; j < Stars.GetLength(1); j++)
            {
                if (Stars[i, j] == null)
                {
                    continue;
                }
                list.Add(Stars[i, j]);

            }
        }
        return list;
    }
    Rigidbody rigid;
    int countsss = 0;
    private void Start()
    {
        
        MakeMap.Instance.setdic();
        MakePlanetDic();
        for (int i = 0; i < 10000; i++)
        {
            Make(MapOBJ, CountofStar);
            int qq = 0;
            foreach (Star sttt in ListStar)
            {
                if ((sttt.MapInfo.State & PlanetState.HavGate) != 0)
                {
                    qq++;
                    Debug.Log("게이트 생성 확인"+ qq);
                   
                }
                
            }
            if (qq < 2)
            {
                Debug.LogError("게이트 생성 에러");
                break;
            }
            Debug.Log(a);
            Debug.Log(i);
        }
        SetQuest();
        rigid = PlayerCH.GetComponent<Rigidbody>();

    }

    private void MakePlanetDic()
    {
        foreach (ActivateMap a in MapobjectList)
        {
            
            MaptypeObjects.Add(a.PlanetState, a);
        }
        
    }


    protected Star[,] ShakeStar(Star[,] stars, float rad)
    {
        var waypoints = new Queue<int>(Shuffle(new[] { 1, 2, 3, 4 }));

        for (int i = 0; i < stars.GetLength(0); i++)
        {
            for (int j = 0; j < stars.GetLength(1); j++)
            {
                if (stars[i, j] == null) continue;

                if (waypoints.Count == 0)
                    waypoints = new Queue<int>(Shuffle(new[] { 1, 2, 3, 4 }));

                int direction = waypoints.Dequeue();
                stars[i, j].Pos = Shake( stars[i, j].Pos, rad, direction);
            }
        }
        return stars;
    }
    private Vector3 Shake(Vector3 center, float radius, int num)
    {
        float angle = (Random.Range(0, 0.26f) + (0.25f * num - 1)) * Mathf.PI * 2;
        Vector3 dir = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle));
        return center + dir * Random.Range(radius / 2, radius);
    }
    protected int[] Shuffle(int[] array)
    {
        for (int i = array.Length - 1; i > 0; i--)
        {
            int k = Random.Range(0, i + 1);
            int value = array[k];
            array[k] = array[i];
            array[i] = value;
        }
        return array;
    }
    protected float compareWidthHeight(float w, float h)
    {
        return w < h ? w : h;
    }


    protected bool setenum(PlanetState ps, Star star, int loop)
    {
        switch (ps)
        {
            case PlanetState.None:
                star.MapInfo.Addstate(PlanetState.None);

                break;

            case PlanetState.HavShipyard:
                star.MapInfo.Addstate(PlanetState.HavShipyard);
                break;
            case PlanetState.HavStartPoint:
                star.MapInfo.Addstate(PlanetState.HavStartPoint);
                HavPlayer = star;

                break;
            case PlanetState.HavTradeShop:
                star.MapInfo.Addstate(PlanetState.HavTradeShop);
                break;
            case PlanetState.HavGate:
                
                if (!HavStateIndex(star, PlanetState.HavGate))
                {
                    a++;

                    star.MapInfo.Addstate(PlanetState.HavGate);
                }
                else if(loop < 100)
                {

                    return true;
                }

                break;

            case PlanetState.HavBoss:
                if (!HavStateIndex(star, PlanetState.HavStartPoint))
                {
                    star.MapInfo.Addstate(PlanetState.HavBoss);
                }
                else if (loop < 100)
                {
                    return true;
                }
                break;

            default:
                break;
        }
        return false;
    }
    public Vector3 RotateAroundX(Vector3 point, float angleDeg, Vector3 center)
    {
        float rad = angleDeg * Mathf.Deg2Rad; // 도 → 라디안 변환
        float cos = Mathf.Cos(rad);
        float sin = Mathf.Sin(rad);

        float y = cos * (point.y - center.y) - sin * (point.z - center.z) + center.y;
        float z = sin * (point.y - center.y) + cos * (point.z - center.z) + center.z;
        return new Vector3(point.x, y, z);
    }

    protected Vector3 RotatePointOnPlane(Vector3 point, Vector3 center, Vector3 rotationEuler)
    {
        // 중심을 원점으로 맞추기
        Vector3 dir = point - center;

        // 회전 (Quaternion 활용)
        Quaternion rot = Quaternion.Euler(rotationEuler); // rotationEuler = (x, y, z) 회전 각도
        dir = rot * dir;

        // 다시 중심 좌표로 이동
        return center + dir;
    }

    protected void MakePlayer()
    {
        PlayerCH = Instantiate(PlayerCHprefab, new Vector3( HavPlayer.Pos.x, HavPlayer.Pos.y, HavPlayer.Pos.z), MapOBJ.transform.rotation, MapOBJ.transform);
        
        movepos = new Vector3(HavPlayer.Pos.x,HavPlayer.Pos.y, HavPlayer.Pos.z );
        endpos = movepos;
    }
    protected void SetPos(Star star)
    {
        star.MapInfo.Visited = true;
        star.MapInfo.Planet.transform.Find("Planet").gameObject.SetActive(true);
        star.MapInfo.Planet.transform.Find("Planet").GetComponent<StarInfo>().CanMove = false;
        
        foreach (Star item in star.Connected)
        {
            Transform obj = item.MapInfo.Planet.transform.Find("Planet");
            obj.gameObject.SetActive(true);
            obj.GetComponent<StarInfo>().CanMove = true;
        }
        foreach (LineRenderer item in star.Lines)
        {
            item.gameObject.SetActive(true);
        }

    }
    protected void SetEventPos(Star sstar, Star estar)
    {
        sstar.MapInfo.Planet.transform.Find("Planet").gameObject.SetActive(true);
        sstar.MapInfo.Planet.transform.Find("Planet").GetComponent<StarInfo>().CanMove = true;
        estar.MapInfo.Planet.transform.Find("Planet").gameObject.SetActive(true);
        estar.MapInfo.Planet.transform.Find("Planet").GetComponent<StarInfo>().CanMove = true;
        foreach (LineRenderer item in sstar.Lines)
        {
            foreach (LineRenderer eitem in estar.Lines)
            {
                if (item.gameObject == eitem.gameObject)
                { 
                    eitem.gameObject.SetActive(true);
                    return;
                }
            }
        }

    }
    protected void ReSetPos(Star star)
    {

        star.MapInfo.Planet.transform.Find("Planet").GetComponent<StarInfo>().CanMove = false;
        foreach (Star item in star.Connected)
        {
            Transform obj = item.MapInfo.Planet.transform.Find("Planet");
            if (item.MapInfo.Visited == false)
            {
                obj = item.MapInfo.Planet.transform.Find("Planet");
                obj.gameObject.SetActive(false);
            }

            obj.GetComponent<StarInfo>().CanMove = false;
        }
        foreach (LineRenderer item in star.Lines)
        {
            item.gameObject.SetActive(false);
        }

    }
    public bool HavPlanetIndex(Star st, int index) =>
        st.Connected.Any(item => item.MapInfo.PlanetIndex == index);

    protected bool HavStateIndex(Star st, PlanetState ps) =>
        st.Connected.Any(item => (item.MapInfo.State & ps) != 0);

    protected Star FindByState(PlanetState state) =>
        Stars.Cast<Star>().FirstOrDefault(s => s != null && (s.MapInfo.State & state) != 0);

    protected Star FindIndex(int index) =>
        Stars.Cast<Star>().FirstOrDefault(s => s != null && s.Index == index);

    public void Make(GameObject mpo, int count)
    {
        a = 0;
        CountofStar = count;
        Vector3[] corners = new Vector3[4];
        mpo.GetComponent<RectTransform>().GetWorldCorners(corners);

        // corners[0] = 좌하단, corners[2] = 우상단
        MaxWidth = Vector3.Distance(corners[0], corners[3]); // 좌하단 ↔ 우하단
        MaxHeight = Vector3.Distance(corners[0], corners[1]); // 좌하단 ↔ 좌상단

        
        Stars = MakeStars(MaxHeight, MaxWidth, CountofStar);
        Stars = ShakeStar(Stars,
            compareWidthHeight(
                MaxWidth / (Stars.GetLength(1) * 4),
                MaxHeight / (Stars.GetLength(0) * 4)));
        Stars = PointRotation(Stars);
        Stars = Connect(Stars, compareWidthHeight(
                MaxWidth / (Stars.GetLength(1) + 1),
                MaxHeight / (Stars.GetLength(0) + 1)));
        //거점별 행성 삽입
        Stars = SetPlanetType(Stars);


        //거점별 행동맵 생성
        if (!SetStateType(ListStar))
        {
            Debug.Log("재생성");
            return;
        }



        //Show(Stars);
    }

    protected Star[,] MakeStars(float h, float w, int count)
    {
        float sqrt = Mathf.Sqrt(count);
        int colWidth = Mathf.CeilToInt(sqrt);
        int colHeight = Mathf.RoundToInt(sqrt);
        float cellWidth = w / (colWidth + 1);
        float cellHeight = h / (colHeight + 1);
        Star[,] cell = new Star[colHeight, colWidth];
        Star Last = null;
        int k = 0;
        Vector3 targetPoint = new Vector3(MapOBJ.transform.position.x - MaxWidth / 2f, MapOBJ.transform.position.y - MaxHeight / 2f, MapOBJ.transform.position.z);
        for (int i = 0; i < colHeight; i++)
        {
            if (i % 2 == 0)
            {
                for (int j = 0; j < colWidth; j++)
                {
                    Vector3 starpoint = new Vector3(cellHeight * (i + 1) + targetPoint.x, cellWidth * (j + 1) + targetPoint.y, targetPoint.z);

                    cell[i, j] = new Star(starpoint);
                    cell[i, j].Index = k;
                    k++;
                    if (Last != null)
                    {
                        Last.Connected.Add(cell[i, j]);
                        cell[i, j].Connected.Add(Last);
                    }
                    Last = cell[i, j];
                    if (k >= count)
                    {
                        return cell;
                    }
                }
            }
            else
            {
                for (int j = colWidth - 1; j >= 0; j--)
                {
                    Vector3 starpoint = new Vector3(cellHeight * (i + 1) + targetPoint.x, cellWidth * (j + 1) + targetPoint.y, targetPoint.z);

                    cell[i, j] = new Star(starpoint);
                    cell[i, j].Index = k;
                    k++;

                    if (Last != null)
                    {
                        Last.Connected.Add(cell[i, j]);
                        cell[i, j].Connected.Add(Last);
                    }
                    Last = cell[i, j];
                    if (k >= count)
                    {
                        return cell;
                    }
                }
            }
        }
        return cell;
    }
    protected Star[,] PointRotation(Star[,] Stars)
    {
        for (int i = 0; i < Stars.GetLength(0); i++)
        {

            for (int j = 0; j < Stars.GetLength(1); j++)
            {
                if (Stars[i, j] == null)
                {
                    continue;
                }
                Vector3 starpoint = Stars[i, j].Pos;
                Vector3 localpoint = MapOBJ.transform.InverseTransformPoint(starpoint);
                Vector3 localtemp;

                localtemp = RotatePointOnPlane(starpoint, MapOBJ.transform.position, MapOBJ.transform.rotation.eulerAngles);

               
                Stars[i, j].Pos = localtemp;
            }
        }
        return Stars;
    }
    public void SetPlanet(Star star)
    {
        if (star.MapInfo.MapPosSave == null)
        {
            star.MapInfo.MapPosSave = Shuffle(NumList(MapPoint).ToArray());
        }
        if (star.MapInfo.MapObjectSave.Count > 0)
        {
            foreach (GameObject gm in star.MapInfo.MapObjectSave)
            { 
                gm.SetActive(true);
            }
            return;
        }
        int[] randomList = star.MapInfo.MapPosSave;
        GameObject temp = Instantiate(star.MapInfo.PlanetOBJ, MapPoint[randomList[0]].transform.position, Quaternion.identity, MapPoint[randomList[0]].transform);
        temp.transform.localScale = new Vector3(60 , 60, 60);
        temp.gameObject.SetActive(true);
        star.MapInfo.MapObjectSave.Add(temp);
        MapObjectAdd(star);
    }

    private void MapObjectAdd(Star star)
    {
        int num = 1;
        foreach (PlanetState pls in System.Enum.GetValues(typeof(PlanetState)))
        {
            if (star.MapInfo.State.HasFlag(pls))
            {
                num = AddOBJ(star, pls, num);
            }
        }
    }

    private int AddOBJ(Star star, PlanetState ps, int num)
    {
        int[] randomList = star.MapInfo.MapPosSave;

        foreach (GameObject gm in MaptypeObjects[ps].MapObjectList)
        {

            GameObject temp = Instantiate(gm, MapPoint[randomList[num]].transform.position, Quaternion.identity, MapPoint[randomList[num]].transform);
            temp.gameObject.SetActive(true);
            star.MapInfo.MapObjectSave.Add(temp);
            num++;

        }
        return num;
    }

    public void MapEventObjectRemove()
    {
        HavPlayer.MapInfo.Removestate(PlanetState.HavQuest);
        foreach (GameObject gm in HavPlayer.MapInfo.MapObjectSave)
        {
            if (gm.transform.tag == "Event")
            {
                Destroy(gm);
            }
        }
    }


    private List<int> NumList(List<GameObject> list)
    {
        List<int> result = new List<int>();
        for (int i = 0; i < list.Count; i++)
        {
            result.Add(i);
        }
        return result;

    }
    public void RemovePlanet()
    {
        for (int i = 0; i < MapPoint.Count; i++)
        {

                foreach (GameObject go in HavPlayer.MapInfo.MapObjectSave)
                {
                go.SetActive(false);
                }
                
        }
    }
    public void IntoSelect()
    {

            MakeMap.Instance.CamManager.CamOn(MakeMap.Instance.CamManager.Scam);
            isSelect = true;
            MakeMap.Instance.Selected = true;

    }
    public void IntoActivate()
    {
        MakeMap.Instance.CamManager.CamOn(MakeMap.Instance.CamManager.Acam);
        isSelect = false;
        MakeMap.Instance.Selected = false;
    }
    protected Star[,] Connect(Star[,] Stars, float rad)
    {
        for (int i = 0; i < Stars.GetLength(0); i++)
        {

            for (int j = 0; j < Stars.GetLength(1); j++)
            {
                if (Stars[i, j] == null)
                {
                    continue;
                }
                const int WAYS = 8;
                int[,] WAY = { { -1, 0 }, { 1, 0 }, { 0, -1 }, { 0, 1 }, { -1, 1 }, { -1, -1 }, { 1, -1 }, { 1, 1 } };

                for (int w = 0; w < WAYS; w++)
                {
                    int nx = j + WAY[w, 0], ny = i + WAY[w, 1];
                    if (nx < 0 || nx >= Stars.GetLength(1) || ny < 0 || ny >= Stars.GetLength(0) || Stars[ny, nx] == null) continue;
                    if (Vector3.Distance(Stars[i, j].Pos, Stars[ny, nx].Pos) <= rad && !Stars[i, j].Connected.Contains(Stars[ny, nx]))
                    {
                        Stars[i, j].Connected.Add(Stars[ny, nx]);
                        Stars[ny, nx].Connected.Add(Stars[i, j]);
                    }


                }


            }
        }
        return Stars;
    }
    protected Star[,] SetPlanetType(Star[,] Stars)
    {
        for (int i = 0; i < Stars.GetLength(0); i++)
        {
            for (int j = 0; j < Stars.GetLength(1); j++)
            {
                if (Stars[i, j] == null)
                {
                    continue;
                }
                Star st = Stars[i, j];
                int num = Random.Range(0, StarInfos.Count);
                while (HavPlanetIndex(st, num))
                {
                    num = Random.Range(0, StarInfos.Count);

                }
                st.MapInfo.Planet = StarPrefab;
                st.MapInfo.PlanetOBJ = StarInfos[num].Planet;
                st.MapInfo.PlanetIndex = num;
                st.MapInfo.PlanetSprite = StarInfos[num].PlanetTexture;

            }
        }
        return Stars;
    }

    protected bool SetStateType(List<Star> Liss)
    {
        PlanetState[] state = { PlanetState.HavShipyard, PlanetState.HavStartPoint, PlanetState.HavBoss, PlanetState.HavGate, PlanetState.HavTradeShop, PlanetState.HavGate};
        int[] havestate = new int[CountofStar];
        System.Array.Fill(havestate, -1);
        int snum = 0;
        for (int i = 0; i < CountofStar; i++)
        {

            int num = Random.Range(0, CountofStar);
            while (havestate[num] != -1)
            {
                num = Random.Range(0, CountofStar);

            }
            Star st = Liss[num];
            int number = 0;
            if (snum >= state.Length)
            {
                setenum(PlanetState.None, st, number);
                number++;
                havestate[num] = 1;
                continue;
            }
            while (setenum(state[snum], st,number))
            {
                
                num = Random.Range(0, CountofStar);
                number++;
                while (havestate[num] != -1)
                {
                    num = Random.Range(0, CountofStar);

                }
                
                st = ListStar[num];
            }
            if (number >= 100)
            {
                Debug.Log(a);
                a = 0;
                Debug.Log(state[snum] + " " + number);
                Make(MapOBJ, CountofStar);
                return false;
            }
            havestate[num] = 1;
            snum++;
            
        }
        return true;
    }
    private Vector3 changelocalpos(Vector3 vec, float num)
    {
        Vector3 temp = MapOBJ.transform.InverseTransformPoint(vec);
        temp += new Vector3(0, 0, num);
        return MapOBJ.transform.TransformPoint(temp);
    }
    public void Show(Star[,] Stars)
    {
        for (int i = 0; i < Stars.GetLength(0); i++)
        {
            for (int j = 0; j < Stars.GetLength(1); j++)
            {
                if (Stars[i, j] == null)
                {
                    continue;
                }
                Star stemp = Stars[i, j];
                stemp.MapInfo.Planet = Instantiate(StarPrefab, stemp.Pos, MapOBJ.transform.rotation, MapOBJ.transform);

                stemp.MapInfo.Planet.transform.Find("Planet").GetComponent<StarInfo>().Index = Stars[i, j].Index;
                stemp.MapInfo.Planet.transform.Find("Planet").gameObject.SetActive(false);
                foreach (Star s in stemp.Connected)
                {

                    if (s.Index > stemp.Index)
                    {
                        GameObject temp = Instantiate(LineRenderer, LineParent.transform);

                        temp.GetComponent<LineRenderer>().positionCount = 2;
                        temp.GetComponent<LineRenderer>().SetPosition(0, LineParent.transform.InverseTransformPoint(changelocalpos(stemp.Pos, -0.01f)));
                        temp.GetComponent<LineRenderer>().SetPosition(1, LineParent.transform.InverseTransformPoint(changelocalpos(s.Pos, -0.01f)));
                        temp.GetComponent<LineRenderer>().useWorldSpace = false;
                        temp.SetActive(false);
                        stemp.Lines.Add(temp.GetComponent<LineRenderer>());

                        s.Lines.Add(temp.GetComponent<LineRenderer>());
                    }

                }
            }
        }
        MakePlayer();
        MoveIndex = HavPlayer.Index;
    }
  

    public void MoveGate(GameObject Moveto)
    {
        foreach (CommunicationManager co in commu)
        {
            co.ButtonRemove();
        }
        commu.Clear();
        MoveIndex = Moveto.GetComponent<StarInfo>().Index;
        Vector3 temp = FindIndex(MoveIndex).Pos;
        mmovepos = temp;
        endpos = mmovepos;

        OreSpawner.instance.DeactivateAllOres();
        RemovePlanet();
        movepos = mmovepos;

        isMoving = true;
        PlayerCH.transform.position =movepos;
        ReSetPos(HavPlayer);

        
    }
    public void MovePosition(GameObject Moveto)
    {
        foreach (CommunicationManager co in commu)
        {
            co.ButtonRemove();
        }
        commu.Clear();
        MoveIndex = Moveto.GetComponent<StarInfo>().Index;
        Vector3 temp = FindIndex(MoveIndex).Pos;
        mmovepos = temp;
        endpos = mmovepos;



        MakeMap.Instance.warp.wp = WarpMode.InWarp;
        isMoving = true;
        IntoActivate();
        Vector3 start = new Vector3(HavPlayer.Pos.x, HavPlayer.Pos.y, HavPlayer.Pos.z );
        Movedistance = Vector3.Distance(start, mmovepos);
        if (Movedistance < Eventdistance)
        {
            Eventdistance -= Movedistance;
            Event = false;
        }
        else if (!Event)
        {
            Eventdistance = EventdistanceBackup;
            mmovepos = (start + endpos) / 2f; ;


            Event = true;
        }
        else 
        {
            Eventdistance = EventdistanceBackup;
            Event = false;
        }

    }

    public GameObject MiddleEvent;
    bool once = true;
    public QuestManager QuestParent;
    public bool BoostOn = false;
    protected void MovePlayer()
    {


        Vector3 currentPosition = rigid.position;
        if (Vector3.Distance(currentPosition, movepos) > 0.01f)
        {
           
            Vector3 newPosition = Vector3.MoveTowards(
                currentPosition,
                movepos,
                PlayerSpeed * Time.fixedDeltaTime
            );
            rigid.MovePosition(newPosition);
            Movingdistance += Time.fixedDeltaTime;
            if (Movingdistance > Repairdistance && BoostOn)
            {
                float num = Movingdistance - Repairdistance;
                Movingdistance = num;
                MakeMap.Instance.SetBoost();
                Repairdistance = Random.Range(1.5f, 2.5f);
 
            }
            if (BoostOn)
            {
                PlayerSpeed = PlayerspeedBackup * 2;
            }
            else
            {
                PlayerSpeed = PlayerspeedBackup;
            }
            once = true;
        }
        else if (once)
        {
            if (isMoving && !Event)
            {
                MakeMap.Instance.warp.wp = WarpMode.OutWarp;
            }

            
            ReSetPos(HavPlayer);

            if (!Event && endpos == movepos)
            {
                OreSpawner.instance.SpawnOreWave();
                HavPlayer = FindIndex(MoveIndex);
                SetPos(HavPlayer);
                SetPlanet(HavPlayer);
                QuestSet quest = FindEvent(HavPlayer.Index);

                if (quest != null)
                {
                    if (quest.QuestT == QuestType.None)
                    {
                        
                        quest.QuestT = QuestParent.MakeQuest(HavPlayer.MapInfo.State);
                        QuestTemp q = QuestParent.QuestOn(quest.QuestT);
                        q.QuestStart();
                        quest.StartPos = q.path;
                        quest.QuestInfo = q;
                        quest.SetAction();
                    }
                    else
                    {
                        quest.QuestInfo.QuestStart();
                    }



                }
            }
            else
            {
                MiddleEvent.SetActive(true);
                SetEventPos(HavPlayer, FindIndex(MoveIndex));
            }
            TurnFlow++;
            SetQuest();
            once = false;
        }
        else
        {
            //나중에 최적화
           movepos = PlayerCH.transform.position;
            foreach (Star st in ListStar)
            { 
                st.Pos = st.MapInfo.Planet.transform.position;
            }
        }

    }
    public QuestSet FindEvent(int index)
    {
        foreach (QuestSet e in Elist)
        {
            if (e.QuestPlanet == index)
            {
                return e;
            }
        
        }
        return null;
    }
    
    public int TurnFlow = 0;
    public void SetQuest()
    {
        if (Elist.Count == 0)
        {
            for (int i = 0; i < CountofStar / 2; i++)
            {
                Elist.Add(new QuestSet(0, ColorList[i], i.ToString()));
            }
        }
        List<Star> starstemp = Chang2List(Stars);
        foreach (QuestSet i in Elist)
        {
            if (i.CheckEventOn(TurnFlow))
            {
                List<Star> st = starstemp.Where(r => r != HavPlayer).Where(r => !CheckHavEvent((int)r.MapInfo.State)).Where(r => r.Index != i.QuestPlanet).ToList();

                if (st.Count > 0)
                {

                    Star startemp = st[Random.Range(0, st.Count)];
                    i.QuestPlanet = startemp.Index;
                    startemp.MapInfo.Addstate(PlanetState.HavQuest);
                    startemp.MapInfo.Planet.transform.Find("Planet").GetComponent<StarInfo>().
                        HavQuest.color = i.Color;
                }

            }

        }
    }

    public bool CheckHavEvent(int Eventstat)
    {
        return (Eventstat & (int)PlanetState.HavQuest) != 0;
    }

    public void HelpEvent()
    {
        MakeMap.Instance.warp.wp = WarpMode.OutWarp;



    }

    public void MoveEvent()
    { 
        movepos = endpos;
        Event = false;
        isMoving = true;

    }
    private void Update()
    {
        if (CantMove )
        {
            isSelect = true;
        }
    }
    protected void FixedUpdate()
    {
        if (PlayerCH != null)
        {
            MovePlayer();

        }
    }

}

public class ActivateMapInfo
{
    public GameObject Planet;
    public GameObject PlanetOBJ;

    public Sprite PlanetSprite;
    public int PlanetIndex = -1;
    private bool isvisited;
    public int[] MapPosSave = null;
    public List<GameObject> MapObjectSave = new List<GameObject>();
    private PlanetState Planetstate = PlanetState.None;
    public PlanetState State
    {
        get { return Planetstate; }
    }
    public List<GameObject> Buildings = new List<GameObject>();
    public void Addstate(PlanetState st)
    {
        Planetstate |= st;

            Planet.transform.Find("Planet").GetComponent<StarInfo>().SetIcon(Planetstate, Visited);

    }
    public void Removestate(PlanetState st)
    {
        Planetstate &= ~st;

            Planet.transform.Find("Planet").GetComponent<StarInfo>().SetIcon(Planetstate, Visited);


    }
    public bool Visited
    {
        set
        {
            Image mat = Planet.transform.Find("Planet").GetComponent<Image>();
            if (value)
            {

                mat.sprite = PlanetSprite;
                Planet.transform.Find("Planet").GetComponent<StarInfo>().SetIcon(Planetstate,value);

            }
            else
            {
               
            }
            isvisited = value;
        }
        get
        { return isvisited; }
    }
}
public class QuestSet
{
    public string questName;
    private int QuestTurn;
    public int QuestPlanet;
    public bool QuestFinish = false;
    public int StartPos = -1;
    public QuestType QuestT = QuestType.None;
    public GameObject QuestItem;
    public QuestTemp QuestInfo;
    private bool QuestEnd = true;
    public Color32 Color;
    public int Quest
    {
        get { return QuestTurn; }
    }

    public void QuestAccept()
    {
        if (QuestT == QuestType.Delevery)
        {
            FindWithIndex(QuestInfo.path).Addstate(PlanetState.QuestPos);
            FindWithIndex(QuestInfo.path).Planet.transform.Find("Planet").GetComponent<StarInfo>().
                QuestEndPoint.color = Color;
            Debug.Log("끝점 색"+ questName + "색" + Color);
        }
      
        
    }
    public ActivateMapInfo FindWithIndex(int a)
    {
        MakeSelectMap m = MakeMap.Instance.SelectMap;

        foreach (Star s in m.ListStar)
        {
            if (s.Index == a)
            { 
                return s.MapInfo;
            }
        }
        return null;
    }
    public void SetAction()
    { 
        QuestInfo.Accept = QuestAccept;
        QuestInfo.Decline = Decline;
    }

    public QuestSet(int e, Color32 c, string questName)
    {
        QuestTurn = e;
        Color = c;
        this.questName = questName;
    }
    public bool CheckEventOn(int num)
    {
        if (QuestTurn <= num && QuestEnd)
        {
            QuestEnd = false;
            return true;
        }
        return false;
    }
    public void Decline()
    {
        Debug.Log(StartPos);
        Debug.Log(QuestPlanet);

            FindWithIndex(QuestPlanet).Removestate(PlanetState.HavQuest);
        if (StartPos > 0)
        {
            FindWithIndex(StartPos).Removestate(PlanetState.QuestPos);
            StartPos = -1;
        }
           
            QuestTurn = Random.Range(2, 5) + MakeMap.Instance.SelectMap.TurnFlow;
            Debug.Log(QuestTurn);
            QuestEnd = true;
            QuestInfo = null;
            QuestT = QuestType.None;
        QuestPlanet = -1;


    }
    public void EventFinish()
    {
        FindWithIndex(QuestPlanet).Removestate(PlanetState.HavQuest);
        if (StartPos > 0)
        {
            FindWithIndex(StartPos).Removestate(PlanetState.QuestPos);
            StartPos = -1;
        }
        QuestInfo.GetReward();
        QuestTurn = Random.Range(2, 5) +MakeMap.Instance.SelectMap.TurnFlow;
        Debug.Log(QuestTurn);
        QuestEnd = true;
        QuestInfo = null;
        QuestT = QuestType.None;
        QuestPlanet = -1;
    }
}
