using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using System.Collections;
using System;
public class DisplayResult : MonoBehaviour
{
    public Action<bool> SetActiveRankInUI_ = null;

    [SerializeField] private GameObject ResultCanvas_ = null;

    [SerializeField] private GameObject BackGround_ = null;

    [SerializeField] private Text[] ScoreText_ = null;

    [SerializeField] private RectTransform[] RectScoreGradeText_ = null;

    [SerializeField] private RectTransform[] RectScoreBonusText_ = null;

    [SerializeField] private RectTransform[] RectScoreText_ = null;

    [SerializeField] private float DelayTime_ = 0;

    [SerializeField]private float MoveSpeed_ = 0;

    private Vector2 InitGradePos = new Vector2(-200.0f,-500.0f);

    private Vector2 InitBonusPos = new Vector2(-150.0f,-500.0f);

    void Awake()
    {
        SetActiveResultCanvas(false);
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
            RectScoreText_[i].anchoredPosition = InitBonusPos;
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
    public void SetActiveResultCanvas(bool active)
    {
        this.gameObject.SetActive(active);
        ResultCanvas_.SetActive(active);
        BackGround_.SetActive(active);
    }

    IEnumerator TextMove()
    {
        this.gameObject.SetActive(true);
        float OffsetY = 0.0f;
        for (int i = 0;i < RectScoreGradeText_.Length;i++)
        {
            RectScoreGradeText_[i].DOAnchorPosY(200.0f + OffsetY,MoveSpeed_);

            OffsetY -= 50.0f;

            yield return new WaitForSeconds(DelayTime_);
        }

        OffsetY = 0.0f;

        for(int i = 0;i < RectScoreBonusText_.Length;i++)
        {
            RectScoreBonusText_[i].DOAnchorPosY(-100.0f + OffsetY,MoveSpeed_);

            OffsetY -= 50.0f;

            yield return new WaitForSeconds(DelayTime_);
        }

        OffsetY = 0.0f;

        for(int i = 0;i < RectScoreText_.Length;i++)
        {
            RectScoreText_[i].DOAnchorPosY(-300 + OffsetY,MoveSpeed_);

            OffsetY -= 150.0f;

            yield return new WaitForSeconds(DelayTime_);
        }

        RankingData.Save_Score(AnythingData.TotalScore(),SetActiveRankInUI_);
    }
}
