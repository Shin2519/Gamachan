using UnityEngine;

public class DisplayRankInUI : MonoBehaviour
{
    [SerializeField] GameObject InputNameUI_ = null;
    [SerializeField] DisplayResult Result_ = null;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Result_.SetActiveRankInUI_ = SetActiveRankInUI;
        SetActiveRankInUI(false);
    }

    public void YesButton()
    {
        SetActiveRankInUI(false);
        InputNameUI_.SetActive(true);
    }

    public void NoButton()
    {
        SetActiveRankInUI(false);
    }

    void SetActiveRankInUI(bool active)
    {
        this.gameObject.SetActive(active);
    }
}
