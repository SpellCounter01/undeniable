using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class SignalS : ScriptableObject
{
    public List<SignalL> listeners = new List<SignalL>();

    public void Raise()
    {
        for(int i= listeners.Count - 1; i>=0; i--)
        {
            listeners[i].OnSignalRaise();
        }
    }
    public void ListenerR(SignalL listener)
    {
        listeners.Add(listener);
    }
    public void ListenerDR(SignalL listener)
    {
        listeners.Remove(listener);
    }
}
