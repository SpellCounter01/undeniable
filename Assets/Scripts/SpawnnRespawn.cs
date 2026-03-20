using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnnRespawn : MonoBehaviour
{
    public int enemyq;
    public GameObject enemy;
    private int enemycount;
    private int xPos;
    private int yPos;
    public int maxX;
    public int maxY;
    public int minX;
    public int minY;
    // Start is called before the first frame update
    void Start()
    {
        enemycount = 0;
    }
    void Update()
    {
        while (enemycount < enemyq)
        {
            xPos = Random.Range(maxX, minX);
            yPos = Random.Range(maxY, minY);
            Instantiate(enemy, new Vector2(xPos, yPos), Quaternion.identity);
        }
        
    }
}
