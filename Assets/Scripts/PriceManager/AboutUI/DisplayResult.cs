using UnityEngine;
using DG.Tweening;
using System.Collections;
using System;
using TMPro;
public class DisplayResult : MonoBehaviour
{
    public Action<bool> SetActiveRankInUI_ = null;

    [SerializeField] private GameObject BackGround_ = null;

    [SerializeField] private TextMeshProUGUI[] ScoreText_ = null;

    [SerializeField] private RectTransform[] RectScoreGradeText_ = null;

    [SerializeField] private RectTransform[] RectScoreBonusText_ = null;

    [SerializeField] private RectTransform[] RectScoreText_ = null;

    [SerializeField] private float DelayTime_ = 0;

    [SerializeField]private float MoveSpeed_ = 0;

    private Vector2 InitGradePos = new Vector2(-250.0f,-550.0f);

    private Vector2 InitBonusPos = new Vector2(-170.0f,-550.0f);
    void Awake()
    {
        SetActiveResultUI(false);
        for (int i = 0; i < RectScoreGradeText_.Length; i++)
        {
            RectScoreGradeText_[i].anchoredPosition = InitGradePos;
        }
        for (int i = 0; i < RectScoreBonusText_.Length; i++)
        {
            RectScoreBonusText_[i].anchoredPosition = InitBonusPos;
        }
        for (int i = 0; i < RectScoreText_.Length; i++)
        {
            RectScoreText_[i].anchoredPosition = InitGradePos;
        }
    }

    void OnEnable()
    {
        ScoreText_[0].text = string.Format("{0}", AnythingData.gradecount.Perfect);
        ScoreText_[1].text = string.Format("{0}", AnythingData.gradecount.Great);
        ScoreText_[2].text = string.Format("{0}", AnythingData.gradecount.Good);
        ScoreText_[3].text = string.Format("{0}", AnythingData.gradecount.Bad);
        ScoreText_[4].text = string.Format("{0}", AnythingData.gradecount.Miss);
        ScoreText_[5].text = string.Format("{0}", AnythingData.anotherbonus.Golden);
        ScoreText_[6].text = string.Format("{0}", AnythingData.anotherbonus.ComboBonus);
        ScoreText_[7].text = string.Format("{0}", AnythingData.anotherbonus.Speed);
        ScoreText_[8].text = string.Format("{0}", AnythingData.TotalChangeMoney);
        ScoreText_[9].text = string.Format("{0}", AnythingData.TotalScore());
        StartCoroutine(TextMove());
    }
    public void SetActiveResultUI(bool active)
    {
        this.gameObject.SetActive(active);
        BackGround_.SetActive(active);
    }

    IEnumerator TextMove()
    {
        this.gameObject.SetActive(true);
        float OffsetY = 0.0f;
        for (int i = 0;i < RectScoreGradeText_.Length;i++)
        {
            RectScoreGradeText_[i].DOAnchorPosY(250.0f + OffsetY,MoveSpeed_);

            OffsetY -= 50.0f;

            yield return new WaitForSeconds(DelayTime_);
        }

        OffsetY = 0.0f;

        for(int i = 0;i < RectScoreBonusText_.Length;i++)
        {
            RectScoreBonusText_[i].DOAnchorPosY(-50.0f + OffsetY,MoveSpeed_);

            OffsetY -= 50.0f;

            yield return new WaitForSeconds(DelayTime_);
        }

        OffsetY = 0.0f;

        for(int i = 0;i < RectScoreText_.Length;i++)
        {
            RectScoreText_[i].DOAnchorPosY(-300 + OffsetY,MoveSpeed_);

            OffsetY -= 100.0f;

            yield return new WaitForSeconds(DelayTime_);
        }

        if(RankingData.Save_Score(AnythingData.TotalScore()))
        {
            AudioManager.Instance.PlaySE(AudioManager.Instance.SE[16]);

            SetActiveRankInUI_?.Invoke(true);
        }
    }
}
