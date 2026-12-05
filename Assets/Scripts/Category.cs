using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class Category : MonoBehaviour, IPointerClickHandler
{
    private string _category;

    private TextMeshProUGUI _text;
    private RevenueManager _revenueManager;
    private PeopleManager _peopleManager;
    private GameManager _gameManager;

    private void Awake()
    {
        _text = GetComponent<TextMeshProUGUI>();
        _revenueManager = FindAnyObjectByType<RevenueManager>();
        _peopleManager = FindAnyObjectByType<PeopleManager>();
        _gameManager = FindAnyObjectByType<GameManager>();
    }

    public void Init(string category)
    {
        _category = category;
        _text.text = _category;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        Select();
    }

    public void Select()
    {
        _peopleManager.ClearActivePeople();
        _revenueManager.UpdateDirectory(_category);

        if (_text.text == "Recruiter")
        {
            _gameManager.IncreaseSpawnPeopleChance();
        }
    }
}
