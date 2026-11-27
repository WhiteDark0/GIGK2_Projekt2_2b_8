using TMPro;
using UnityEngine;

public class CompanyHUDUpdater : MonoBehaviour
{
    [SerializeField] private TMP_Text _moneyText;

    void Start()
    {
        var state = CompanyManager.Instance.State;

        // Subscribe to state events
        state.finances.OnMoneyChanged += UpdateMoneyText;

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
}
