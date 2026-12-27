using UnityEngine;
public class GameLoopManagement : MonoBehaviour
{
    [SerializeField] PoolManagement PoolManagement;
    [Header("ゲームの流れ")]

    [SerializeField] GameState gameState;

    //新しく作成したクラス
    [Header("新しく作成したクラス")]
    [SerializeField] DisplayCountDown CountDown_ = null;
    [SerializeField] DisplayAboutProduct AboutProduct_ = null;
    [SerializeField] DisplayResult Result_ = null;
    [SerializeField] SubAmountButton Button_ = null;
    [SerializeField] ChooseProducts Products_ = null;
    [SerializeField] Tray Tray_ = null;
    [SerializeField] SkillManagement SkillManagement_ = null;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //skillDetail = new SkillDetail(AmountManagement);
        //新しく組んだコード
        CountDown_.GameStateChangeCycle_ = GameStateChange;
        CountDown_.TimeLimitChange_ = TimeLimitChange;
        Products_.GameStateChangeCycle_ = GameStateChange;
        Button_.GameStateChangeCycle_ = GameStateChange;
        AnythingData.DataInitialize();
        PoolManagement.CoinInitialize();
    }

    public bool GameStateCheck()
    {
        if(gameState==GameState.StartCountDownPhase)
        {
            return false;
        }
        if(gameState==GameState.ScorePhase)
        {
            return false;
        }
        return true;
    }

    void GameStateChange()
    {
        switch(gameState)
        {
            case GameState.StartCountDownPhase:
                Products_.SpawnProductButton((int)AnythingData.gradeType);
                gameState = GameState.GoodsSelectPhase;
                break;
            case GameState.GoodsSelectPhase:
                SkillManagement_.ExecuteSkill();
                AboutProduct_.DisplayProduct();
                gameState = GameState.GamaSakePhase;
                break;
            case GameState.GamaSakePhase:
                gameState = GameState.RegisterPhase;
                break;
            case GameState.RegisterPhase:
                Products_.SpawnProductButton((int)AnythingData.gradeType);
                AboutProduct_.ResetProductText();
                SkillManagement_.SkillReset();
                Tray_.ResetInputMoney();
                gameState = GameState.GoodsSelectPhase;
                break;
        }
    }

    void TimeLimitChange()
    {
        if(gameState!=GameState.ScorePhase)
        {
            gameState = GameState.ScorePhase;
            Result_.SetActiveResultCanvas(true);
        }
    }
}
