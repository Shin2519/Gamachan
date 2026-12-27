using UnityEngine;

public class DisplayAboutProduct : MonoBehaviour
{
    [SerializeField] private DisplayRegisterProductImage ProductImage_ = null;
    [SerializeField] private DisplayProductText ProductText_ = null;
    private ProductData Data_ = new();

    public int ProductPrice => Data_.Price;
    public void DisplayProduct()
    {
        Data_ = AnythingData.productData;

        ProductImage_.DisplayProductImage(Data_.Image);

        ProductText_.DisplayProductAmount(Data_.Price);
    }

    public void ResetProductText()
    {
        ProductText_.DisplayProductAmount(0);
    }
}
