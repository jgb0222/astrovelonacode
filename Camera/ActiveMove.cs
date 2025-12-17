using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActiveMove : MonoBehaviour
{
    public float rotSpeed = 400f;

    private float mx = 0;
    private float my = 0;
    private bool isRotating = false;
    private bool skipFrame = false;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // 우클릭 시작 시 회전 모드 진입
        if (Input.GetMouseButtonDown(1))
        {
            isRotating = true;
            skipFrame = true; // 첫 프레임은 스킵
        }

        // 우클릭 해제 시 회전 종료
        if (Input.GetMouseButtonUp(1))
        {
            isRotating = false;
        }


        if (isRotating && !MakeMap.Instance.Selected)
        {
            if (skipFrame)
            {
                skipFrame = false; // 첫 프레임만 건너뛴다
                return;
            }

            float x = Input.GetAxis("Mouse X");
            float y = Input.GetAxis("Mouse Y");

            mx += x * rotSpeed * Time.deltaTime;
            my += y * rotSpeed * Time.deltaTime;

            my = Mathf.Clamp(my, -75, 75);
            mx = Mathf.Clamp(mx, -130, 130);

            transform.eulerAngles = new Vector3(-my, mx, 0);
            //Cursor.lockState = CursorLockMode.Locked;
        }
        else
        {
           // Cursor.lockState = CursorLockMode.None;
        }
           
    }
}
