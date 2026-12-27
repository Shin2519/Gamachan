using UnityEngine;
using UnityEngine.UI;
public class DisplayGradeImage : MonoBehaviour
{
    [SerializeField] private SubAmountButton Button = null;

    [SerializeField] private GameObject Grades_ = null;
    [SerializeField] private GameObject GradeImage_ = null;
    [SerializeField] private GameObject GradeImageEffect_ = null;

    [SerializeField] private AnythingSprite Sprite_ = null;

    private Image Image_ = null;
    private Image ImageEffect_ = null;

    void Awake()
    {
        Image_ = GradeImage_.GetComponent<Image>();
        ImageEffect_ = GradeImageEffect_.GetComponent<Image>();
    }

    void Start()
    {
        Button.SetActiveGrade_ = SetActiveGrades;
        Button.DisplayGrade_ = DisplayGrade;
        SetActiveGrades(false);
    }

    void DisplayGrade(bool active,int grade = 2)
    {
        if(grade >= 3)
        {
            SetActiveImage(active,grade);
            Image_.sprite = Sprite_.GetGrade(grade - 1);
            ImageEffect_.sprite = Sprite_.GetGradeEfect(grade - 3);
        }
        else
        {
            SetActiveImage(true);
            Image_.sprite = Sprite_.GetGrade(grade - 1);
        }
    }

    void SetActiveGrades(bool active)
    {
        Grades_.SetActive(active);
    }

    void SetActiveImage(bool active,int grade = 2)
    {
        GradeImage_.SetActive(active);
        if (grade <= 2) return;
        GradeImageEffect_.SetActive(active);
    }
}
