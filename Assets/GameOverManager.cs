using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    public Camera mainCamera;
    public float fallOffset = 10f;
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float fallThreshold = mainCamera.transform.position.y - fallOffset;

        if(transform.position.y < fallThreshold)
        {
            SceneManager.LoadScene("GameOver");
        }
    }
}
