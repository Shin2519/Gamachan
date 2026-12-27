using UnityEngine;
using TMPro;
public class DisplayChooseProduct : MonoBehaviour
{
    [SerializeField] private Goods Goods_ = null;

    [SerializeField] private SkillDescripsion SkillDescripsion_ = null;

    private TextMeshProUGUI PriceText_ = null;

    private DisplayRegisterProductImage Image_ = null;

    private TextMeshProUGUI SkillText_ = null;

    private int SetSkillNum_ = 0;

    private const int GenreNum = 12;

    private const int KindNum = 3;

    private const int SkillNum = 6;

    public int SetSkillNum => SetSkillNum_;

    private ProductData Data_ = new();
    public ProductData Data => Data_;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (!ChildComponentCheck()) return;

        int randomGenre = Random.Range(0, GenreNum);

        int randomKind = Random.Range(0, KindNum);

        int randomSkill = Random.Range(0, SkillNum);

        Image_.DisplayProductImage(Goods_.Genres[randomGenre].Items[randomKind].GoodsSprite);

        PriceText_.text = string.Format("{0}円", Goods_.Genres[randomGenre].Items[randomKind].Amount);

        SkillText_.text = string.Format("{0}", SkillDescripsion_.GetSkillDetail(randomSkill));

        Data_  = new ProductData(Image_.Sprite, Goods_.Genres[randomGenre].Items[randomKind].Amount);

        SetSkillNum_ = randomSkill;
    }

    void OnDestroy()
    {
        Image_.DisplayProductImage(null);

        PriceText_.text = string.Empty;

        SkillText_.text = string.Empty;
    }

    bool ChildComponentCheck()
    {
        PriceText_ = transform.GetChild(0).GetComponent<TextMeshProUGUI>();

        if(PriceText_==null)
        {
            Debug.LogError("値段のTextがない");
            return false;
        }

        Image_ = transform.GetChild(1).GetComponent<DisplayRegisterProductImage>();

        if(Image_==null)
        {
            Debug.LogError("商品のテクスチャを載せるものがない");
            return false;
        }

        SkillText_ = transform.GetChild(2).GetComponent<TextMeshProUGUI>();

        if (SkillText_ == null)
        {
            Debug.LogError("スキルのTextがない");
            return false;
        }

        return true;
    }
}
