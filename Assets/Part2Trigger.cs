using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Part2Trigger : MonoBehaviour
{
    public GameObject image;
    public GameObject part;
    // Start is called before the first frame update
    /*void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }*/
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Time.timeScale = 0;
            image.SetActive(true);
            part.SetActive(true);
           

        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
            Time.timeScale = 1;
            part.SetActive(false);
            gameObject.SetActive(false);
    }
}
