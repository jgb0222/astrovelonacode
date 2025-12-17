using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialFirst : MonoBehaviour
{
    Transform Cam;
    bool left ;
    bool right;
    bool top;
    bool bottom;
    public GameObject r;
    public GameObject l;
    public GameObject t;
    public GameObject b;
    // Start is called before the first frame update
    private void OnEnable()
    {
        Cam = MakeMap.Instance.CamManager.Acam.transform;
        left = false;
        right = false;
        top = false;
        bottom = false;
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log(Cam.rotation.eulerAngles);       
        if (Cam.rotation.eulerAngles.y < 330 && Cam.rotation.eulerAngles.y > 180 && !left)
        {

            l.SetActive(false);
            left = true;
        }
        if (Cam.rotation.eulerAngles.y > 30&& Cam.rotation.eulerAngles.y < 180 && !right)
        {

            r.SetActive(false);
            right = true;
        }
        if (Cam.rotation.eulerAngles.x > 30 && Cam.rotation.eulerAngles.x < 180 && !top)
        {

            b.SetActive(false);
            top = true;
        }
        if (Cam.rotation.eulerAngles.x < 330 && Cam.rotation.eulerAngles.x > 180 && ! bottom)
        {

            t.SetActive(false);
            bottom = true;
        }
        if (left && right && top && bottom)
        {
            MakeMap.Instance.PanelM.SetText(Person.Com, "잘하셨습니다.\n",true);
            gameObject.SetActive(false);
        }
    }
    private void OnDisable()
    {
        l.SetActive(true);
        r.SetActive(true);
        t.SetActive(true);
        b.SetActive(true);
    }
}
