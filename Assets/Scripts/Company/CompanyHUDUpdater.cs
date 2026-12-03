using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CompanyHUDUpdater : MonoBehaviour
{
    [SerializeField] private TMP_Text _moneyText;
    [SerializeField] private TMP_Text _levelText;
    [SerializeField] private TMP_Text _dateText;
    [SerializeField] private TMP_Text _clockText;
    [SerializeField] private Image _XPBar;

    [SerializeField] private float _flashInterval = 0.5f;

    private Coroutine _flashCoroutine;

    void Start()
    {
        var state = CompanyManager.Instance.State;
        var time = TimeManager.Instance.CurrentTime;

        // Subscribe to state events
        state.finances.OnMoneyChanged += UpdateMoneyText;
        state.experience.OnLevelChanged += UpdateLevelText;
        state.experience.OnXPChanged += UpdateXPBar;
        time.OnTimeChanged += HandleTimeChanged;
        time.OnDayChanged += HandleDayChanged;
        time.OnTimeCapped += StartFlashingClock;

        RefreshAllUI();
    }

    private void OnDestroy()
    {
        if (CompanyManager.Instance != null)
        {
            var state = CompanyManager.Instance.State;
            state.finances.OnMoneyChanged -= UpdateMoneyText;
            state.experience.OnLevelChanged -= UpdateLevelText;
            state.experience.OnXPChanged -= UpdateXPBar;
        }

        if (TimeManager.Instance != null)
        {
            var time = TimeManager.Instance.CurrentTime;
            time.OnTimeChanged -= HandleTimeChanged;
            time.OnDayChanged -= HandleDayChanged;
            time.OnTimeCapped -= StartFlashingClock;
        }
    }

    public void RefreshAllUI()
    {
        var state = CompanyManager.Instance.State;
        var time = TimeManager.Instance.CurrentTime;

        UpdateMoneyText(state.finances.Money);
        UpdateLevelText(state.experience.Level);
        UpdateXPBar(state.experience.CurrentXP, state.experience.GetXPForNextLevel());
        UpdateDateText(time.GetFormattedDate());
        UpdateClockText(time.GetFormattedTime());

        if (time.IsTimeCapped)
            StartFlashingClock();
        else
            StopFlashingClock();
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
        StopFlashingClock();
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

    private void UpdateXPBar(int currentXP, int xpForNextLevel)
    {
        if (_XPBar == null)
        {
            return;
        }
        _XPBar.fillAmount = (float)currentXP / xpForNextLevel;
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

    private void StartFlashingClock()
    {
        if (_clockText == null) return;

        if (_flashCoroutine == null)
        {
            _flashCoroutine = StartCoroutine(FlashClock());
        }
    }

    private void StopFlashingClock()
    {
        if (_flashCoroutine != null)
        {
            StopCoroutine(_flashCoroutine);
            _flashCoroutine = null;
        }

        if (_clockText != null)
        {
            _clockText.alpha = 1f;
        }
    }

    private IEnumerator FlashClock()
    {
        while (true)
        {
            _clockText.alpha = 0f;
            yield return new WaitForSecondsRealtime(_flashInterval);
            _clockText.alpha = 1f;
            yield return new WaitForSecondsRealtime(_flashInterval);
        }
    }
}
