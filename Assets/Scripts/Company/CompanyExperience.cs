using UnityEngine;

public class CompanyExperience
{
    private int _level = 1;
    private int _currentXP = 0;
    private int _skillPoints = 0;

    public int Level => _level;
    public int CurrentXP => _currentXP;
    public int SkillPoints => _skillPoints;

    public CompanyExperience(int initialLevel, int initialXP, int initialSkillPoints)
    {
        _level = initialLevel;
        _currentXP = initialXP;
        _skillPoints = initialSkillPoints;
    }

    public void AddExperience(int amount)
    {
        if (amount <= 0) return;
        _currentXP += amount;
        CheckLevelUp();
    }

    public bool SpendSkillPoints(int amount)
    {
        if (amount > _skillPoints) return false;
        _skillPoints -= amount;
        return true;
    }

    public int GetXPForNextLevel()
    {
        // TODO: Implement a more complex XP curve
        return 100 * _level;
    }

    private void CheckLevelUp()
    {
        while (_currentXP >= GetXPForNextLevel())
        {
            _currentXP -= GetXPForNextLevel();
            _level++;
            _skillPoints += 3; // TODO: Make a skill point table or calculation based on level
        }
    }
}
