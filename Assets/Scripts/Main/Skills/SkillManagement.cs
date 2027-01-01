using UnityEngine;
using System.Collections;
using TMPro;
public class SkillManagement : MonoBehaviour
{
    [SerializeField] private GameObject AddText_ = null;
    [SerializeField] private Timelimit TimeLimit_ = null;
    [SerializeField] private Tray Tray_ = null;

    private TextMeshProUGUI Text_ = null;

    void Start()
    {
        Text_ = AddText_.GetComponent<TextMeshProUGUI>();
    }

    public void ExecuteSkill()
    {
        switch(AnythingData.skillState)
        {
        case SkillType.Golden:
             Tray_.IsGaugeMax = true;
                TimeLimit_.SaveTime();
             break;
        case SkillType.NormalLocked:
             Tray_.GaugeLock(true);
                TimeLimit_.SaveTime();
                break;
        case SkillType.AddTime5:
             TimeLimit_.AddTime(5);
             StartCoroutine(DisplayAddTime(5));
             break;
        case SkillType.AddTime7:
             TimeLimit_.AddTime(7);
             StartCoroutine(DisplayAddTime(7));
             break;
        case SkillType.AddTime10:
             TimeLimit_.AddTime(10);
             StartCoroutine(DisplayAddTime(10));
             break;
        }
    }

    public void SkillReset()
    {
        AnythingData.SetSkill(0);
        if(Tray_.IsGaugeMax)
        {
            Tray_.IsGaugeMax = false;
        }
        if(Tray_.IsGaugeLock)
        {
            Tray_.GaugeLock(false);
        }
    }

    IEnumerator DisplayAddTime(int add)
    {
        AddText_.SetActive(true);

        Text_.text = string.Format("+{0}",add);

        yield return new WaitForSeconds(1.0f);

        AddText_.SetActive(false);
    }
}
