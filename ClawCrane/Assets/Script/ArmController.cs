/*---------------------------------------
 *  @file   ArmController.cs
 *  @brief  クレーンアームの挙動
 ---------------------------------------*/
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArmController : MonoBehaviour
{

    public float dropSpeed = 2.0f;          // 降下速度
    public float dropPositionY = -10.0f;    // 降下位置
    bool isMovingDown = false;              // true: 降下中

    public KeyCode armDownKey = KeyCode.Space;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // アームを下げる
        if (Input.GetKeyDown(this.armDownKey) && !this.isMovingDown)
        {
            Debug.Log("アームを下げる");
            this.isMovingDown = true;
            StartCoroutine(this.MoveArmDown()); 
        }
    }

    /*---------------------------------------
     *  @brief  クレーンアームの降下処理
     ---------------------------------------*/
    private IEnumerator MoveArmDown()
    {
        // 降下しきるまで落下させる
        while (this.transform.position.y > dropPositionY)
        {
            Debug.Log("アームを落としている");
            this.transform.Translate(Vector3.down * this.dropSpeed * Time.deltaTime);
            yield return null;
        }

        // 降下した
        Debug.Log("アームが降下した");
        this.isMovingDown = false;
    }
}