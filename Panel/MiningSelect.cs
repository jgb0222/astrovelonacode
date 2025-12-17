using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class MiningSelect : MonoBehaviour,IPointerClickHandler
{
    private CinemachineBrain brain;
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
        //조건에 채굴 가능한지 표시
        if (!MakeMap.Instance.Selected && !MakeMap.Instance.SelectMap.isMoving)
        {
            MakeMap.Instance.CamManager.CamOn(MakeMap.Instance.CamManager.MiCam);
            MakeMap.Instance.Selected = true;

        }
    }
    public void OncameraAct(ICinemachineCamera activeCam, ICinemachineCamera previousCam)
    {
        if ((object)activeCam == MakeMap.Instance.CamManager.MiCam.GetComponent<CinemachineVirtualCamera>())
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
        MakeMap.Instance.CamManager.TurretMainCam.SetActive(false);
        MakeMap.Instance.CamManager.MiningMainCam.SetActive(true);
    }
}
