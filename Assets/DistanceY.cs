using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DistanceY : MonoBehaviour
{
    public PlayerController player;  // PlayerController スクリプトをアタッチしたプレイヤーオブジェクトをインスペクターで設定
    public Text distanceText;  
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        distanceText.text = player.distanceTravelled.ToString("F2") + " m";
    }
}
