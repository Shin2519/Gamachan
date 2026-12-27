using UnityEngine;
using UnityEngine.UI;

public class DisplayRegisterProductImage : MonoBehaviour
{
    private Image ProductImage = null;

    public Sprite Sprite => ProductImage.sprite;

    void Awake()
    {
        ProductImage = gameObject.GetComponent<Image>();
    }
    public void DisplayProductImage(Sprite product)
    {
        ProductImage.sprite = product;
    }
}
