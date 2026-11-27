using UnityEngine;
using UnityEngine.InputSystem;

public class CompanyDebugController : MonoBehaviour
{
#if UNITY_EDITOR || DEBUG
    [SerializeField] private InputActionReference _addMoneyAction;
    [SerializeField] private int _moneyToAdd = 100;

    private void OnEnable()
    {
        if (_addMoneyAction == null) return;

        _addMoneyAction.action.Enable();
        _addMoneyAction.action.performed += OnAddMoneyPerformed;
    }

    private void OnDisable()
    {
        if (_addMoneyAction == null) return;
        _addMoneyAction.action.performed -= OnAddMoneyPerformed;
        _addMoneyAction.action.Disable();
    }

    private void OnAddMoneyPerformed(InputAction.CallbackContext context)
    {
        var state = CompanyManager.Instance.State;
        state.finances.AddMoney(_moneyToAdd);
        Debug.Log($"Added {_moneyToAdd} money. New balance: {state.finances.Money}");
    }

#else
    private void Awake()
    {
        // Remove the controller in non-development builds
        Destroy(this);
    }
#endif
}
