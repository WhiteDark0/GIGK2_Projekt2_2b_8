using UnityEngine;

public class CompanyFinances
{
    private int money;
    
    public int Money => money;

    public CompanyFinances(int initialMoney)
    {
        money = initialMoney;
    }

    public void AddMoney(int amount)
    {
        if (amount <= 0) return;
        money += amount;
    }

    public bool SpendMoney(int amount)
    {
        if (amount <= 0 || amount > money) return false;
        money -= amount;
        return true;
    }
}
