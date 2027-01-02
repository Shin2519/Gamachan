using UnityEngine;
/// <summary>
/// 制限時間の数値を制御するクラス
/// </summary>
public class Timelimit : MonoBehaviour
{
    [SerializeField,Header("制限時間")] private float TimeLimit_ = 105.0f;

    private float CurrentTime_ = 0;

    private float PastTime_ = 0;
    /// <summary>
    /// 外部から今の時間を参照したりするためのプロパティ変数
    /// </summary>
    public float CurrentTime
    {
        get => CurrentTime_;
        set
        {
            if(value<=0)
            {
                CurrentTime_ = 0;
            }
            else
            {
                CurrentTime_ = value;
            }
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CurrentTime = TimeLimit_;
    }
    /// <summary>
    /// 時間を追加する関数
    /// </summary>
    /// <param name="add">追加する秒数</param>
    public void AddTime(int add)
    {
        CurrentTime_ += add;
    }

    public void SaveTime()
    {
        PastTime_ = CurrentTime_;
    }

    public void AddSpeedBonus()
    {
        AnythingData.AddSpeedBonus(PastTime_,CurrentTime_);
    }
}
