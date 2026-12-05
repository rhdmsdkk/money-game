using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class RevenueManager : MonoBehaviour
{
    [SerializeField] private float ENGINEER_CD = 3f;
    [SerializeField] private float ACCOUNTANT_CD = 5f;
    [SerializeField] private float MANUAL_LABORER_CD = 7f;
    [SerializeField] TextMeshProUGUI _text;

    private MoneyManager _moneyManager;
    [NonSerialized] public readonly Dictionary<string, int> _directory = new();

    private float _balanceMultiplier = 1f;

    private bool hasEng = false;
    private bool hasAcc = false;
    private bool hasMan = false;

    private void Start()
    {
        _moneyManager = FindAnyObjectByType<MoneyManager>();
        UpdateText();
    }

    float engT = 0f;
    float accT = 0f;
    float manT = 0f;
    private void Update()
    {
        engT += Time.deltaTime;
        accT += Time.deltaTime;
        manT += Time.deltaTime;

        if (hasEng && engT >= ENGINEER_CD)
        {
            CollectRevenue(GameManager.ENGINEER);
            engT = 0f;
        }

        if (hasAcc && accT >= ACCOUNTANT_CD)
        {
            CollectRevenue(GameManager.ACCOUNTANT);
            accT = 0f;
        }

        if (hasMan && manT >= MANUAL_LABORER_CD)
        {
            CollectRevenue(GameManager.MANUAL_LABORER);
            manT = 0f;
        }

    }

    private void CalculateBalanceRatio()
    {
        // 2:1:5
        int numEng = hasEng ? _directory[GameManager.ENGINEER] : 0;
        int numAcc = hasAcc ? _directory[GameManager.ACCOUNTANT] : 0;
        int numMan = hasMan ? _directory[GameManager.MANUAL_LABORER] : 0;

        if (hasEng && hasAcc)
        {
            if (numAcc * 1.8 < numEng && numEng < numAcc * 2.2)
            {
                _balanceMultiplier += 0.5f;
            }
            else
            {
                _balanceMultiplier -= 0.5f;
            }
        }

        if (hasMan && hasAcc)
        {
            if (numAcc * 4.8 < numMan && numMan < numAcc * 5.2)
            {
                _balanceMultiplier += 0.5f;
            }
            else
            {
                _balanceMultiplier -= 0.5f;
            }
        }

        if (hasEng && hasMan)
        {
            if (numEng * 2.3 < numMan && numMan < numEng * 2.7)
            {
                _balanceMultiplier += 0.5f;
            }
            else
            {
                _balanceMultiplier -= 0.5f;
            }
        }

        _balanceMultiplier = Mathf.Max(_balanceMultiplier, 1f);
    }

    private void CollectRevenue(string category)
    {
        _moneyManager.AddMoney((int)(_directory[category] * _balanceMultiplier));
    }

    private void UpdateText()
    {
        string res = "";

        foreach (string category in _directory.Keys)
        {
            res += "> " + category + " x" + _directory[category] + "\n";
        }

        _text.text = res;
    }

    public void UpdateDirectory(string category)
    {
        if (_directory.ContainsKey(category))
        {
            _directory[category] += 1;
        }
        else
        {
            _directory.Add(category, 1);
        }

        UpdateText();
        UpdateBools();
        CalculateBalanceRatio();
    }

    private void UpdateBools()
    {
        hasEng = _directory.ContainsKey(GameManager.ENGINEER);
        hasAcc = _directory.ContainsKey(GameManager.ACCOUNTANT);
        hasMan = _directory.ContainsKey(GameManager.MANUAL_LABORER);
    }
}
