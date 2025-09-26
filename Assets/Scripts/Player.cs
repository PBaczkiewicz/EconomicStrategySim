using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public string playerName = "Gracz 1";
    public float money = 10000;

    private int level = 1;
    //public int Level
    //{
    //    get { return level; }
    //    set
    //    {
    //        level = value;
    //    }
    //}
    private int experience = 0;
    public int Experience
    {
        get => experience;
        set
        {
            experience = value;
            CheckLevelUp();
        }

    }

    public PlayerController playerController;
    public List<Vehicle> vehicles = new List<Vehicle>();

    public List<TransportOrder> transportOrders = new List<TransportOrder>();

    private int RequiredExpForNextLevel()
    {
        switch (level)
        {
            case 1: return 1000;
            case 2: return 5000;
            case 3: return 25000;
            case 4: return 100000;
            case 5: return 500000;
            default: return 1000000;
        }
    }

    private void CheckLevelUp()
    {
        // dopóki masz exp na nastêpny level, awansuj
        while (experience >= RequiredExpForNextLevel())
        {
            experience -= RequiredExpForNextLevel();
            level++;
            Debug.Log($"Level up! Nowy poziom: {level}");
        }
    }

    private void Start()
    {
        this.GetComponent<PlayerController>();

        foreach (Vehicle v in vehicles)
        {
            v.owner = this; // przypisanie w³aœciciela do pojazdu
            v.uiVehicleList = FindObjectOfType<UIVehicleList>(); // przypisanie UI pojazdów
        }
    }
}
