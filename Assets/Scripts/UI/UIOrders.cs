using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIOrders : MonoBehaviour
{
    [SerializeField] private GameObject orderButtonPrefab;
    [SerializeField] private Transform orderListContainer;


    //private Vehicle selectedVehicle;
    public City city;
    public PlayerController playerController;

    private void Start()
    {
        //if (city == null) { this.gameObject.GetComponent<City>(); }
        if (playerController == null) { playerController = FindObjectOfType<PlayerController>(); }
    }
    public void ShowOrders(City city)
    {

        foreach (Transform child in orderListContainer)
            Destroy(child.gameObject);

        // Dodaj nowe przyciski dla zleceń w mieście
        foreach (TransportOrder order in city.orders)
        {
            GameObject buttonObj = Instantiate(orderButtonPrefab, orderListContainer);
            Button button = buttonObj.GetComponent<Button>();
            TextMeshProUGUI text = buttonObj.GetComponentInChildren<TextMeshProUGUI>();

            text.text = $"{order.orderName} \n {order.payment}$ → {order.cargos[0].destinationCity.cityName}"; //TO DO - poprawić na więcej ładunków

            button.onClick.AddListener(() => SelectOrder(order));
        }
        playerController.orderPanel.SetActive(true);
    }

    private void SelectOrder(TransportOrder order)
    {
        if (playerController.selectedVehicle != null)
        {
            //// Załaduj pierwszy ładunek do auta
            //Cargo2 cargo = order.cargos[0];
            //cargo.vehicle = playerController.selectedVehicle;
            //playerController.selectedVehicle.LoadCargo(cargo);

            //Debug.Log($"Załadowano {cargo.cargoName} do {playerController.selectedVehicle.name}");
        }
    }
}