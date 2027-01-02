using System;
using System.Collections;
using UnityEngine;
/// <summary>
/// トレイに触れたときの処理をするクラス
/// </summary>
public class Tray : MonoBehaviour
{
    public Action<bool> GaugeColorChange_ = null;

    /// <summary>
    /// GamachanRendererChangeにあるModeChangeをTray内で使うための変数
    /// </summary>
    public Action<int> GamaModeChange_ = null;

    /// <summary>
    /// GamachanRendererChangeにあるEmotionをTray内で使うための変数
    /// </summary>
    public Action<int> GamaEmotionChange_ = null;

    /// <summary>
    /// DisplayInputTextで参照しているRegisterTextにあるUpdateTextをここで使うための変数
    /// </summary>
    public Action<int> UpdateText_ = null;

    /// <summary>
    /// Gaugeで一時的に作った関数をここで使うための変数
    /// </summary>
    public Action<float> UpdateGauge_ = null;

    private int InputMoney_ = 0;

    private float GaugeAmount_ = 0;

    private float SaveGaugeAmount_ = 0;

    [SerializeField] private float GaugeDownAmount_ = 0;

    private bool IsGaugeDown_ = false;

    private bool IsGaugeMax_ = false;

    private bool IsGaugeLock_ = false;

    /// <summary>
    /// 外部からInputMoney_を参照したり、InputMoney_の数値をリセットしたときにそれを表示しているUIを更新するためのプロパティ変数
    /// </summary>
    public int InputMoney
    {
        get => InputMoney_;
        set
        {
            InputMoney_ = value;

            UpdateText_?.Invoke(value);
        }
    }

    /// <summary>
    /// 外部からIsGaugeLock_を参照するための変数
    /// </summary>
    public bool IsGaugeLock => IsGaugeLock_;

    /// <summary>
    /// 外部からIsGaugeMax_を参照したり、trueとfalseを切り替えたときにゲージの数値やそれを表示しているUIを制御するためのプロパティ変数
    /// </summary>
    public bool IsGaugeMax
    {
        get => IsGaugeMax_;
        set
        {
            IsGaugeMax_ = value;

            if(value)
            {
                SaveGaugeAmount_ = GaugeAmount_;

                GaugeAmount_ = 1.0f;
                UpdateGauge_?.Invoke(GaugeAmount_);

                GamaModeChange_?.Invoke(2);
                GamaEmotionChange_?.Invoke(0);
            }
            else
            {
                GaugeAmount_ = SaveGaugeAmount_;
                UpdateGauge_?.Invoke(GaugeAmount_);

                GamaModeChange_?.Invoke(1);
                GamaEmotionChange_?.Invoke(0);
            }
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ResetInputMoney();
        GaugeAmount_ = 0;
    }
    /// <summary>
    /// ゲージの数値を足し、満タンになったらガマちゃんのモードや表情、コルーチンを処理する関数
    /// </summary>
    void GaugeUp()
    {
        GaugeAmount_ += 0.01f;

        UpdateGauge_?.Invoke(GaugeAmount_);

        if(GaugeAmount_ >= 1)
        {
            GamaModeChange_?.Invoke(2);
            GamaEmotionChange_?.Invoke(0);
            StartCoroutine(GaugeDown());
            IsGaugeDown_ = true;
        }
    }
    /// <summary>
    /// ゲージが0になるまで減して、減らし終わったらガマちゃんのモードや表情を元に戻すコルーチン
    /// </summary>
    /// <returns></returns>
    IEnumerator GaugeDown()
    {
        GaugeColorChange_?.Invoke(true);

        while (GaugeAmount_ > 0)
        {
            GaugeAmount_ -= GaugeDownAmount_;
            UpdateGauge_?.Invoke(GaugeAmount_);

            yield return null;
        }
        GaugeColorChange_?.Invoke(false);
        GamaModeChange_?.Invoke(1);
        GamaEmotionChange_?.Invoke(0);

        IsGaugeDown_ = false;
    }
    /// <summary>
    /// IsGaugeLock_のtrue、falseを切り替える関数
    /// </summary>
    /// <param name="value">Lockするかどうか(するならtrue、解除するならfalse)</param>
    public void GaugeLock(bool value)
    {
        IsGaugeLock_ = value;
    }

    /// <summary>
    /// InputMoney_を0にして、それを表示するUIを更新する関数
    /// </summary>
    public void ResetInputMoney()
    {
        InputMoney_ = 0;
        UpdateText_?.Invoke(InputMoney_);
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        Coin coin = col.gameObject.GetComponent<Coin>();

        if (coin == null) return;

        InputMoney_ += coin.Yen;//触れた小銭の分追加する

        AnythingData.anotherbonus.CoinBonus += coin.Bonus;

        UpdateText_?.Invoke(InputMoney_);

        if (IsGaugeDown_||IsGaugeMax_||IsGaugeLock_) return;

        GaugeUp();
    }
}
