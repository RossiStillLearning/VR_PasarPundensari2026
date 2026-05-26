using UnityEngine;

public class TongSampahUI : MonoBehaviour
{
    [Header("Pengaturan Hadiah")]
    public int koinHadiah = 5; 

    public void KlikTombolBuang()
    {
        GameObject sampahDiTangan = GameObject.FindGameObjectWithTag("Sampah");

        if (sampahDiTangan != null)
        {
            // 1. Hancurkan sampahnya
            Destroy(sampahDiTangan);

            // 2. --- TAMBAH KOIN GLOBAL ---
            // Karena pakai "static", kita bisa langsung tambahkan angkanya seperti ini!
            ManajerKoin.totalKoin += koinHadiah;

            Debug.Log("Sukses! Sampah dibuang. Total koin sekarang: " + ManajerKoin.totalKoin);
        }
        else
        {
            Debug.Log("Tidak ada sampah yang bisa dibuang!");
        }
    }
}