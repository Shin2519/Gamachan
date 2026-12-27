public static class AnythingData
{
    public struct GradeBonus
    {
        public int Miss;

        public int Bad;

        public int Good;

        public int Great;

        public int Perfect;
    }

    public struct AnotherBonusCount
    {
        public int CoinBonus;

        public int Golden;

        public int ComboBonus;

        public int Speed;
    }

    public static GradeBonus gradecount;

    public static AnotherBonusCount anotherbonus;

    public static SkillType skillState {  get; private set; } = SkillType.None;

    public static ProductData productData {  get; private set; }

    public static GradeType gradeType { get; private set; } = GradeType.Miss;

    public static int TotalChangeMoney { get; private set; } = 0;

    public static void AddChangeMoney(int addChange)
    {
        TotalChangeMoney -= addChange;
    }

    public static void AddComboBonus(int l_combo)
    {
        switch(l_combo)
        {
            case 3:
                anotherbonus.ComboBonus += 100;
                break;
            case 6:
                anotherbonus.ComboBonus += 200;
                break;
            case 9:
                anotherbonus.ComboBonus += 300;
                break;
            case 12:
                anotherbonus.ComboBonus += 400;
                break;
            case >=15:
                anotherbonus.ComboBonus += 500;
                break;
        }
    }
    
    public static void AddSpeedBonus(float l_pasttimer, float l_currenttimer)
    {
        float timer_sub = l_pasttimer - l_currenttimer;

        if(timer_sub <= 15)
        {
            anotherbonus.Speed += 100;
        }
        else if(timer_sub <= 20)
        {
            anotherbonus.Speed += 50;
        }
    }

    public static void DataInitialize()
    {
        gradecount.Perfect = 0;
        gradecount.Great = 0;
        gradecount.Good = 0;
        gradecount.Bad = 0;
        gradecount.Miss = 0;

        TotalChangeMoney = 0;

        anotherbonus.CoinBonus = 0;
        anotherbonus.Golden = 0;
        anotherbonus.ComboBonus = 0;
        anotherbonus.Speed = 0;
    }

    public static void InputProductData(ProductData newData)
    {
        productData = newData;
    }

    public static void ChangeGrade(int gradeNum)
    {
        switch(gradeNum)
        {
        case 1:
             gradeType = GradeType.Miss;
             gradecount.Miss -= 100;
             break;
        case 2:
             gradeType = GradeType.Bad;
             gradecount.Bad += 100;
             break;
        case 3:
             gradeType = GradeType.Good;
             gradecount.Good += 300;
             break;
        case 4:
             gradeType = GradeType.Great;
             gradecount.Great += 1000;
             break;
        case 5:
             gradeType = GradeType.Perfect;
             gradecount.Perfect += 5000;
             break;
        }
    }

    public static void SetSkill(int skillNum)
    {
        switch(skillNum)
        {
        case 0:
             skillState = SkillType.NoSkill;
             break;
        case 1:
             skillState = SkillType.Golden;
             break;
        case 2:
             skillState = SkillType.NormalLocked;
             break;
        case 3:
             skillState = SkillType.AddTime5;
             break;
        case 4:
             skillState = SkillType.AddTime7;
             break;
        case 5:
             skillState = SkillType.AddTime10;
             break;
        default:
             skillState = SkillType.None;
             break;
        }
    }

    public static int TotalScore()
    {
        int totalGradeScore = (gradecount.Perfect + gradecount.Great + gradecount.Good + gradecount.Bad + gradecount.Miss);

        int totalAnotherScore = (anotherbonus.CoinBonus + anotherbonus.Golden + anotherbonus.ComboBonus + anotherbonus.Speed);

        return totalGradeScore + totalAnotherScore + TotalChangeMoney;
    }
}
