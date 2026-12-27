using UnityEngine;

public class SkillManagement : MonoBehaviour
{
    [SerializeField] Timelimit TimeLimit_ = null;
    [SerializeField] Tray Tray_ = null;

    public void ExecuteSkill()
    {
        switch(AnythingData.skillState)
        {
        case SkillType.Golden:
             Tray_.IsGaugeMax = true;
             break;
        case SkillType.NormalLocked:
             Tray_.GaugeLock(true);
             break;
        case SkillType.AddTime5:
             TimeLimit_.AddTime(5);
             break;
        case SkillType.AddTime7:
             TimeLimit_.AddTime(7);
             break;
        case SkillType.AddTime10:
             TimeLimit_.AddTime(10);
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
}
