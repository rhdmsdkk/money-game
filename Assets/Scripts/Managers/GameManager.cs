using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private SpendManager _spendManager;
    private MoneyManager _moneyManager;
    private PeopleManager _peopleManager;

    private int _milestone = 0;
    private bool _spawnEventsRandomly = false;
    private bool _spawnPeopleRandomly = false;
    private float _spawnPeopleChance = 0f;

    private void Start()
    {
        _spendManager = FindAnyObjectByType<SpendManager>();
        _moneyManager = FindAnyObjectByType<MoneyManager>();
        _peopleManager = FindAnyObjectByType<PeopleManager>();

        _spendManager.SpawnSpendOption(INIT);
    }

    #region Events
    float t = 0f;
    float _checkMoneyInterval = 0f;

    float i = 0f;
    float _randomSpawnInterval = 4f;

    float n = 0f;
    float _randomPeopleInterval = 4f;
    private void Update()
    {
        t += Time.deltaTime;
        i += Time.deltaTime;
        n += Time.deltaTime;

        if (t >= _checkMoneyInterval)
        {
            CheckMoney();
            t = 0f;
        }

        if (_spawnEventsRandomly && i >= _randomSpawnInterval)
        {
            if (Random.Range(0, 2) == 1)
            {
                SpawnRandomEvent();
            }

            i = 0f;
            _randomSpawnInterval = Random.Range(4f, 7f);
        }

        if (_spawnPeopleRandomly && n >= _randomPeopleInterval)
        {
            if (Random.Range(0f, 1f) <= _spawnPeopleChance)
            {
                SpawnRandomPerson();
            }

            n = 0f;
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
                if (money >= 10)
                {
                    MilestoneTwo();
                }
                break;
            case 2:
                if (money >= 25)
                {
                    MilestoneThree();
                }
                break;
            case 3:
                if (money >= 100)
                {
                    MilestoneFour();
                }
                break;
            case 4:
                if (money >= 10000)
                {
                    MilestoneFive();
                }
                break;
            case 5:
                if (money >= 1000000)
                {
                    MilestoneSix();
                }
                break;
        }
    }

    private void MilestoneOne()
    {
        _spendManager.AddToQueue(MILESTONE_ONE_I);
        _spendManager.AddToQueue(MILESTONE_ONE_II);

        _milestone += 1;
    }

    private void MilestoneTwo()
    {
        _spawnEventsRandomly = true;

        _milestone += 1;
    }

    private void MilestoneThree()
    {
        _spendManager.AddToQueue(MILESTONE_THREE);

        _milestone += 1;
    }

    private void MilestoneFour()
    {
        RANDOM_ACTIVITIES.AddRange(RANDOM_ACTIVITIES_TIER_1);

        _spawnPeopleRandomly = true;
        _spendManager.AddToQueue(RECRUITER_ONE);

        _milestone += 1;
    }

    private void MilestoneFive()
    {
        RANDOM_ACTIVITIES.AddRange(RANDOM_ACTIVITIES_TIER_2);

        _spendManager.AddToQueue(RECRUITER_TWO);
        _spendManager.AddToQueue(RECRUITER_TWO_I);

        _milestone += 1;
    }

    private void MilestoneSix()
    {
        RANDOM_ACTIVITIES.AddRange(RANDOM_ACTIVITIES_TIER_3);

        _milestone += 1;
    }

    private void SpawnRandomEvent()
    {
        Mapping mapping;

        string activity = RANDOM_ACTIVITIES.Keys.ElementAt(Random.Range(0, RANDOM_ACTIVITIES.Keys.Count));
        int cost = RANDOM_ACTIVITIES[activity];

        float chance = Random.Range(0f, 1f);
        if (chance < 0.33f)
        {
            string name = RANDOM_NAMES.ElementAt(Random.Range(0, RANDOM_NAMES.Count));
            mapping = new(activity, cost, name, DEFAULT_CATEGORIES);
        }
        else
        {
            mapping = new(activity, cost);
        }

        _spendManager.SpawnSpendOption(mapping);
    }

    private void SpawnRandomPerson()
    {
        string name = RANDOM_NAMES.ElementAt(Random.Range(0, RANDOM_NAMES.Count));
        Mapping mapping = new("", 1, name, DEFAULT_CATEGORIES);
        _peopleManager.SpawnPeople(mapping);
    }
    #endregion

    #region Helpers
    public void IncreaseSpawnPeopleChance()
    {
        _spawnPeopleChance += 0.2f;
    }
    #endregion

    public static string ENGINEER = "Engineer";
    public static string ACCOUNTANT = "Accountant";
    public static string MANUAL_LABORER = "Manual laborer";
    public static string RECRUITER = "Recruiter";

    private static readonly List<string> DEFAULT_CATEGORIES = new()
    {
        ENGINEER,
        ACCOUNTANT,
        MANUAL_LABORER
    };

    private static readonly List<string> RECRUITER_CATEGORY = new()
    {
        RECRUITER
    };

    #region Hardcoded Encounters
    // INIT
    private readonly Mapping INIT = new("Eat food", 10, "Jayden", DEFAULT_CATEGORIES);

    // MILESTONE ONE
    private readonly Mapping MILESTONE_ONE_I = new("Go shopping", 20, "Kirby", DEFAULT_CATEGORIES);
    private readonly Mapping MILESTONE_ONE_II = new("Bike in the park", 4, "Solo", DEFAULT_CATEGORIES);

    // MILESTONE TWO
    private readonly Mapping MILESTONE_THREE = new("Get a golf club membership", 75, "Byron", DEFAULT_CATEGORIES);

    // RECRUITER
    private readonly Mapping RECRUITER_ONE = new("Network at a corporate bar", 500, "Eliza", RECRUITER_CATEGORY);
    private readonly Mapping RECRUITER_TWO = new("Establish a monopoly", 15000, "Warden", RECRUITER_CATEGORY);
    private readonly Mapping RECRUITER_TWO_I = new("Poach a scientist", 17000, "Loren", RECRUITER_CATEGORY);

    // RANDOM ATTRIBUTES
    private readonly HashSet<string> RANDOM_NAMES = new()
    {
        "Caira",
        "Alexie",
        "Olando",
        "Izzy",
        "Bob",
        "Durley",
        "Irene",
        "Anna",
        "Young",
        "Melusine",
        "Nelly",
        "Jane",
        "Charlie",
        "Ben",
        "Ranni",
        "Zeke",
        "OG",
        "Tao",
        "Jenny",
        "Ariel",
        "Tim",
        "Gray",
        "Jack",
        "Bill",
        "Cas",
        "Hasan",
        "Case",
        "Ellen",
        "Haru",
        "Miyabi",
        "David",
        "Daniel",
        "Sarah",
        "Jake",
        "Katie",
        "Vanny",
        "Zoe",
        "Trisha",
        "Moses",
        "Alex",
        "Aaron",
        "Hammy",
        "Caitlin",
        "Chen",
        "Manush",
        "Dean",
        "Indy",
        "Maxwell",
        "Sam",
        "Winnie",
        "Jinny",
        "Monet",
        "Tina",
        "Joanna",
        "Giorno",
        "Johnny",
        "Jackie",
        "Del",
        "Idina",
        "India",
        "Chyna",
        "Pluto",
        "Ryan",
        "Kelsey",
        "Abdul",
        "James",
        "Jon",
        "Von",
        "Dave",
        "Janet",
        "Janna",
        "Morgana",
        "Beemo",
        "Liang",
        "Yujin",
        "Olo",
        "Lenny",
        "Benny",
        "Linda",
        "Brian",
        "Fring",
        "Wallace",
        "Mike",
        "Rihanna",
        "Bran",
        "Bren",
        "Fran",
        "Richard",
        "Billie",
        "Nicole",
        "Jean",
        "Qing",
        "Amina",
        "Ammuna",
        "Cival",
        "Dango",
        "Leyla",
        "Imara",
        "Niu",
        "Mouse",
        "Yolanda",
        "Xavier",
        "Pacal",
        "Bibo",
        "Chuyi",
        "Jaleh",
        "Nayla",
        "Davy",
        "Pania",
        "Megan",
        "Cheven",
        "Frank",
        "Hank",
        "Lee",
        "Pong",
        "Robert",
        "Teddy",
        "James",
        "Larry",
        "Bird",
        "Sandra",
        "Laura",
        "Lara",
        "Maury",
        "Chris",
        "Christopher",
        "Dillon",
        "Helen",
        "Juria",
        "Harvey",
        "Leo",
        "Layla",
        "Lanta",
        "Francesca",
        "Leonardo",
        "Natalie",
        "Natalia",
        "Bach",
        "North",
        "Jolyne",
        "Jolene",
        "Ana",
        "Isa",
        "Bera",
        "Sachi",
        "Karen",
        "Candy",
        "Harry",
        "Tai",
        "Katheryne",
        "Farid",
        "Polly",
        "Tommy",
        "Jennifer",
        "Brad",
        "Robert",
        "Emily",
        "Riley",
        "Rylee",
        "Franco",
        "Isabella",
        "Michael",
        "Mike",
        "Jojo",
        "Jonathan",
        "Joseph",
        "Paul",
        "Saul",
        "Raul",
        "Henry",
        "Jasper",
        "Silas",
        "Rell",
        "Yao",
        "Lucy",
        "Piper",
        "Alice",
        "Annie",
        "Gwen",
        "Mary",
        "Kelly",
        "Brittney",
        "Timothy",
        "Seth",
        "Jude",
        "Ron",
        "Aldo",
        "Jace",
        "Elizabeth",
        "Liza",
        "Lisa",
        "Reuben",
        "Danny",
        "Bo",
        "Laney",
        "Jill",
        "Morris",
        "Lorrey",
        "Lori",
        "Mori",
        "Theo",
        "Axel",
        "Owen",
        "Lamel",
        "Ed",
        "Edward",
        "Eddy",
        "Chase",
        "Reed",
        "Claire",
        "Blaire",
        "Pam",
        "Judy",
        "Leviticus",
        "June",
        "Jade",
        "Fish",
        "Hunter",
        "Alexa",
        "Jun",
        "Joon",
        "Alex",
        "Dylan",
        "Charles",
        "Ralph",
        "Jackson",
        "Dev",
        "Lina",
        "Molina",
        "Belina",
        "Frida",
        "Arthur",
        "Hudson",
        "Amy",
        "Darrel",
        "Meryll",
        "Joe",
        "Noel",
        "Melody",
        "Rebecca",
        "Ori",
        "Moana",
        "Bella",
        "Jaylen",
        "Jordan",
        "Anthony",
        "Tony",
        "Hughie",
        "Jamal",
        "Lexus",
        "Mob",
        "Armani",
        "Finn",
        "Flynn",
        "Flint",
        "Darren",
    };

    private Dictionary<string, int> RANDOM_ACTIVITIES = new()
    {
        {"See a movie",  15 },
        {"Buy flowers", 12 },
        {"Get a haircut", 50 },
        {"Drink coffee", 8 },
        {"Drive to the  beach", 35 },
        {"Work out at the gym", 27 },
        {"Make a cocktail", 14 },
        {"Ice cream", 7 },
        {"Support the girl scouts", 25 },
        {"Donate to a good cause", 40 },
        {"Try a fancy vegetable", 18 },
        {"Dip a toe in a pond", 9 },
        {"Visit the cobbler", 40 },
        {"Do laundry", 4 },
        {"Order delivery food", 30 },
        {"Subscribe to a news site", 15 },
        {"Rent a movie", 5 },
        {"Adopt a cat", 50 },
        {"Set up a fish tank", 60 },
        {"See the doctor", 60 },
        {"Play pickleball", 12 },
        {"Pick up art supplies", 42 },
        {"Thrift", 27 },
        {"Start a new book", 17 },
        {"Attend a pottery class", 40 }
    };

    private readonly Dictionary<string, int> RANDOM_ACTIVITIES_TIER_1 = new()
    {
        {"Go boating", 150 },
        {"Skydive", 110 },
        {"Sign a lease", 400 },
        {"Engrave a necklace charm", 140 },
        {"Attend a conference", 75 },
        {"Get a cosmetic procedure", 600 },
        {"Invest in the stock market", 500 },
        {"Join a climbing gym", 200 },
        {"Replace an old PC part", 650 },
        {"Attend a concert", 575 },
        {"Fly to Paris", 800 },
        {"Explore the city", 110 }
    };

    private readonly Dictionary<string, int> RANDOM_ACTIVITIES_TIER_2 = new()
    {
        {"Buy a sports car", 91000 },
        {"Fly first class to Kyoto", 17000 },
        {"Book a private jet", 35000 },
        {"Buy a cameo in a movie", 500000 },
        {"Buy a yacht", 150000 },
        {"Put a politician in your pocket", 750000 },
        {"Adopt 10 cockatoos", 17000 },
        {"Install a shark tank", 45000 },
        {"Tame a jaguar", 17000 },
        {"Tour the Mariana Trench", 37000 }
    };

    private readonly Dictionary<string, int> RANDOM_ACTIVITIES_TIER_3 = new()
    {
        {"Buy a moon base", 5000000 },
        {"Buy a mountain", 7000000 },
        {"Buy a country", 1000000000 },
        {"Buy an army", 9000000 }
    };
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
