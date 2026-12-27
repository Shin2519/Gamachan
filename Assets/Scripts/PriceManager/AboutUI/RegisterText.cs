using TMPro;
using UnityEngine;

public class RegisterText : MonoBehaviour
{
    public GameObject RegisterText_ = null;
    public GameObject RegisterAmountText_ = null;

    TextMeshProUGUI RegisterAmountTextTMPro_ = null;

    void Awake()
    {
        RegisterAmountTextTMPro_ = RegisterAmountText_.GetComponent<TextMeshProUGUI>();
    }

    public void UpdateText(int amount)
    {
        RegisterAmountTextTMPro_.text = string.Format("{0}円", amount);
    }
}
