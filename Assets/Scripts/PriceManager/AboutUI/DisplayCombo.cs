using UnityEngine;
using UnityEngine.UI;
public class DisplayCombo : MonoBehaviour
{
    [SerializeField] SubAmountButton Button_ = null;

    [SerializeField] private GameObject ComboImage_ = null;

    [SerializeField] private UI UI_ = null;

    private Image Image_ = null;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Image_ = GetComponent<Image>();
        Button_.SetActiveCombo_ = SetActiveComboImage;
        Button_.ComboDisplay_ = DisplayCurrentCombo;
    }

    void SetActiveComboImage(bool active)
    {
        ComboImage_.SetActive(active);
    }

    void DisplayCurrentCombo(int comboNum)
    {
        Image_.sprite = UI_.Kindofcombo[comboNum - 1];
    }


}
