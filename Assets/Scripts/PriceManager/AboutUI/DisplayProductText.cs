using UnityEngine;
/// <summary>
/// 選択した商品の値段や「金額」と書いてあるTextを表示させるためのクラス
/// </summary>
[RequireComponent(typeof(RegisterText))]
public class DisplayProductText : MonoBehaviour
{
    private RegisterText Text_ = null;

    [SerializeField]private ChooseProducts ChooseProducts_ = null;
    [SerializeField]private SubAmountButton Button_ = null;

    void Awake()
    {
        Text_ = GetComponent<RegisterText>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ChooseProducts_.SetActiveRegisterUI_ += SetActiveProductText;
        Button_.SetActiveRegisterInputAndProductUI_ += SetActiveProductText;
        SetActiveProductText(false);
    }
    /// <summary>
    /// 選択した商品の値段を表示する関数
    /// </summary>
    /// <param name="amount">選択した商品の値段</param>
    public void DisplayProductAmount(int amount)
    {
        Text_.UpdateText(amount);
    }
    /// <summary>
    /// 選択した商品の値段や「金額」と書いてあるTextの表示・非表示を切り替える関数
    /// </summary>
    /// <param name="active">表示するかどうか(trueなら表示、falseなら非表示)</param>
    public void SetActiveProductText(bool active)
    {
        Text_.RegisterText_.SetActive(active);
        Text_.RegisterAmountText_.SetActive(active);
    }
}
