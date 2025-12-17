using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class FightCam : MonoBehaviour,IPointerClickHandler
{
    private CinemachineBrain brain;
    private Player pl;
    // Start is called before the first frame update
    void Start()
    {
        brain = Camera.main.GetComponent<CinemachineBrain>();

        // 카메라 전환 이벤트 등록
        brain.m_CameraActivatedEvent.AddListener(OncameraAct);
    }
    bool waitingForBlendEnd = false;
    // Update is called once per frame
    public void OnPointerClick(PointerEventData eventData)
    {
        if (!MakeMap.Instance.Selected && !MakeMap.Instance.SelectMap.isMoving )
        {
            MakeMap.Instance.CamManager.CamOn(MakeMap.Instance.CamManager.Fcam);
            MakeMap.Instance.Selected = true;

        }
    }
    public void OncameraAct(ICinemachineCamera activeCam, ICinemachineCamera previousCam)
    {
        if ((object)activeCam == MakeMap.Instance.CamManager.Fcam.GetComponent<CinemachineVirtualCamera>())
        {
            waitingForBlendEnd = true;
        }
    }


    void Update()
    {
        if (waitingForBlendEnd && !brain.IsBlending)
        {
            waitingForBlendEnd = false;
            BlendComp();
        }
    }
    private void BlendComp()
    {
        MakeMap.Instance.CamManager.MainCam.SetActive(false);
        MakeMap.Instance.CamManager.TurretMainCam.SetActive(true);
        MakeMap.Instance.CamManager.MiningMainCam.SetActive(false);
        SetObjectManager.Get("UI").SetActive(false);
        ShipSystem.instance.model.SlotButtens.SetActive(true);
    }
}
