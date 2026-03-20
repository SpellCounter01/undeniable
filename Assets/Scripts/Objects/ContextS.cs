using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ContextS : MonoBehaviour
{
    public SignalS contextOn;
    public SignalS contextOff;
    public float range;
    public Transform target;
    public float maxrage;
    void Update()
    {
        if(Vector3.Distance(target.position, transform.position) <= maxrage)
        {
            CheckDistance();
        }
    }
    void CheckDistance()
    {
        if(Vector3.Distance(target.position, transform.position) <= range)
        {
            contextOn.Raise();
        }
        else if (Vector3.Distance(target.position, transform.position) > range)
        {
            contextOff.Raise();
        }
    }
}
