using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerController : MonoBehaviour
{
    [Header("Main GameObjects")]
    public Camera playerCamera;
    public Player player;
    public Vehicle selectedVehicle;
    public City selectedCity;
    [Header("UI Scripts")]
    public UIVehicleList uiVehicleList;
    //public UIOrders uiOrders;
    public UIVehiclePanelController uiVehiclePanelController;
    public UICityPanel uiCityPanel;


    [Header("UI Elements")]
    public GameObject vehiclePanel;

    public GameObject orderPanel;

    //public GameObject selectedObject;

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

        if (Input.GetMouseButtonDown(0)) // lewy przycisk myszy
        {
            LeftMouseClick();
        }

        if (Input.GetMouseButtonDown(1))
        {
            RightMouseClick();
        }
        CheckHotKeys();

        if (selectedVehicle != null)
        {

            // podświetl trasę (żółte linie)
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            RaycastHit2D hit2D = Physics2D.Raycast(mousePos, Vector2.zero);
            if (hit2D.collider != null && selectedVehicle.moving==false)
            {
                City city = hit2D.collider?.GetComponent<City>();
                if (city == selectedVehicle.currentCity) return;
                List<Route> path = Pathfinding.FindPath(selectedVehicle.currentCity, city);
                selectedVehicle.HighlightPath(path);
            }
        }
    }

    public void LeftMouseClick()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        RaycastHit2D hit2D = Physics2D.Raycast(mousePos, Vector2.zero);
        if (!EventSystem.current.IsPointerOverGameObject())
        {
            UnselectVehicle();
            UnselectCity();
            if (hit2D.collider != null)
            {
                City city = hit2D.collider?.GetComponent<City>();
                if (city != null) SelectCity(city);
                else if (hit2D.collider.GetComponent<Vehicle>() != null)
                {
                    Vehicle v = hit2D.collider.GetComponent<Vehicle>();
                    SelectVehicle(v);
                }
                else Debug.Log("No city or vehicle clicked");
            }
        }
    }

    public void RightMouseClick()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        RaycastHit2D hit2D = Physics2D.Raycast(mousePos, Vector2.zero);

        if (!EventSystem.current.IsPointerOverGameObject())
        {
            if (hit2D.collider != null)
            {
                City cityClicked = hit2D.collider.GetComponent<City>();
                if (cityClicked != null && selectedVehicle != null)
                {
                    MoveVehicle(cityClicked);
                }
                else Debug.Log("No city or vehicle selected");
            }
            else Debug.Log("Collider not found");
        }
    }

    public void CheckHotKeys()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1) && player.vehicles.Count > 0)
        {
            selectedVehicle = player.vehicles[0];
            Debug.Log("Wybrano pojazd 1");
        }
        if (Input.GetKeyDown(KeyCode.X))
        {
            LocalizationManager.SetLanguage("ENG");
        }
        if (Input.GetKeyDown(KeyCode.C))
        {
            LocalizationManager.SetLanguage("PL");
        }
        if (Input.GetKeyDown(KeyCode.Space))
        {
            GameTimeManager.Instance.Pause();
        }
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            GameTimeManager.Instance.PlayNormal();
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            GameTimeManager.Instance.Play2x();
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            GameTimeManager.Instance.Play4x();
        }
    }

    public void UnselectCity()
    {
        selectedCity = null;
        uiCityPanel.HideCityPanel();
    }

    public void SelectCity(City city)
    {
        selectedCity = city;
        selectedCity.cityClicked.MouseDown();
        uiCityPanel.ShowCityPanel(selectedCity);

    }


    public void UnselectVehicle()
    {
        if (selectedVehicle != null)
        {
            selectedVehicle = null;
            //vehiclePanel.SetActive(false);
            vehiclePanel.GetComponent<UIVehiclePanelController>().HidePanel();
        }
    }

    public void SelectVehicle(Vehicle v)
    {
        if (selectedVehicle!=v) selectedVehicle = v;
        else selectedVehicle = null;
        vehiclePanel.SetActive(true);
        Debug.Log("Wybrano pojazd: " + v.vehicleName);
        uiVehiclePanelController.ShowVehicle(selectedVehicle);
    }

    public void MoveVehicle(City destinationCity)
    {
        if (selectedVehicle == null)
        {
            Debug.Log("Brak wybranego pojazdu!");
            return;
        }
        if(destinationCity == selectedVehicle.currentCity)
        {
            Debug.Log("Pojazd jest ju� w tym miescie!");
            return;
        }
        selectedVehicle.SetPath(Pathfinding.FindPath(selectedVehicle.currentCity, destinationCity), selectedVehicle.currentCity, destinationCity);
        UIVehicleList.Instance.GenerateList();
    }


}
