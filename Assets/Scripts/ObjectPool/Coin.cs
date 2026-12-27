using UnityEngine;
using System;

public class Coin : MonoBehaviour
{
    [SerializeField, Header("初速度")]
    private float v0_;

    [SerializeField, Header("金額")]
    private int Yen_;

    [SerializeField]
    private int Bonus_;

    public int Yen => Yen_;

    public int Bonus => Bonus_;

    Action<Coin> onReturn;
    public void Initialize(Action<Coin> onReturn)
    {
        this.onReturn = onReturn;
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Gamatyan")) return;
        if (col.gameObject.CompareTag("Tray"))
        {
            onReturn?.Invoke(this);
        }
    }
}
