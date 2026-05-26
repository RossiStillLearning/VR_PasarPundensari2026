using UnityEngine;

public class AmbilKoin : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject panelPilihanKoin;
    public GameObject popupBerhasil;
    
    // Tambahan baru: kita masukkan tombol utama ke sini biar bisa dimatikan/dinyalakan
    public GameObject tombolUtama; 

    // 1. Dipanggil saat tombol "Ambil Koin" awal diklik
    public void TampilkanPilihanKoin()
    {
        // Munculkan pilihan koin
        if (panelPilihanKoin != null) panelPilihanKoin.SetActive(true);
        
        // Sembunyikan tombol utama agar tidak menumpuk
        if (tombolUtama != null) tombolUtama.SetActive(false);
        
        // Sembunyikan pesan berhasil (kalau pemain ambil koin untuk kedua kalinya)
        if (popupBerhasil != null) popupBerhasil.SetActive(false);
    }

    // 2. Dipanggil saat salah satu nominal koin (3k, 10k, 15k) dipilih
    public void PilihDanSimpanKoin(int nilai)
    {
        ManajerKoin.totalKoin += nilai; 

        // Tutup panel pilihan koin
        if (panelPilihanKoin != null) panelPilihanKoin.SetActive(false);

        // Munculkan lagi tombol utama supaya siap kalau mau ambil koin lagi nanti
        if (tombolUtama != null) tombolUtama.SetActive(true);

        // Munculkan notifikasi berhasil
        if (popupBerhasil != null) popupBerhasil.SetActive(true);

        // Menjalankan hitung mundur 2 detik untuk menutup tulisan "Berhasil"
        Invoke("TutupPopupBerhasil", 2f);
    }

    // Fungsi otomatis untuk menyembunyikan notifikasi setelah beberapa detik
    private void TutupPopupBerhasil()
    {
        if (popupBerhasil != null) popupBerhasil.SetActive(false);
    }
}