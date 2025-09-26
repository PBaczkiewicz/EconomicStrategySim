using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;

public class UIVehicleList : MonoBehaviour
{

    public PlayerController playerController;
    public GameObject vehicleButtonPrefab;
    public Transform listParent;   
    public static UIVehicleList Instance;


    // Start is called before the first frame update
    void Start()
    {
        GenerateList();
        Instance = this;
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

            UIVehicleListButton vb = buttonObj.GetComponent<UIVehicleListButton>();
            vb.vehicle = v;
            vb.UpdateText();


            //TextMeshProUGUI text = buttonObj.GetComponentInChildren<TextMeshProUGUI>();

            //UpdateButtonText(text, v);
            //LocalizationManager.OnLanguageChanged += () => UpdateButtonText(text, v);

            Button btn = buttonObj.GetComponent<Button>();
            btn.onClick.AddListener(() => playerController.SelectVehicle(v));
        }

        //playerController.vehiclePanel.SetActive(true);
    }


}
