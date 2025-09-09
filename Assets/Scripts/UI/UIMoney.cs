using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UIMoney : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI moneyLabel;

    private void OnEnable()
    {
        PlayerController.OnMoneyChanged += UpdateMoneyLabel;
    }

    private void OnDisable()
    {
        PlayerController.OnMoneyChanged -= UpdateMoneyLabel;
    }

    private void Start()
    {
        // Ustaw od razu pocz¹tkow¹ wartoœæ
        var player = FindObjectOfType<Player>();
        if (player != null)
            UpdateMoneyLabel(player.money);
    }

    private void UpdateMoneyLabel(float newMoney)
    {
        moneyLabel.text = $"$ {newMoney}";
    }
}
