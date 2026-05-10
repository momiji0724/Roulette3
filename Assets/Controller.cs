using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Controller : MonoBehaviour
{
    float rotSpeed = 0;
    bool isSpinning = false; // 回転中かどうかを判別するフラグ

    void Start()
    {
        Application.targetFrameRate = 60;
    }

    void Update()
    {
        // マウスがクリックされた瞬間
        if (Input.GetMouseButtonDown(0))
        {
            if (isSpinning == false)
            {
                // 1回目：回転を開始させる
                this.rotSpeed = 25;
                isSpinning = true;
            }
            else
            {
                // 2回目：フラグをオフにする（Update内の減速処理を有効にする）
                isSpinning = false;
            }
        }

        // 回転の実行
        transform.Rotate(0, 0, this.rotSpeed);

        // 減速処理：回転中でない（2回目クリック後）時だけ速度を落とす
        if (isSpinning == false)
        {
            this.rotSpeed *= 0.96f;
        }
    }
}