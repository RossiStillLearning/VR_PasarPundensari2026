using UnityEngine;
using UnityEngine.UI;

public class BeliMakanan : MonoBehaviour
{
    [Header("Pengaturan Harga")]
    // Tambahan: Variabel ini akan muncul di Inspector, bisa diisi harga yang berbeda tiap makanan
    public int hargaMakanan = 1000; 

    [Header("UI & Objek")]
    public GameObject popupGagal; 
    public GameObject objekMakanan3D; 
    public GameObject menuYangHarusDitutup; 

    [Header("Efek Layar (HUD)")]
    public GameObject popupMakananHUD;  
    public Image ikonMakananHUD;        
    public Sprite gambarMakananIni;     

    public void LakukanTransaksi()
    {
        // UBAH: Cek apakah koin pemain CUKUP untuk membayar harga makanan ini
        if (ManajerKoin.totalKoin >= hargaMakanan)
        {
            // 1. Kurangi koin sesuai dengan harga makanan tersebut
            ManajerKoin.totalKoin -= hargaMakanan;
            
            if (objekMakanan3D != null) objekMakanan3D.SetActive(false); 
            if (menuYangHarusDitutup != null) menuYangHarusDitutup.SetActive(false);
            
            // Kirim gambar makanan ini ke tas inventory
            ManajerInventory.instance.TambahItem(gambarMakananIni, objekMakanan3D);

            // 2. Munculkan popup HUD
            if (popupMakananHUD != null && ikonMakananHUD != null)
            {
                ikonMakananHUD.sprite = gambarMakananIni; 
                popupMakananHUD.SetActive(true); 
                Invoke("TutupPopupHUD", 3f); 
            }
            
            Debug.Log("Pembelian Sukses! Sisa Koin: " + ManajerKoin.totalKoin);
        }
        else
        {
            // Jika koin kurang dari harga makanan, munculkan popup gagal
            if (popupGagal != null) popupGagal.SetActive(true);
            Debug.Log("Koin tidak cukup untuk membeli ini!");
        }
    }

    // Fungsi tambahan untuk mematikan gambar setelah beberapa detik
    void TutupPopupHUD()
    {
        if (popupMakananHUD != null)
        {
            popupMakananHUD.SetActive(false);
        }
    }
}