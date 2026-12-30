using UnityEngine;
using TMPro;
/// <summary>
/// 制限時間を表示するUIのクラス
/// </summary>
public class DisplayTimeText : MonoBehaviour
{
    [SerializeField] private DisplayCountDown CountDown_ = null;
    [SerializeField] private GameObject TimeText_ = null;

    private TextMeshProUGUI Text_ = null;

    void Awake()
    {
        Text_ = TimeText_.GetComponent<TextMeshProUGUI>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CountDown_.SetActiveUI_ += SetActiveTimeText;
        SetActiveTimeText(false);
    }
    /// <summary>
    /// 制限時間のUIを表示するための関数
    /// </summary>
    /// <param name="active">表示か非表示か(trueなら表示、falseなら非表示)</param>
    public void SetActiveTimeText(bool active)
    {
        TimeText_.SetActive(active);
    }
    /// <summary>
    /// 今の制限時間を00:00で表示するための関数
    /// </summary>
    /// <param name="time">今の制限時間(秒数)</param>
    public void UpdateTimeText(float time)
    {
        int totalSeconds = Mathf.CeilToInt(Mathf.Max(0f, time));
        int minutes = Mathf.FloorToInt(totalSeconds / 60);//割った結果の数を分にする
        int seconds = Mathf.FloorToInt(totalSeconds % 60);//割った結果の余りを秒にする
        Text_.text = string.Format("TIME:{0:D2}:{1:D2}", minutes, seconds);
    }
}
