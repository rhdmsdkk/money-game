using System.Collections.Generic;
using UnityEngine;

public class SpendManager : MonoBehaviour
{
    [SerializeField] private GameObject _spendOptionPrefab;

    private Queue<Mapping> queue = new();

    private int _numOptions = 0;

    private const float SPAWN_DEFAULT_VALUE = 2f;
    private const float SPAWN_DISTANCE_MULTIPLIER = 40f;

    private void Update()
    {
        if (transform.childCount != _numOptions)
        {
            Reposition();
        }

        if (queue.Count >= 1 && _numOptions < 9)
        {
            SpawnSpendOption(queue.Dequeue());
        }
    }

    public void SpawnSpendOption(Mapping mapping)
    {
        if (_numOptions >= 9)
        {
            return;
        }

        _numOptions += 1;

        Vector3 spendOptionPosition = new(0f, SPAWN_DEFAULT_VALUE - (SPAWN_DISTANCE_MULTIPLIER * (_numOptions - 1)), 0f);
        SpendOption spendOption = Instantiate(_spendOptionPrefab, transform.position + spendOptionPosition, Quaternion.identity, transform).GetComponent<SpendOption>();

        spendOption.Init(mapping);
    }

    public void AddToQueue(Mapping mapping)
    {
        queue.Enqueue(mapping);
    }

    public void Reposition()
    {
        _numOptions -= 1;

        int i = 0;
        foreach (Transform child in transform)
        {
            i += 1;

            Vector3 spendOptionPosition = new(0f, SPAWN_DEFAULT_VALUE - (SPAWN_DISTANCE_MULTIPLIER * (i - 1)), 0f);
            child.position = transform.position + spendOptionPosition;
        }
    }
}
