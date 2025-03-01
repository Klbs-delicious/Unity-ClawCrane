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
    public enum CraneState
    {
        None,             // 初期状態
        MovingDown,       // アームが降下中
        Grabbing,         // 景品をつかもうとしている
        Holding,          // 景品をつかんでいる状態
        MovingUp,         // アームが上昇中
        Releasing         // 景品をリリース中
    }

    public CraneState currentState = CraneState.None;   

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