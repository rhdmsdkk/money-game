using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private SpendManager _spendManager;
    private MoneyManager _moneyManager;

    private int _milestone = 0;
    private bool _spawnEventsRandomly = false;

    private void Start()
    {
        _spendManager = FindAnyObjectByType<SpendManager>();
        _moneyManager = FindAnyObjectByType<MoneyManager>();

        _spendManager.SpawnSpendOption(INIT);
    }

    #region Events
    float t = 0f;
    float _checkMoneyInterval = 0f;

    float i = 0f;
    float _randomSpawnInterval = 4f;
    private void Update()
    {
        t += Time.deltaTime;
        i += Time.deltaTime;

        if (t >= _checkMoneyInterval)
        {
            CheckMoney();
            t = 0f;
        }

        if (_spawnEventsRandomly && i >= _randomSpawnInterval)
        {
            if (Random.Range(0, 1) == 1)
            {
                SpawnRandomEvent();
            }

            i = 0f;
            _randomSpawnInterval = Random.Range(7f, 12f);
        }
    }

    // check for money milestones
    private void CheckMoney()
    {
        int money = _moneyManager.GetMoney();

        switch(_milestone)
        {
            case 0:
                if (money == 0)
                {
                    MilestoneOne();
                    _checkMoneyInterval = 5f;
                }
                break;
            case 1:
                if (money >= 30)
                {
                    MilestoneTwo();
                }
                break;
            case 2:
                if (money >= 50)
                {
                    MilestoneThree();
                }
                break;
        }
    }

    private void MilestoneOne()
    {
        _spendManager.SpawnSpendOption(MILESTONE_ONE_I);
        _spendManager.SpawnSpendOption(MILESTONE_ONE_II);

        _milestone += 1;
    }

    private void MilestoneTwo()
    {
        _spawnEventsRandomly = true;

        _milestone += 1;
    }

    private void MilestoneThree()
    {
        _spendManager.SpawnSpendOption(MILESTONE_THREE);

        _milestone += 1;
    }

    private void SpawnRandomEvent()
    {
        // TODO: impl
        Debug.Log("spawn random event");
    }
    #endregion

    public static string ENGINEER = "Engineer";
    public static string ACCOUNTANT = "Accountant";
    public static string MANUAL_LABORER = "Manual laborer";

    private static readonly List<string> DEFAULT_CATEGORIES = new()
    {
        ENGINEER,
        ACCOUNTANT,
        MANUAL_LABORER
    };

    #region Hardcoded Encounters
    // INIT
    private readonly Mapping INIT = new("Eat food", 10, "Jayden", DEFAULT_CATEGORIES);

    // MILESTONE ONE
    private readonly Mapping MILESTONE_ONE_I = new("Go shopping", 20, "Kirby", DEFAULT_CATEGORIES);
    private readonly Mapping MILESTONE_ONE_II = new("Bike in the park", 4, "Caira", DEFAULT_CATEGORIES);

    // MILESTONE TWO
    private readonly Mapping MILESTONE_THREE = new("Get a golf club membership", 75, "Byron", DEFAULT_CATEGORIES);
    #endregion
}

public class Mapping
{
    public string activity;
    public int cost;

    public string name;

    public List<string> categories;

    public Mapping(string activity, int cost)
    {
        this.activity = activity;
        this.cost = cost;
    }

    public Mapping(string activity, int cost, string name, List<string> categories)
    {
        this.activity = activity;
        this.cost = cost;
        this.name = name;
        this.categories = categories;
    }
}
