using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Goal : MonoBehaviour
{
    public PlayerController player;  // Playerオブジェクトをインスペクターで設定
    public GameManager manager;  // GoalLineオブジェクトをインスペクターで設定

    public Text goalText;  // このオブジェクトにアタッチされているTextコンポーネント

    void Start()
    {
        
    }

    void Update()
    {
        //goalText.text = "GOAL!!";
        // プレイヤーとゴールラインの距離を常に監視
        if (player.distanceTravelled == manager.highestY)
        {
            // ゴールメッセージを表示
            goalText.text = "GOAL!!";
            Debug.Log("aaaa");
        }
    }
}
