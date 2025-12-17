using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class CameraManager : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField]
    protected GameObject SelectCamera;

    public GameObject TurretMainCam;
    public GameObject MiningMainCam;

    public GameObject MainCam;
    public GameObject Scam
    {
        get
        {
            return SelectCamera;
        }
    }
    [SerializeField]
    protected GameObject ActiveCamera;
    public GameObject Acam
    {
        get
        {
            return ActiveCamera;
        }
    }
    [SerializeField]
    protected GameObject MiningCam;
    public GameObject MiCam
    {
        get
        {
            return MiningCam;
        }
    }

    [SerializeField]
    protected GameObject CommuCam;
    public GameObject Ccam
    {
        get
        {
            return CommuCam;
        }
    }
    [SerializeField]
    protected GameObject FightCam;
    public GameObject Fcam
    {
        get
        {
            return FightCam;
        }
    }
    [SerializeField]
    protected GameObject TurretCam;
    public GameObject Tcam
    {
        get
        {
            return TurretCam;
        }
    }
    private List<GameObject> camlist = new List<GameObject>();
    TurretContorl tur;
    private void Awake()
    {
        camlist.Add(SelectCamera);
        camlist.Add(ActiveCamera);
        camlist.Add(TurretCam);
        camlist.Add(CommuCam);
        camlist.Add(MiningCam);
        camlist.Add(FightCam);
        CamOn(ActiveCamera);
    }

    private void Start()
    {
        
    }

    public void CamOn(GameObject Cam)
    {
        if (!camlist.Contains(Cam))
        {
            return;
        }
        foreach (var cam in camlist)
        {
            if (cam.name == Cam.name)
            {
                cam.SetActive(true);
            }
            else
            {
                cam.SetActive(false);
            }
        
        }
    }
    public void Update()
    {

        if (Input.GetKeyDown(KeyCode.Escape)&& ActiveCamera.activeSelf == false && !MakeMap.Instance.Turretcon)
        {

            if (TurretMainCam.activeSelf == true)
            {
                SetObjectManager.Get("UI").SetActive(false);
                MainCam.SetActive(true);
                TurretMainCam.SetActive(false);
                MiningMainCam.SetActive(false);
                Invoke(nameof(ActivON), 0.1f);
                ShipSystem.instance.model.SlotButtens.SetActive(false);
                return;

            }
            else if (MiningMainCam.activeSelf == true)
            {
                //여기에 터렛 모드 키기
                MainCam.SetActive(true);
                TurretMainCam.SetActive(false);
                MiningMainCam.SetActive(false);
                Invoke(nameof(ActivON), 0.1f);
                return;
            }
            ActivON();

        }
        
    }
    private void ActivON()
    {
        CamOn(ActiveCamera);
        MakeMap.Instance.Selected = false;
        MakeMap.Instance.SelectMap.isSelect = false;
        ShipSystem.instance?.OnSwitchShip();
    }

}
