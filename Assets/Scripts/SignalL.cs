using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class SignalL : MonoBehaviour
{
    public SignalS signal;
    public UnityEvent SEvent;
    public void OnSignalRaise()
    {
        SEvent.Invoke();
    }

    private void OnEnable()
    {
        signal.ListenerR(this);
    }
    private void OnDisable()
    {
        signal.ListenerDR(this);
    }
}
