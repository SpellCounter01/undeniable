using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pause : MonoBehaviour
{
    public bool ispaused;
    public GameObject image;
    public GameObject part1;
    private void Start()
    {
        Time.timeScale = 0;
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Z))
        {
            Time.timeScale = 1;
            if (image)
            {
                image.SetActive(false);
                part1.SetActive(false);
            }
        }
    }
}
