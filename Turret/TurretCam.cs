using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering.PostProcessing;

public class TurretCam : MonoBehaviour, IPointerClickHandler
{
    private CinemachineBrain brain;
    private Player pl;
    // Start is called before the first frame update
    void Start()
    {
        pl = FindObjectOfType<Player>();
        brain = Camera.main.GetComponent<CinemachineBrain>();

        // 카메라 전환 이벤트 등록
        brain.m_CameraActivatedEvent.AddListener(OncameraAct);
    }
    bool waitingForBlendEnd = false;
    // Update is called once per frame
    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log(!(pl.currentState is Fight));
        if (!MakeMap.Instance.Selected && !MakeMap.Instance.SelectMap.isMoving && !(pl.currentState is Fight))
        {
            MakeMap.Instance.CamManager.CamOn(MakeMap.Instance.CamManager.Tcam);
            MakeMap.Instance.Selected = true;

        }
    }
    public void OncameraAct(ICinemachineCamera activeCam, ICinemachineCamera previousCam)
    {
        if ((object)activeCam == MakeMap.Instance.CamManager.Tcam.GetComponent<CinemachineVirtualCamera>())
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
        SetObjectManager.Get("UI").SetActive(true);
        ShipSystem.instance.model.SlotButtens.SetActive(true);
    }
}
