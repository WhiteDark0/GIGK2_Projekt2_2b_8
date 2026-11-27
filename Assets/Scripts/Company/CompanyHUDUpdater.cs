using TMPro;
using UnityEngine;

public class CompanyHUDUpdater : MonoBehaviour
{
    [SerializeField] private TMP_Text _moneyText;
    [SerializeField] private TMP_Text _levelText;

    void Start()
    {
        var state = CompanyManager.Instance.State;

        // Subscribe to state events
        state.finances.OnMoneyChanged += UpdateMoneyText;
        state.experience.OnLevelChanged += UpdateLevelText;

        RefreshAllUI();
    }

    private void OnDestroy()
    {
        if (CompanyManager.Instance == null) return;

        var state = CompanyManager.Instance.State;

        // Unsubscribe from state events
        state.finances.OnMoneyChanged -= UpdateMoneyText;
    }

    public void RefreshAllUI()
    {
        var state = CompanyManager.Instance.State;

        UpdateMoneyText(state.finances.Money);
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
}
