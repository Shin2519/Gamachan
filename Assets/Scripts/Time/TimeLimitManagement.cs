using UnityEngine;
public class TimeLimitManagement : MonoBehaviour
{
    [SerializeField] private Timelimit Timelimit_ = null;
    [SerializeField] private DisplayTimeText TimeText_ = null;
    [SerializeField] private GameLoopManagement GameLoop_ = null;
    [SerializeField] private DisplayCountDown CountDown_ = null;

    void Start()
    {
        StartCoroutine(CountDown_.CountDown(true));
    }
    // Update is called once per frame
    void FixedUpdate()
    {
        if (!GameLoop_.GameStateCheck()) return;

        Timelimit_.CurrentTime -= Time.fixedDeltaTime;

        TimeText_.UpdateTimeText(Timelimit_.CurrentTime);

        if (Timelimit_.CurrentTime>=3) return;

        StartCoroutine(CountDown_.CountDown(false));
    }
}
