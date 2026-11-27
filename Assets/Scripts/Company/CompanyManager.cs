using UnityEngine;


public class CompanyState
{
    public CompanyFinances finances = new CompanyFinances(1000);
    public CompanyReputation reputation = new CompanyReputation(0);
    public CompanyExperience experience = new CompanyExperience(1, 0, 0);
}
public class CompanyManager : MonoBehaviour
{

    public static CompanyManager Instance { get; private set; }

    private CompanyState _state = new CompanyState();
    public CompanyState State => _state;

    public void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(this.gameObject);
    }
}
