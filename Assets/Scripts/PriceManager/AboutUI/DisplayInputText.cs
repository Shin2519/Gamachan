using UnityEngine;
/// <summary>
/// レジの入金テキストの表示・非表示とテキストに値段を表示させるクラス
/// </summary>
[RequireComponent(typeof(RegisterText))]
public class DisplayInputText : MonoBehaviour
{
    private RegisterText Text_;

    [SerializeField] private Tray Tray_ = null;
    [SerializeField] private ChooseProducts ChooseProducts_ = null;
    [SerializeField] private SubAmountButton Button_ = null;
    void Awake()
    {
        Text_ = GetComponent<RegisterText>();    
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Tray_.UpdateText_ = Text_.UpdateText;
        ChooseProducts_.SetActiveRegisterUI_ += SetActiveRegisterText;
        ChooseProducts_.SetActiveRegisterUI_ += SetActiveRegisterAmountText;
        Button_.SetActiveRegisterInputAndProductUI_ += SetActiveRegisterText;
        Button_.SetActiveRegisterInputAndProductUI_ += SetActiveRegisterAmountText;
        SetActiveRegisterText(false);
        SetActiveRegisterAmountText(false);
    }
    /// <summary>
    /// レジの「投入金額」と書いてあるテキストの表示・非表示を切り替える関数
    /// </summary>
    /// <param name="active">表示するかどうか(trueなら表示、falseなら非表示)</param>
    public void SetActiveRegisterText(bool active)
    {
        Text_.RegisterText_.SetActive(active);
    }
    /// <summary>
    /// レジの入金テキストの表示・非表示を切り替える関数
    /// </summary>
    /// <param name="active">表示するかどうか(trueなら表示、falseなら非表示)</param>
    public void SetActiveRegisterAmountText(bool active)
    {
        Text_.RegisterAmountText_.SetActive(active);
    }
}
