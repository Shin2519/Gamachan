using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System;
/// <summary>
/// 始めと終わる前のカウントダウンを表示するUIのクラス
/// </summary>
public class DisplayCountDown : MonoBehaviour
{
    /// <summary>
    /// 始めのカウントダウンが終わった後に処理させる外部の関数を登録するための変数
    /// </summary>
    public Action<bool> SetActiveUI_ = null;
    /// <summary>
    /// GameLoopManagementにあるGameStateChangeをDisplayCountDown内で使うための変数
    /// </summary>
    public Action GameStateChangeCycle_ = null;
    /// <summary>
    /// GameLoopManagementにあるTimeLimitChangeをDisplayCountDown内で使うための変数
    /// </summary>
    public Action TimeLimitChange_ = null;
    [SerializeField] private GameObject CountDown_ = null;
    [SerializeField] private GameObject BackGround_ = null;
    [SerializeField] private Sprite[] CountDownSprite_ = new Sprite[3];
    [SerializeField] private Sprite[] StartorFinish_ = new Sprite[2];
    [SerializeField] private Timelimit Time_ = null;

    private Image CountDownImage_ = null;

    private bool IsCountDown = false;

    void Awake()
    {
        CountDownImage_ = CountDown_.GetComponent<Image>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        BackGround_.SetActive(true);
    }
    /// <summary>
    /// 始めと終わる前で処理するカウントダウンのコルーチン
    /// </summary>
    /// <param name="trigger">StartかFinishどちらを表示させるか(trueならStart、falseならFinish)</param>
    /// <returns></returns>
    public IEnumerator CountDown(bool trigger)
    {
        if (IsCountDown) yield break;
        IsCountDown = true;
        
        CountDown_.SetActive(true);

        if (trigger)
        {
            AudioManager.Instance.PlaySE(AudioManager.Instance.SE[3]);
        }

        for (int i = 3;i > 0;i--)
        {
            CountDownImage_.sprite = CountDownSprite_[i - 1];

            if (!trigger&&Time_.CurrentTime >3) yield break;
            
            yield return new WaitForSeconds(1.0f);
        }

        if(trigger)
        {
            CountDownImage_.sprite = StartorFinish_[0];
            yield return new WaitForSeconds(1.0f);
            GameStateChangeCycle_?.Invoke();
            BackGround_.SetActive(false);
            CountDown_.SetActive(false);
            SetActiveUI_?.Invoke(true);
        }
        else
        {
            CountDownImage_.sprite = StartorFinish_[1];
            yield return new WaitForSeconds(1.0f); 
            TimeLimitChange_?.Invoke();
            CountDown_.SetActive(false);
        }
        IsCountDown = false;
    }
}
