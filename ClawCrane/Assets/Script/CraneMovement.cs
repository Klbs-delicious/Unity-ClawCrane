/*---------------------------------------
 *  @file   CraneMovement.cs
 *  @brief  クレーンの移動
 ---------------------------------------*/
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class CraneMovement : MonoBehaviour
{
    // クレーンの移動速度
    public float speed = 5.0f;

    // Start is called before the first frame update
    void Start()
    { }

    // Update is called once per frame
    void Update()
    {
        // 入力情報の取得
        float horizontal = Input.GetAxis("Horizontal"); 

        // クレーンの移動
        Vector3 movement = new Vector3(horizontal, 0.0f, 0.0f);
        this.transform.Translate(movement * this.speed * Time.deltaTime);
    }
}