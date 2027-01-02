using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class Gauge : MonoBehaviour
{
    private Coroutine ColorCoroutine_ = null;

    [SerializeField] private DisplayCountDown CountDown = null;
    [SerializeField] private Tray Tray_ = null;

    [SerializeField] private GameObject Gauge_ = null;
    [SerializeField] private GameObject GaugeBG_ = null;
    [SerializeField] private float ColorChangeSpeed_ = 1.5f;

    private Image GaugeFill_ = null;
    private Color GaugeColor_ = Color.white;

    private const float MaxAmount_ = 1;
    void Awake()
    {    
        GaugeFill_ = Gauge_.GetComponent<Image>();
        GaugeColor_ = GaugeFill_.color;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GaugeFill_.fillAmount = 0;

        Tray_.UpdateGauge_ = (Amount) =>
        {
            GaugeFill_.fillAmount = Amount / MaxAmount_;
        };

        Tray_.GaugeColorChange_ = SwitchColorChange;

        CountDown.SetActiveUI_ += SetActiveGauge;

        SetActiveGauge(false);
    }

    public void SetActiveGauge(bool active)
    {
        Gauge_.SetActive(active);
        GaugeBG_.SetActive(active);
    }

    void SwitchColorChange(bool isStart)
    {
        if (isStart)
        {
            if (ColorCoroutine_ != null) StopCoroutine(ColorCoroutine_);
            ColorCoroutine_ = StartCoroutine(ColorChangeCoroutine());
        }
        else
        {
            if (ColorCoroutine_ != null)
            {
                StopCoroutine(ColorCoroutine_);
                ColorCoroutine_ = null;
            }
            GaugeFill_.color = GaugeColor_;
        }
    }

    IEnumerator ColorChangeCoroutine()
    {
        // 1. 三原色の初期値をランダムに決める
        float r = Random.Range(0.0f, 1.0f);
        float g = Random.Range(0.0f, 1.0f);
        float b = Random.Range(0.0f, 1.0f);

        // 2. 最初は必ず増え続ける（+1.0f）
        float dirR = 1.0f;
        float dirG = 1.0f;
        float dirB = 1.0f;

        while (true)
        {
            float delta = Time.deltaTime * ColorChangeSpeed_;

            UpdateChannel(ref r, ref dirR, delta);
            UpdateChannel(ref g, ref dirG, delta);
            UpdateChannel(ref b, ref dirB, delta);

            GaugeFill_.color = new Color(r, g, b, GaugeColor_.a);

            yield return null;
        }
    }

    void UpdateChannel(ref float value, ref float dir, float delta)
    {
        value += dir * delta;

        if (value >= 1.0f)
        {
            value = 1.0f;
            dir = -1.0f; 
        }
        else if (value <= 0.0f)
        {
            value = 0.0f;
            dir = 1.0f;
        }
    }
}
