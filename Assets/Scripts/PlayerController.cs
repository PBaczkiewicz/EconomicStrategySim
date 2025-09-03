using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public Camera playerCamera;
    public Player player;
    public Vehicle selectedVehicle;
    public VehicleListUI vehicleListUI;
    public TextMeshProUGUI selectedVehicleText;
    public UIOrders uiOrders;

    public delegate void MoneyChanged(float newMoney);
    public static event MoneyChanged OnMoneyChanged;

    public void AddMoney(float amount)
    {
        player.money += amount;
        OnMoneyChanged?.Invoke(player.money);
    }

    public void SpendMoney(float amount)
    {
        if (player.money >= amount)
        {
            player.money -= amount;
            OnMoneyChanged?.Invoke(player.money);
        }
    }

    private void Start()
    {
        player = GetComponent<Player>();
        if (player == null) Debug.Log("Nie znaleziono skryptu Player na obiekcie " + gameObject.name);
    }

    void Update()
    {
        // test: wybieranie pojazdu klawiszami (póŸniej zast¹pimy UI)
        if (Input.GetKeyDown(KeyCode.Alpha1) && player.vehicles.Count > 0)
        {
            selectedVehicle = player.vehicles[0];
            Debug.Log("Wybrano pojazd 1");
        }

        if (Input.GetMouseButtonDown(0)) // lewy przycisk myszy
        {
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            RaycastHit2D hit2D = Physics2D.Raycast(mousePos, Vector2.zero);

            if (hit2D.collider != null)
            {
                City cityClicked = hit2D.collider.GetComponent<City>();
                if (cityClicked != null)
                {
                    OnCityClicked(cityClicked);
                }
            }
        }
    }

    public void SelectVehicle(Vehicle v)
    {
        selectedVehicle = v;
        Debug.Log("Wybrano pojazd: " + v.vehicleName);
        selectedVehicleText.text = v.vehicleName;
    }

    public void OnCityClicked(City city)
    {
        if (selectedVehicle != null)
        {
            selectedVehicle.SetPath(selectedVehicle.transform.position, city);//.transform.position);
            
        }
        else
        {
            Debug.Log("Brak wybranego pojazdu!");
        }
    }

}
