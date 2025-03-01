/*---------------------------------------
 *  @file   CraneStateManager.cs
 *  @brief  クレーンの状態を管理
 ---------------------------------------*/
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static CraneStateManager;

public class CraneStateManager : MonoBehaviour
{
    // アームの状態
    public enum CraneState
    {
        ArmIdle,      // 待機状態
        MoveArm,      // 移動状態
        OpenArm,      // 開状態
        DropArm,      // 下降状態
        CloseArm,     // 閉状態
        GrabItem,     // 掴み状態
        LiftArm,      // 上昇状態
        MovePrize,    // 景品移動状態
        ReleasePrize  // 景品落下状態
    }

    public CraneState currentState = CraneState.ArmIdle;   

    // 状態更新のイベント定義
    public delegate void OnStateChanged(CraneState _newState);
    public event OnStateChanged StateChanged;

    /*---------------------------------------
     *  @brief  クレーンの状態を設定し、イベントを通知
     *  @param  CraneState _newState
     ---------------------------------------*/
    public void SetCraneState(CraneState _newState)
    {
        this.currentState = _newState;
        Debug.Log("状態が" + _newState + "に変更されました");
        // 購読者がいた場合イベントを通知
        if (StateChanged != null)
        {
            StateChanged.Invoke(_newState);
        }
    }

    /*---------------------------------------
     *  @brief  クレーンの状態を取得する
     *  @return  CraneState 
     ---------------------------------------*/
    public CraneState GetCraneState()
    {
        return this.currentState;
    }
}