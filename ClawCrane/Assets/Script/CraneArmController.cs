using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static CraneStateManager;

public class CraneArmController : MonoBehaviour
{
    [Header("クレーンの状態")]
    [SerializeField] CraneStateManager stateManager;

    // アームのヒンジジョイント
    private HingeJoint2D armHinji = null;

    [Header("アームの開閉")]
    [SerializeField] float openAngle = 30.0f;           // アームを開く角度
    [SerializeField] float closeAngle = -30.0f;         // アームを閉じる角度
    [SerializeField] private float moveSpeed = 100.0f;  // アームの移動速度

    private float initAngle = 0.0f;     // アームの初期角度
    private float targetAngle = 0.0f;   // アームの目標角度

    private float kP = 10.0f;           // 比例ゲイン (P制御の強度)
    private float kD = 1.0f;            // 微分ゲイン (D制御の強度)
    private float previousError = 0.0f; // 前回のエラー (D制御で使用)

    [Tooltip("クレーンの降下位置決定キー")]
    public KeyCode craneDropKey = KeyCode.Space;

    void Start()
    {
        this.armHinji = GetComponent<HingeJoint2D>();
        this.initAngle = this.transform.rotation.z;

        // アームの状態を取得
        if (!this.stateManager)
        {
            this.stateManager = GameObject.Find("crane").GetComponent<CraneStateManager>();
            if (!this.stateManager)
            {
                Debug.LogError("CraneStateManagerがアタッチされていません！");
                this.enabled = false;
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

    void Update()
    {
        this.MoveArm();

        // 位置を決定してアームを開く
        if (this.stateManager.currentState == CraneState.MoveArm && Input.GetKeyDown(this.craneDropKey))
        {
            // 状態遷移
            this.stateManager.SetCraneState(CraneState.OpenArm);
        }
    }

    /*------------------------------------------------
     *  @brief  アームを指定角度まで開き、指定された状態に遷移する
     *  @param  float targetAngle, CraneState nextState
     ------------------------------------------------*/
    private IEnumerator MoveArmToTarget(float targetAngle, CraneState nextState)
    {
        this.targetAngle = targetAngle;

        while (Mathf.Abs(this.targetAngle - this.armHinji.jointAngle) > 1.0f)
        {
            this.MoveArm();
            yield return null;
        }

        // 状態遷移
        this.stateManager.SetCraneState(nextState);
    }

    /*------------------------------------------------
     *  @brief  アームを閉じる
     ------------------------------------------------*/
    private IEnumerator CloseArm()
    {
        yield return StartCoroutine(MoveArmToTarget(this.closeAngle, CraneState.GrabItem));
    }

    /*------------------------------------------------
     *  @brief  通常状態の角度に戻す
     ------------------------------------------------*/
    private IEnumerator StopArm()
    {
        this.targetAngle = this.initAngle;

        while (Mathf.Abs(this.targetAngle - this.armHinji.jointAngle) > 1.0f)
        {
            MoveArm();
            yield return null;
        }
    }

    /*------------------------------------------------
     *  @brief  アームの挙動
     ------------------------------------------------*/
    private void MoveArm()
    {
        JointMotor2D motor = armHinji.motor;
        float currentAngle = armHinji.jointAngle;
        float error = targetAngle - currentAngle;
        float derivative = error - previousError;
        float output = kP * error + kD * derivative;

        motor.motorSpeed = Mathf.Clamp(output, -moveSpeed, moveSpeed); // モーターの速度をクランプ
        motor.maxMotorTorque = 1000f;
        armHinji.motor = motor;
        armHinji.useMotor = Mathf.Abs(error) > 1f; // 角度差が1未満ならモーターを止める

        previousError = error;
    }

    /*------------------------------------------------
     *  @brief  クレーンの状態に合わせて処理を行う
     *  @param  CraneState _newState
     ------------------------------------------------*/
    private void HandleCraneState(CraneState _newState)
    {
        // モノを離す際に開く
        if (_newState == CraneState.ReleasePrize)
        {
            StartCoroutine(this.MoveArmToTarget(this.openAngle, CraneState.ArmIdle));
        }

        // つかむ
        if (_newState == CraneState.CloseArm)
        {
            StartCoroutine(this.CloseArm());
        }

        // 通常状態
        if (_newState == CraneState.ArmIdle)
        {
            StartCoroutine(this.StopArm());
        }

        // 降下前にアームを開く
        if (_newState == CraneState.OpenArm)
        {
            StartCoroutine(this.MoveArmToTarget(this.openAngle, CraneState.DropArm));
        }
    }
}
