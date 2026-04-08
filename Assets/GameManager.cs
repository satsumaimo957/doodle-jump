using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject platformPrefab;
    public GameObject goalLinePrefab;
    //public GameObject goalTextObject;

    public int platformCount = 300;
    public float highestY = 0;
    
    // Start is called before the first frame update
    void Start()
    {
        Vector3 spawnPosition = new Vector3();

        for(int i=0; i < platformCount; i++)
        {
            spawnPosition.y += Random.Range(.5f, 2f);
            spawnPosition.x = Random.Range(-5f, 5f);
            Instantiate(platformPrefab, spawnPosition, Quaternion.identity);

            if (spawnPosition.y > highestY)
            {
                highestY = spawnPosition.y;
            }
        }

        highestY = highestY + 3.5f;
        // ゴールラインの生成
        Vector3 goalLinePosition = new Vector3(0, highestY, 0); // 足場の最上部より10ユニット上に配置
        GameObject goalLineInstance = Instantiate(goalLinePrefab, goalLinePosition, Quaternion.identity);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
