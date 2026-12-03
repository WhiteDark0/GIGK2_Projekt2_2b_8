using TMPro;
using UnityEngine;

public class CompanyHUDUpdater : MonoBehaviour
{
    [SerializeField] private TMP_Text _moneyText;
    [SerializeField] private TMP_Text _levelText;
    [SerializeField] private TMP_Text _dateText;
    [SerializeField] private TMP_Text _clockText;

    void Start()
    {
        var state = CompanyManager.Instance.State;
        var time = TimeManager.Instance.CurrentTime;

        // Subscribe to state events
        state.finances.OnMoneyChanged += UpdateMoneyText;
        state.experience.OnLevelChanged += UpdateLevelText;
        time.OnTimeChanged += HandleTimeChanged;
        time.OnDayChanged += HandleDayChanged;

        RefreshAllUI();
    }

    private void OnDestroy()
    {
        if (CompanyManager.Instance != null)
        {
            var state = CompanyManager.Instance.State;
            state.finances.OnMoneyChanged -= UpdateMoneyText;
            state.experience.OnLevelChanged -= UpdateLevelText;
        }

        if (TimeManager.Instance != null)
        {
            var time = TimeManager.Instance.CurrentTime;
            time.OnTimeChanged -= HandleTimeChanged;
            time.OnDayChanged -= HandleDayChanged;
        }
    }

    public void RefreshAllUI()
    {
        var state = CompanyManager.Instance.State;
        var time = TimeManager.Instance.CurrentTime;

        UpdateMoneyText(state.finances.Money);
        UpdateLevelText(state.experience.Level);
        UpdateDateText(time.GetFormattedDate());
        UpdateClockText(time.GetFormattedTime());
    }

    private void HandleTimeChanged(int hour, int minute)
    {
        var time = TimeManager.Instance.CurrentTime;
        UpdateClockText(time.GetFormattedTime());
    }

    private void HandleDayChanged(int day)
    {
        var time = TimeManager.Instance.CurrentTime;
        UpdateDateText(time.GetFormattedDate());
    }

    private void UpdateMoneyText(int newMoney)
    {
        if (_moneyText == null)
        {
            return;
        }
        _moneyText.text = $"${newMoney}";
    }

    private void UpdateLevelText(int newLevel)
    {
        if (_levelText == null)
        {
            return;
        }
        _levelText.text = $"Level {newLevel}";
    }

    private void UpdateDateText(string newDate)
    {
        if (_dateText == null)
        {
            return;
        }
        _dateText.text = newDate;
    }
    
    private void UpdateClockText(string newTime)
    {
        if (_clockText == null)
        {
            return;
        }
        _clockText.text = newTime;
    }
}
