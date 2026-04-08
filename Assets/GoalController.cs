using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GoalController : MonoBehaviour
{
    public Text goalText;  
    
    void OnTriggerEnter2D(Collider2D other)
    {
        // プレイヤーがゴールラインに衝突したときの処理
        if (other.CompareTag("Player"))
        {
            Debug.Log("ゴール！");

            // 例: ゴールした際に次のシーンに遷移する場合
            SceneManager.LoadScene("goal");

            // もしくは、ゴールメッセージを表示するなどの処理
            //goalText.text = "GOAL!!!";
        }
    }
}
