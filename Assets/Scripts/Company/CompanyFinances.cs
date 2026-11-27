using System;
using UnityEngine;

public class CompanyFinances
{
    private int _money;

    public int Money => _money;

    public event Action<int> OnMoneyChanged;

    public CompanyFinances(int initialMoney)
    {
        _money = initialMoney;
    }

    public void AddMoney(int amount)
    {
        if (amount <= 0) return;
        _money += amount;
        OnMoneyChanged?.Invoke(_money);
    }

    public bool SpendMoney(int amount)
    {
        if (amount > _money) return false;
        _money -= amount;
        OnMoneyChanged?.Invoke(_money);
        return true;
    }
}
