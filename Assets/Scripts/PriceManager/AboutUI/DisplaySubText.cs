using UnityEngine;
[RequireComponent(typeof(RegisterText))]
public class DisplaySubText : MonoBehaviour
{
    [SerializeField] SubAmountButton Button;

    private RegisterText Text_;

    void Awake()
    {
        Text_ = GetComponent<RegisterText>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetActiveSubText(false);
        Button.SetActiveSub_ = SetActiveSubText;
        Button.SubDisplay_ = DisplaySubAmount;
    }

    void DisplaySubAmount(int amount)
    {
        Text_.UpdateText(amount);
    }

    void SetActiveSubText(bool active)
    {
        Text_.RegisterAmountText_.SetActive(active);
        Text_.RegisterText_.SetActive(active);
    }
}
