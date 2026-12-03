using UnityEngine;
using UnityEngine.InputSystem;

public class CompanyDebugController : MonoBehaviour
{
#if UNITY_EDITOR || DEBUG
    [SerializeField] private InputActionReference _addMoneyAction;
    [SerializeField] private InputActionReference _incrementLevelAction;
    [SerializeField] private InputActionReference _addXPAction;
    [SerializeField] private int _moneyToAdd = 100;
    [SerializeField] private int _xpToAdd = 50;

    private void OnEnable()
    {
        if (_addMoneyAction != null)
        {
            _addMoneyAction.action.Enable();
            _addMoneyAction.action.performed += OnAddMoneyPerformed;
        }

        if (_incrementLevelAction != null)
        {
            _incrementLevelAction.action.Enable();
            _incrementLevelAction.action.performed += OnIncrementLevelPerformed;
        }

        if (_addXPAction != null)
        {
            _addXPAction.action.Enable();
            _addXPAction.action.performed += OnAddXPPerformed;
        }
    }

    private void OnDisable()
    {
        if (_addMoneyAction != null)
        {
            _addMoneyAction.action.performed -= OnAddMoneyPerformed;
            _addMoneyAction.action.Disable();
        }
        if (_incrementLevelAction != null)
        {
            _incrementLevelAction.action.performed -= OnIncrementLevelPerformed;
            _incrementLevelAction.action.Disable();
        }
        if (_addXPAction != null)
        {
            _addXPAction.action.performed -= OnAddXPPerformed;
            _addXPAction.action.Disable();
        }
    }

    private void OnAddMoneyPerformed(InputAction.CallbackContext context)
    {
        var state = CompanyManager.Instance.State;
        state.finances.AddMoney(_moneyToAdd);
        Debug.Log($"Added {_moneyToAdd} money. New balance: {state.finances.Money}");
    }

    private void OnIncrementLevelPerformed(InputAction.CallbackContext context)
    {
        var state = CompanyManager.Instance.State;
        state.experience.AddExperience(state.experience.GetXPForNextLevel());
        Debug.Log($"Incremented level. New level: {state.experience.Level}");
    }

    private void OnAddXPPerformed(InputAction.CallbackContext context)
    {
        var state = CompanyManager.Instance.State;
        state.experience.AddExperience(_xpToAdd);
        Debug.Log($"Added {_xpToAdd} XP. New XP: {state.experience.CurrentXP}");
    }

#else
    private void Awake()
    {
        // Remove the controller in non-development builds
        Destroy(this);
    }
#endif
}
