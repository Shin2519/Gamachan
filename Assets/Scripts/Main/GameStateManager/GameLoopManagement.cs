using UnityEngine;
public class GameLoopManagement : MonoBehaviour
{
    [SerializeField] private PoolManagement PoolManagement;
    [Header("ゲームの流れ")]

    [SerializeField] GameState gameState;

    [SerializeField] private GamachanRendererChange GamaRendererChange_ = null;
    [SerializeField] private DisplayAboutProduct AboutProduct_ = null;
    [SerializeField] private SkillManagement SkillManagement_ = null;
    [SerializeField] private DisplayCountDown CountDown_ = null;
    [SerializeField] private ChooseProducts Products_ = null;
    [SerializeField] private SubAmountButton Button_ = null;
    [SerializeField] private DisplayResult Result_ = null;
    [SerializeField] private Timelimit TimeLimit_ = null;
    [SerializeField] private Tray Tray_ = null;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CountDown_.GameStateChangeCycle_ = GameStateChange;
        CountDown_.TimeLimitChange_ = TimeLimitChange;
        Products_.GameStateChangeCycle_ = GameStateChange;
        Button_.GameStateChangeCycle_ = GameStateChange;
        Button_.GamaEmotionChange_ = GamaRendererChange_.Emotion;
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
                TimeLimit_.SaveTime();
                gameState = GameState.GamaSakePhase;
                break;
            case GameState.GamaSakePhase:
                TimeLimit_.AddSpeedBonus();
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
            Result_.SetActiveResultUI(true);
        }
    }

    public bool IsGamachanTouch()
    {
        return gameState==GameState.GamaSakePhase;
    }
}
