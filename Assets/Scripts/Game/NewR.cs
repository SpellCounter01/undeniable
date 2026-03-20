using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NewR : MonoBehaviour
{
    public Vector2 cameraChange;
    public Vector3 PlayerChange;
    private CameraMovement cam;
    public bool needText;
    public string placeName;
    public GameObject text;
    public Text placeText;
    public bool hasmusic;
    public GameObject oldmusic;
    public GameObject newmusic;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        cam = Camera.main.GetComponent<CameraMovement>();
    }
    private void OnTriggerEnter2D(Collider2D collider)
    {
       

    }

    private IEnumerator placeNameCo()
    {
        text.SetActive(true);
        placeText.text = placeName;
        yield return new WaitForSeconds(2f);
        text.SetActive(false);
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !collision.isTrigger)
        {
            if (collision.GetComponent<CharMov>().currentState == PlayerState.walk || collision.GetComponent<CharMov>().currentState == PlayerState.idle)
            {
                cam.minpos += cameraChange;
                cam.maxpos += cameraChange;
                collision.transform.position += PlayerChange;
                if (needText)
                {
                    StartCoroutine(placeNameCo());
                }
                if (hasmusic == true)
                {
                    oldmusic.SetActive(false);
                    newmusic.SetActive(true);
                }
            }
        }
    }
    //adiconar range para não poder dar dash perto de roomtrans, | X - no metodo update|, update não dá!!!
    //Arranjar um forma de detetar constantemente e não apenas com a primeira colisão!!!
    //nada resulta :'(
}
