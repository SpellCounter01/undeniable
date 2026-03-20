using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HpManager : MonoBehaviour
{
    public Image[] hearts;
    public Sprite heartfull;
    public Sprite heartempty;
    public FloatValue heartContainers;
    public FloatValue playerCHp;
    // Start is called before the first frame update
    void Start()
    {

    }
    public void HeartInit()
    {
        for (int i = 0; i < heartContainers.initialValue; i++)
        {
            hearts[i].gameObject.SetActive(true);
            hearts[i].sprite = heartfull;
        }
    }
    public void UpdateHp()
    {
        float tempHp = playerCHp.RuntimeV;
        for (int i = 0; i < heartContainers.initialValue; i++)
        {
            if (i <= tempHp - 1)
            {
                hearts[i].sprite = heartfull;
            }
            else
            {
                hearts[i].sprite = heartempty;
            }
        }
    }
}
