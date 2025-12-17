using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GlobalErrorCatcher : MonoBehaviour
{
    void Awake()
    {
        Application.logMessageReceived += HandleLog;
        AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;
    }

    void HandleLog(string condition, string stackTrace, LogType type)
    {
        if (type == LogType.Exception && condition.Contains("IndexOutOfRange"))
        {
            Debug.LogError($"[Global Catch] IndexOutOfRangeException ¹ß»ý!\n{condition}\n{stackTrace}");
        }
    }

    void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        Debug.LogError($"Unhandled Exception: {e.ExceptionObject}");
    }

    void OnDestroy()
    {
        Application.logMessageReceived -= HandleLog;
        AppDomain.CurrentDomain.UnhandledException -= OnUnhandledException;
    }
}
