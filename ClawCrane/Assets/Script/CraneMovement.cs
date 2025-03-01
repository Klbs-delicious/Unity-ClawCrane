/*---------------------------------------
 *  @file   CraneMovement.cs
 *  @brief  クレーンの移動
 ---------------------------------------*/
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static CraneStateManager;

public class CraneMovement : MonoBehaviour
{
    // クレーンの状態
    CraneStateManager stateManager;

    [Header("クレーンの移動")]
    [SerializeField]
    float horizontalSpeed = 5.0f;    // 左右移動速度
    [SerializeField]
    float verticalSpeed = 2.0f;      // 上下移動速度
    [SerializeField]
    float dropPositionY = -5.0f;     // 降下位置
    float initPositionY = 0.0f;      // 初期位置

    // Start is called before the first frame update
    void Start()
    {
        // 初期位置の保持
        this.initPositionY = this.transform.position.y;

        // クレーンの状態を取得
        if (!this.stateManager)
        {
            this.stateManager = GetComponent<CraneStateManager>();
            if (!this.stateManager)
            {
                Debug.LogError("CraneStateManagerがアタッチされていません！");
                this.enabled = false; // スクリプトを無効化
                return;
            }
        }
        // クレーンの状態イベントを受け取れるように
        this.stateManager.StateChanged += HandleCraneState;
    }

    private void OnDestroy()
    {
        // クレーンの状態イベント受け取りを解除
        this.stateManager.StateChanged -= this.HandleCraneState;
    }

    // Update is called once per frame
    void Update()
    {
        // 左右移動
        if (this.stateManager.GetCraneState() == CraneState.MoveArm)
        { 
            // 入力情報の取得
            float horizontal = Input.GetAxis("Horizontal");

            // クレーンの移動
            Vector3 movement = new Vector3(horizontal, 0.0f, 0.0f);
            this.transform.Translate(movement * this.horizontalSpeed * Time.deltaTime);
        }

        // テスト的に移動する状態に
        if (this.stateManager.GetCraneState() == CraneState.ArmIdle)
        {
            this.stateManager.SetCraneState(CraneState.MoveArm);
        }

        // テスト的につかんだら持ち上げる
        if (this.stateManager.GetCraneState() == CraneState.GrabItem)
        {
            this.stateManager.SetCraneState(CraneState.LiftArm);
        }

        //// テスト的に運んだ処理
        //if (this.stateManager.GetCraneState() == CraneState.MovePrize)
        //{
        //    this.stateManager.SetCraneState(CraneState.ReleasePrize);
        //}

    }

    /*------------------------------------------------
     *  @brief  クレーンの状態に合わせて処理を行う
     *  @param  CraneState _newState
     ------------------------------------------------*/
    void HandleCraneState(CraneState _newState)
    {
        // 下移動
        if (_newState == CraneState.DropArm)
        {
            StartCoroutine(this.MoveArmDown());
        }

        // 上移動
        if (_newState == CraneState.LiftArm)
        {
            StartCoroutine(this.MoveArmUp());
        }

        // 景品を出口に運ぶ
        if (_newState == CraneState.MovePrize)
        {
            StartCoroutine(this.DeliverPrize());
        }
    }

    /*---------------------------------------
     *  @brief  クレーンアームの降下処理
     ---------------------------------------*/
    private IEnumerator MoveArmDown()
    {
        // 状態が違った場合は処理を終了する
        if (this.stateManager.GetCraneState() != CraneState.DropArm)
        {
            Debug.Log("アームの降下処理を中止");
            yield break;
        }

        // 降下しきるまで落下させる
        while (this.transform.position.y > this.dropPositionY)
        {
            Debug.Log("アームを落としている");
            this.transform.Translate(Vector3.down * this.verticalSpeed * Time.deltaTime);
            yield return null;
        }
        this.transform.position = new Vector3(this.transform.position.x, this.dropPositionY, this.transform.position.z);
        Debug.Log("アームが降下した");

        // つかむ状態に遷移
        this.stateManager.SetCraneState(CraneState.CloseArm);
    }

    /*---------------------------------------
     *  @brief  クレーンアームの上昇処理
     ---------------------------------------*/
    private IEnumerator MoveArmUp()
    {
        // 状態が違った場合は処理を終了する
        if (this.stateManager.GetCraneState() != CraneState.LiftArm)
        {
            Debug.Log("アームの上昇処理を中止");
            yield break;
        }

        // 上昇しきるまで落下させる
        while (this.transform.position.y < this.initPositionY)
        {
            Debug.Log("アームを上げている");
            this.transform.Translate(Vector3.up * this.verticalSpeed * Time.deltaTime);
            yield return null;
        }
        this.transform.position = new Vector3(this.transform.position.x, this.initPositionY, this.transform.position.z);
        Debug.Log("アームが初期Yにもどった");

        // 景品を運ぶ状態に遷移
        this.stateManager.SetCraneState(CraneState.MovePrize);
    }

    /*-----------------------------------------------
     *  @brief  クレーンアームを出口に持っていく処理
     -----------------------------------------------*/
    private IEnumerator DeliverPrize()
    {
        // 出口まで移動する
        while (this.transform.position.x < 7.5f)
        {
            this.transform.Translate(Vector3.right * this.verticalSpeed * Time.deltaTime);
            yield return null;
        }
        this.transform.position = new Vector3(7.5f, this.transform.position.y, this.transform.position.z);

        // 景品を落とす状態に遷移
        this.stateManager.SetCraneState(CraneState.ReleasePrize);
    }
}