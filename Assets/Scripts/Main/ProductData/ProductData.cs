using UnityEngine;

public readonly struct ProductData
{
    public Sprite Image { get; }
    public int Price { get; }

    public ProductData(Sprite sprite,int price)
    {
        Image = sprite;

        Price = price;
    }
}
