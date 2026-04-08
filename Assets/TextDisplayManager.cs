using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TextDisplayManager : MonoBehaviour
{
    public Text displayText;
    public float displayDuration = 5f;
    
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(DisplayTextCoroutine());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator DisplayTextCoroutine()
    {
        displayText.gameObject.SetActive(true);

        yield return new WaitForSeconds(displayDuration);

        displayText.gameObject.SetActive(false);
    }
}
