using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FoodMenuManager : MonoBehaviour
{
    [System.Serializable]
    public class FoodItem
    {
        public string name;
        public Sprite image;
    }

    public List<FoodItem> foodItems;
    public GameObject foodItemPrefab; // Prefab berisi Image + Text
    public Transform foodListContainer; // Parent dari list makanan (content dalam ScrollView misalnya)
    public GameObject menuPanel; // Panel yang berisi daftar makanan
    public Button closeButton;

    private void Start()
    {
        closeButton.onClick.AddListener(HideMenu);
        PopulateMenu();
        HideMenu(); // Sembunyikan dulu di awal
    }

    public void ShowMenu()
    {
        menuPanel.SetActive(true);

        // Optional: Turunkan BGM jika ada
        if (ModalManager.Instance != null && ModalManager.Instance.bgm != null)
        {
            ModalManager.Instance.bgm.FadeToVolume(0.03f, 0.5f);
        }
    }

    public void HideMenu()
    {
        menuPanel.SetActive(false);

        // Naikkan kembali BGM
        if (ModalManager.Instance != null && ModalManager.Instance.bgm != null)
        {
            ModalManager.Instance.bgm.FadeToVolume(0.7f, 0.5f);
        }
    }

    private void PopulateMenu()
    {
        foreach (Transform child in foodListContainer)
        {
            Destroy(child.gameObject);
        }

        foreach (var food in foodItems)
        {
            GameObject item = Instantiate(foodItemPrefab, foodListContainer);
            item.GetComponentInChildren<TextMeshProUGUI>().text = food.name;
            item.GetComponentInChildren<Image>().sprite = food.image;
        }
    }
}
