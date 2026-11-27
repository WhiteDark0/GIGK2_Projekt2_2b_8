using UnityEngine;

public class CompanyFinances
{
    private int _money;
    
    public int Money => _money;

    public CompanyFinances(int initialMoney)
    {
        _money = initialMoney;
    }

    public void AddMoney(int amount)
    {
        if (amount <= 0) return;
        _money += amount;
    }

    public bool SpendMoney(int amount)
    {
        if (amount <= 0 || amount > _money) return false;
        _money -= amount;
        return true;
    }
}
