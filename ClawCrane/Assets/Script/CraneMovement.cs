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
    CraneStateManager stateManager;

    [Header("クレーンの移動")]
    [SerializeField]
    float horizontalSpeed = 5.0f;    // 左右移動速度
    [SerializeField]
    float verticalSpeed = 2.0f;      // 上下移動速度
    [SerializeField]
    float dropPositionY = -5.0f;     // 降下位置
    float initPositionY = 0.0f;      // 初期位置

    [Tooltip("クレーンの降下位置決定キー")]
    public KeyCode craneDropKey = KeyCode.Space;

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
        if (this.stateManager.GetCraneState() == CraneState.None)
        { 
            // 入力情報の取得
            float horizontal = Input.GetAxis("Horizontal");

            // クレーンの移動
            Vector3 movement = new Vector3(horizontal, 0.0f, 0.0f);
            this.transform.Translate(movement * this.horizontalSpeed * Time.deltaTime);
        }

        // 位置を決定する
        if (this.stateManager.currentState == CraneState.None && Input.GetKeyDown(this.craneDropKey))
        {
            Debug.Log("アームを下げる");
            this.stateManager.SetCraneState(CraneState.MovingDown);
        }
    }

    /*------------------------------------------------
     *  @brief  クレーンの状態に合わせて処理を行う
     *  @param  CraneState _newState
     ------------------------------------------------*/
    void HandleCraneState(CraneState _newState)
    {
        // 下移動
        if (_newState == CraneState.MovingDown)
        {
            StartCoroutine(this.MoveArmDown());
        }

        // 上移動
        if (_newState == CraneState.MovingUp)
        {
            StartCoroutine(this.MoveArmUp());
        }
    }

    /*---------------------------------------
     *  @brief  クレーンアームの降下処理
     ---------------------------------------*/
    private IEnumerator MoveArmDown()
    {
        // 降下しきるまで落下させる
        while (this.transform.position.y > this.dropPositionY)
        {
            Debug.Log("アームを落としている");
            this.transform.Translate(Vector3.down * this.verticalSpeed * Time.deltaTime);
            yield return null;
        }
        this.transform.position = new Vector3(this.transform.position.x, this.dropPositionY, this.transform.position.z);
        Debug.Log("アームが降下した");

        // 次の状態に遷移
        //this.stateManager.SetCraneState(CraneState.Grabbing);
        this.stateManager.SetCraneState(CraneState.MovingUp);
    }

    /*---------------------------------------
     *  @brief  クレーンアームの上昇処理
     ---------------------------------------*/
    private IEnumerator MoveArmUp()
    {
        // 上昇しきるまで落下させる
        while (this.transform.position.y < this.initPositionY)
        {
            Debug.Log("アームを上げている");
            this.transform.Translate(Vector3.up * this.verticalSpeed * Time.deltaTime);
            yield return null;
        }
        this.transform.position = new Vector3(this.transform.position.x, this.initPositionY, this.transform.position.z);
        Debug.Log("アームが初期Yにもどった");

        // 次の状態に遷移
        //this.stateManager.SetCraneState(CraneState.Grabbing);
        this.stateManager.SetCraneState(CraneState.None);
    }
}