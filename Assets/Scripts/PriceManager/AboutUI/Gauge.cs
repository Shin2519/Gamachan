using UnityEngine;
using UnityEngine.UI;

public class Gauge : MonoBehaviour
{
    [SerializeField] private DisplayCountDown CountDown = null;
    [SerializeField] private Tray Tray_ = null;

    [SerializeField] private GameObject Gauge_ = null;
    [SerializeField] private GameObject GaugeBG_ = null;

    Image GaugeFill_ = null;

    private const float MaxAmount_ = 1;
    void Awake()
    {    
        GaugeFill_ = Gauge_.GetComponent<Image>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GaugeFill_.fillAmount = 0;

        Tray_.UpdateGauge_ = (Amount) =>
        {
            GaugeFill_.fillAmount = Amount / MaxAmount_;
        };

        CountDown.SetActiveUI_ += SetActiveGauge;

        SetActiveGauge(false);
    }

    public void SetActiveGauge(bool active)
    {
        Gauge_.SetActive(active);
        GaugeBG_.SetActive(active);
    }
}
