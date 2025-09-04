using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;

public class VehicleListUI : MonoBehaviour
{

    public PlayerController playerController;
    public GameObject vehicleButtonPrefab;
    public Transform listParent;    


    // Start is called before the first frame update
    void Start()
    {
        GenerateList();
    }

    public void GenerateList()
    {
        // wyczyœæ stare przyciski
        foreach (Transform child in listParent)
        {
            Destroy(child.gameObject);
        }

        // stwórz przyciski dla wszystkich pojazdów
        foreach (Vehicle v in playerController.player.vehicles)
        {
            GameObject buttonObj = Instantiate(vehicleButtonPrefab, listParent);
            TextMeshProUGUI text = buttonObj.GetComponentInChildren<TextMeshProUGUI>();
            text.text = v.vehicleName;
            text.text += "\nMiasto: " + v.currentCity?.cityName ?? "Brak miasta";
            text.text += "\n£adunek: " + (v.cargos.Count > 0 ? v.cargos.FirstOrDefault().cargoName : "Brak ³adunku");
            if(v.cargos.Count>1)
            {
                text.text += $"... ({v.cargos.Count} ³adunków)";
            }
            Button btn = buttonObj.GetComponent<Button>();
            btn.onClick.AddListener(() => playerController.SelectVehicle(v));
        }

        playerController.vehiclePanel.SetActive(true);
    }
}
