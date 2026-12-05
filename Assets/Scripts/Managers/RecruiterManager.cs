using UnityEngine;

public class RecruiterManager : MonoBehaviour
{
    private PeopleManager _peopleManager;
    private RevenueManager _revenueManager;

    private int _numRecruiters = 0;

    private void Start()
    {
        _peopleManager = FindAnyObjectByType<PeopleManager>();
        _revenueManager = FindAnyObjectByType<RevenueManager>();
    }

    private float i = 0f;
    private float _sortInterval = 6f;
    private void Update()
    {
        if (_revenueManager._directory.TryGetValue(GameManager.RECRUITER, out _numRecruiters))
        {
            i += Time.deltaTime;

            if (i >= _sortInterval)
            {
                _peopleManager.AutoSortPerson();
                CheckSortSpeed();

                i = 0f;
            }
        }
    }

    private void CheckSortSpeed()
    {
        switch (_numRecruiters)
        {
            case 2:
                _sortInterval = 4.5f;
                break;
            case 3:
                _sortInterval = 2.5f;
                break;
        }
    }
}
