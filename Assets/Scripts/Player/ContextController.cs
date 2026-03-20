using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ContextController : MonoBehaviour
{
    public GameObject Context;
    public void Enable()
    {
        Context.SetActive(true);
    }
    public void Disable()
    {
        Context.SetActive(false);
    }
}
