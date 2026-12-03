using Assets.Scripts.Time;
using UnityEngine;

public class TimeManager : MonoBehaviour
{
    public static TimeManager Instance { get; private set; }

    [SerializeField] private float _realSecondsPerGameMinute = 2f;
    [SerializeField] private int _dayMinHour = 8;
    [SerializeField] private int _dayMaxHour = 20;

    public GameTime CurrentTime { get; private set; }
    public float TimeScale { get; set; } = 1f;

    private float _minuteTimer;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(this.gameObject);
        CurrentTime = new GameTime(2000, 1, 1, _dayMinHour, _dayMaxHour);
    }

    private void Update()
    {
        if (TimeScale <= 0f || CurrentTime.IsTimeCapped) return;

        _minuteTimer += Time.deltaTime * TimeScale;

        while (_minuteTimer >= _realSecondsPerGameMinute)
        {
            _minuteTimer -= _realSecondsPerGameMinute;
            CurrentTime.AdvanceMinutes(1);

            if(CurrentTime.IsTimeCapped)
            {
                _minuteTimer = 0f;
                break;
            }
        }
    }

    public void EndDay()
    {
        _minuteTimer = 0f;
        CurrentTime.AdvanceDay();
    }
}
