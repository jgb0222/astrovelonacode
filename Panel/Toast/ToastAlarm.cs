using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class ToastAlarm : MonoBehaviour
{
    void OnDisable()
    {
#if UNITY_EDITOR
        if (EditorApplication.isPlayingOrWillChangePlaymode == false)
            return;
#endif
        // 에디터에서 플레이 중단할 때는 실행하지 않도록
        if (!Application.isPlaying)
            return;
       
        if (transform.parent.gameObject.activeSelf == false)
        { 
            return;
        }
        // 여기서만 안전하게 실행됨
        transform.parent.SetAsLastSibling();
    }

 
}
