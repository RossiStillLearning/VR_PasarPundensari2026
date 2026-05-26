using UnityEngine;
using TMPro; // Wajib ditambahkan agar Unity mengenali TextMeshPro

public class TampilKoin : MonoBehaviour
{
    // Ini ibarat document.getElementById()
    public TextMeshProUGUI teksUI; 

    // Fungsi Update berjalan terus-menerus setiap detik (Real-time)
    void Update()
    {
        // Mengecek dan mengubah teks sesuai isi 'dompet' pemain
        if (teksUI != null)
        {
            teksUI.text = "Koin Anda: " + ManajerKoin.totalKoin.ToString();
        }
    }
}