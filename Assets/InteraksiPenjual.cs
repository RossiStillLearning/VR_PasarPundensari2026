using UnityEngine;

public class InteraksiPenjual : MonoBehaviour
{
    // Slot untuk meletakkan Canvas Menu Anda
    public GameObject menuWarung;

    // Fungsi ini yang akan dipanggil saat laser mengeklik penjual
    public void TampilkanMenu()
    {
        if (menuWarung != null)
        {
            // Mengubah status menu dari tersembunyi menjadi muncul
            menuWarung.SetActive(true);
            Debug.Log("Penjual disapa, menu ditampilkan!");
        }
    }
}