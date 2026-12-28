using UnityEngine;
/// <summary>
/// ガマちゃんの表情やモードを管理するクラス
/// </summary>
public class GamachanRendererChange : MonoBehaviour
{
    enum GamaState
    {
        None,
        Normal,
        Gold
    }

    [SerializeField] private SubAmountButton Button_ = null;
    [SerializeField] private Tray Tray_ = null;

    [SerializeField] private GamaState State_ = GamaState.None;
    [SerializeField] private Gama_SpriteRenderer Gama_SpriteRenderer;

    private SpriteRenderer GamaRenderer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GamaRenderer = GetComponent<SpriteRenderer>();
        State_ = GamaState.Normal;
        GamaRenderer.sprite = Gama_SpriteRenderer.GetGamaEmotion_Normal(0);
        AudioManager.Instance.PlayBGM(AudioManager.Instance.BGM[0]);
        Button_.GamaEmotionChange_ = Emotion;
        Tray_.GamaModeChange_ = ModeChange;
        Tray_.GamaEmotionChange_ = Emotion;
    }
    /// <summary>
    /// それぞれの状態の時の表情に切り替える関数
    /// </summary>
    /// <param name="emotionNum">何番目の表情にするのか</param>
    void Emotion(int emotionNum)
    {
        switch(State_)
        {
        case GamaState.Normal:
             GamaRenderer.sprite = Gama_SpriteRenderer.GetGamaEmotion_Normal(emotionNum);
             break;
        case GamaState.Gold:
             GamaRenderer.sprite = Gama_SpriteRenderer.GetGamaEmotion_Gold(emotionNum);
             break;
        }
    }
    /// <summary>
    /// ガマちゃんのモードを切り替える関数
    /// </summary>
    /// <param name="modeNum">NormalかGoldか(2ならGold、それ以外ならNormal)</param>
    void ModeChange(int modeNum)
    {
        if(modeNum==2)
        {
            State_ = GamaState.Gold;
            AudioManager.Instance.PlayBGM(AudioManager.Instance.BGM[2]);
        }
        else
        {
            State_ = GamaState.Normal;
            AudioManager.Instance.PlayBGM(AudioManager.Instance.BGM[0]);
        }
    }

    public bool ModeChack()
    {
        return State_ == GamaState.Gold;
    }
}
