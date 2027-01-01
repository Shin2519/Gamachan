using System;
using System.Collections;
using UnityEngine;
/// <summary>
/// 精算ボタンを押したときの処理をするクラス
/// </summary>
public class SubAmountButton : MonoBehaviour
{
    /// <summary>
    /// GameLoopManagementにあるGameStateChangeをSubAmountButton内で使うための変数
    /// </summary>
    public Action GameStateChangeCycle_ = null;
    /// <summary>
    /// DisplayComboにあるDisplayCurrentComboをSubAmountButton内で使うための変数
    /// </summary>
    public Action<int> ComboDisplay_ = null;
    /// <summary>
    /// DisplaySubTextにあるDisplaySubAmountをSubAmountButton内で使うための変数
    /// </summary>
    public Action<int> SubDisplay_ = null;
    /// <summary>
    /// DisplayGradeImageにあるDisplayGradeをSubAmountButton内で使うための変数
    /// </summary>
    public Action<bool,int> DisplayGrade_ = null;
    /// <summary>
    /// GamachanRendererChangeにあるEmotionをSubAmountButton内で使うための変数
    /// </summary>
    public Action<int> GamaEmotionChange_ = null;
    /// <summary>
    /// 外部のクラスにあるレジの商品の値段やトレイに入れた金額を表示させるテキストUIをSubAmountButton内で使うための変数
    /// </summary>
    public Action<bool> SetActiveRegisterInputAndProductUI_ = null;
    /// <summary>
    /// DisplaySubTextにあるSetActiveSubTextをSubAmountButton内で使うための変数
    /// </summary>
    public Action<bool> SetActiveSub_ = null;
    /// <summary>
    /// DisplayGradeImageにあるSetActiveGradesをSubAmountButton内で使うための変数
    /// </summary>
    public Action<bool> SetActiveGrade_ = null;
    /// <summary>
    /// DisplayComboにあるSetActiveComboImageをSubAmountButton内で使うための変数
    /// </summary>
    public Action<bool> SetActiveCombo_ = null;

    [SerializeField] private DisplayAboutProduct DisplayProduct_ = null;

    [SerializeField] private GamachanRendererChange RendererChange_ = null;

    [SerializeField] private ChooseProducts Products_ = null;

    [SerializeField] private Tray Tray_ = null;

    [SerializeField] private float DelayTime_ = 0;

    private int Sub_ = 0;

    private int Combo_ = 0;

    private bool IsJudge_ = false;

    void Start()
    {
        SetActiveButton(false);
        Products_.SetActiveRegisterUI_ += SetActiveButton;
    }

    public void Deside()
    {
        if (IsJudge_) return;
        AudioManager.Instance.PlaySE(AudioManager.Instance.SE[6]);
        StartCoroutine(Judge());
    }

    IEnumerator Judge()
    {
        IsJudge_ = true;

        GameStateChangeCycle_?.Invoke();

        SetActiveSub_?.Invoke(true);

        Settlement();

        yield return new WaitForSeconds(DelayTime_);

        SetActiveGrade_?.Invoke(true);

        int gradeNum = JudgeNum();

        DisplayGrade_?.Invoke(true,gradeNum);

        AnythingData.ChangeGrade(gradeNum);

        Displaycombo();

        yield return new WaitForSeconds(DelayTime_);

        if(RendererChange_.ModeChack())
        {
            AnythingData.anotherbonus.Golden++;
        }

        AllSetActive(false);
        DisplayGrade_?.Invoke(false, gradeNum);
        SetActiveButton(false);

        GamaEmotionChange_?.Invoke(0);

        GameStateChangeCycle_?.Invoke();

        IsJudge_ = false;
    }
    void Settlement()
    {
        Sub_ = Tray_.InputMoney - DisplayProduct_.ProductPrice;

        int sub = Sub_ < 0 ? 0 : Sub_;

        SubDisplay_?.Invoke(sub);
    }
    int JudgeNum()
    {
        AnythingData.AddChangeMoney(Sub_);
        if(Sub_<0)
        {
            GamaEmotionChange_?.Invoke(2);
            AudioManager.Instance.PlaySE(AudioManager.Instance.SE[15]);
            Combo_ = 0;
            return 1;
        }
        if(Sub_ <= 500)
        {
            Combo_++;
            AnythingData.AddComboBonus(Combo_);
            AudioManager.Instance.PlaySE(AudioManager.Instance.SE[8]);
            GamaEmotionChange_?.Invoke(1);
            return 5;
        }
        else if(Sub_ >= 501 && Sub_ <= 750)
        {
            Combo_++;
            AnythingData.AddComboBonus(Combo_);
            AudioManager.Instance.PlaySE(AudioManager.Instance.SE[9]);
            GamaEmotionChange_?.Invoke(0);
            return 4;
        }
        else if(Sub_ >= 751 && Sub_ <= 1000)
        {
            Combo_++;
            AnythingData.AddComboBonus(Combo_);
            AudioManager.Instance.PlaySE(AudioManager.Instance.SE[10]);
            GamaEmotionChange_?.Invoke(0);
            return 3;
        }
        else
        {
            Combo_ = 0;
            AudioManager.Instance.PlaySE(AudioManager.Instance.SE[11]);
            GamaEmotionChange_?.Invoke(2);
            return 2;
        }
    }

    void Displaycombo()
    {
        if (Combo_ <= 0) return;

        if (Combo_ % 3 != 0) return;

        int comboImageNum = Combo_ / 3;

        AudioManager.Instance.PlaySE(AudioManager.Instance.SE[14]);

        SetActiveCombo_?.Invoke(true);

        ComboDisplay_?.Invoke(comboImageNum);
    }

    void AllSetActive(bool active)
    {
        SetActiveSub_?.Invoke(active);
        SetActiveGrade_?.Invoke(active);
        SetActiveCombo_?.Invoke(active);
        SetActiveRegisterInputAndProductUI_?.Invoke(active);
    }

    public void SetActiveButton(bool active)
    {
        this.gameObject.SetActive(active);
    }
}
