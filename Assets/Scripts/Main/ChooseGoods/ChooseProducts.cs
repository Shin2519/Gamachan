using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
/// <summary>
/// 評価によって生成する商品の数を管理するクラス
/// </summary>
public class ChooseProducts : MonoBehaviour
{
    /// <summary>
    /// レジのUIを表示させる関数をChooseProducts内で使うための変数
    /// </summary>
    public Action<bool> SetActiveRegisterUI_ = null;
    /// <summary>
    /// GameLoopManagementにあるGameStateChangeをChooseProducts内で使うための変数
    /// </summary>
    public Action GameStateChangeCycle_ = null;

    private GameObject ProductButton_ = null;
    [SerializeField] private GameObject ParentPanel_ = null;

    private List<GameObject> DestroyProducts_ = new List<GameObject>(6);

    private HorizontalLayoutGroup layout = null;

    void Start()
    {
        //ResourcesフォルダからGoodsButtonを読み込んで、取得する
        ProductButton_ = (GameObject)Resources.Load("GoodsButton");
        if(ProductButton_==null)
        {
            Debug.LogError("商品選択ボタンがありません");
        }
    }
    public void SpawnProductButton(int gradeNum)
    {
        this.gameObject.SetActive(true);
        switch(gradeNum)
        {
        case 5:
            PerfectSpawnProductButton(gradeNum);
            break;
        case 4:
        case 3:
        case 2:
        case 1:
            MissToGreatSpawnProductButton(gradeNum);
            break;
        }
    }

    void PerfectSpawnProductButton(int count)
    {
        int onceCount = 2;

        int twiceCount = count - onceCount;

        GameObject obj = Instantiate(ParentPanel_,this.gameObject.transform);

        DestroyProducts_.Add(obj);

        for (int i = 0; i < onceCount; i++)
        {
            DestroyProducts_.Add(SpawnProductButtonCycle(ParentPanel_.transform));
        }

        if (obj == null) return;

        for (int i = 0; i < twiceCount; i++)
        {
            DestroyProducts_.Add(SpawnProductButtonCycle(obj.transform));
        }
    }

    void MissToGreatSpawnProductButton(int count)
    {
        layout = ParentPanel_.GetComponent<HorizontalLayoutGroup>();

        DestroyProducts_ = new List<GameObject>(count);
        for(int i = 0;i < count;i++)
        {
            DestroyProducts_.Add(SpawnProductButtonCycle(ParentPanel_.transform));
        }

        if(count == 4)
        {
            layout.padding.left = -360;
        }
    }
    /// <summary>
    /// 商品選択ボタンを生成し、onClickの中に処理を登録する関数
    /// </summary>
    /// <param name="parent">親オブジェクトのtransform</param>
    /// <returns></returns>
    GameObject SpawnProductButtonCycle(Transform parent)
    {
        GameObject buttonObj = Instantiate(ProductButton_, parent);

        if (buttonObj == null) return null;

        Button button = buttonObj.GetComponent<Button>();

        DisplayChooseProduct chooseProduct = buttonObj.GetComponent<DisplayChooseProduct>();

        if (button == null || chooseProduct == null) return null;

        button.onClick.AddListener(() =>
        {
            layout.padding.left = 0;
            AudioManager.Instance.PlaySE(AudioManager.Instance.SE[4]);
            SetActiveRegisterUI_?.Invoke(true);
            AnythingData.InputProductData(chooseProduct.Data);
            for(int i = 0;i < DestroyProducts_.Count;i++)
            {
                Destroy(DestroyProducts_[i]);
            }
            this.gameObject.SetActive(false);
            DestroyProducts_.Clear();
            AnythingData.SetSkill(chooseProduct.SetSkillNum);
            GameStateChangeCycle_?.Invoke();
        });

        return buttonObj;
    }
}
