using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    public GameObject First;
    public GameObject Second;
    public GameObject Third;
    public GameObject Fourth;
    public Sprite f1image;
    // Start is called before the first frame update
    private void OnEnable()
    {
        StartCoroutine(MakeMap.Instance.SetEvent((Person.Com, "튜토리얼을 시작하시겠습니까?", "네", TutorialOn, "아니요", Off, true)));
        
    }

    private void Off()
    { 
        
    }
    private void TutorialOn()
    {
        MakeMap.Instance.PanelM.SetText(Person.Com, "튜토리얼을 시작하겠습니다. 먼저 화면 이동입니다. esc를 누른 다음에 마우스 우클릭을 진행한 후 마우스를 이동해 화면 회전을 시험해 보세요",f1image, true);
        First.SetActive(true);
    
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
