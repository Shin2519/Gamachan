using UnityEngine;
using UnityEngine.UI;
public class DisplayCombo : MonoBehaviour
{
    [SerializeField] SubAmountButton Button_ = null;

    [SerializeField] private AnythingSprite Sprite_ = null;

    private Image Image_ = null;

    private const int MaxComboNum_ = 10;

    void Awake()
    {
        Image_ = GetComponent<Image>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Button_.SetActiveCombo_ = SetActiveComboImage;
        Button_.ComboDisplay_ = DisplayCurrentCombo;
        SetActiveComboImage(false);
    }

    void SetActiveComboImage(bool active)
    {
        gameObject.SetActive(active);
    }

    void DisplayCurrentCombo(int comboNum)
    {
        Image_.sprite = Sprite_.GetCombo(Mathf.Min(comboNum - 1, MaxComboNum_));
    }
}
