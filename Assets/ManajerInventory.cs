using UnityEngine;
using UnityEngine.UI;

public class ManajerInventory : MonoBehaviour
{
    public static ManajerInventory instance;

    [Header("Pengaturan Slot UI")]
    public Image[] slotGambar;
    private bool[] slotTerisi;
    public GameObject[] itemDiSlot; // Menyimpan data objek 3D-nya
    private Image backgroundPanel;

    [Header("Titik Muncul di Tangan")]
    public Transform tanganPemain; // Nanti di Inspector, tarik 'Right Controller' ke kolom ini

    void Awake()
    {
        instance = this;
        backgroundPanel = GetComponent<Image>();
        if (backgroundPanel != null) backgroundPanel.enabled = false;

        if (slotGambar != null)
        {
            slotTerisi = new bool[slotGambar.Length];
            itemDiSlot = new GameObject[slotGambar.Length]; 
            for (int i = 0; i < slotGambar.Length; i++)
            {
                slotGambar[i].enabled = false;
            }
        }
    }

    // Fungsi ini dipanggil oleh script BeliMakanan
    public void TambahItem(Sprite gambarItemBaru, GameObject prefabMakanan)
    {
        for (int i = 0; i < slotGambar.Length; i++)
        {
            if (slotTerisi[i] == false)
            {
                if (backgroundPanel != null) backgroundPanel.enabled = true;
                slotGambar[i].enabled = true; 
                slotGambar[i].sprite = gambarItemBaru;
                slotGambar[i].preserveAspect = true;
                slotGambar[i].color = Color.white;
                slotTerisi[i] = true;
                itemDiSlot[i] = prefabMakanan;
                return;
            }
        }
    }

    public void AmbilItemDariSlot(int index)
    {
        if (slotTerisi[index] == true)
        {
            // Pastikan tanganPemain sudah diisi di Inspector!
            if (itemDiSlot[index] != null && tanganPemain != null) 
            {
                GameObject makananBaru = Instantiate(itemDiSlot[index]);
                
                // 1. LEM KE TANGAN: Jadikan tangan sebagai "Induk" agar makanan selalu ikut ke mana pun tangan pergi
                makananBaru.transform.SetParent(tanganPemain);
                
                // 2. POSISI PAS: Tarik posisinya agar tepat berada di tengah-tengah tangan
                makananBaru.transform.localPosition = Vector3.zero;
                makananBaru.transform.localRotation = Quaternion.identity;
                
                // 3. OBAT PELANGSING: Perkecil skalanya agar tidak jadi raksasa!
                // (Jika masih terlalu besar/kecil, silakan ubah angka 0.1f ini jadi 0.2f atau 0.05f)
                makananBaru.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f); 
                
                // 4. ANTI JATUH: Matikan gravitasi sementara agar gampang dites di PC
                Rigidbody rb = makananBaru.GetComponent<Rigidbody>();
                if (rb != null) rb.isKinematic = true; 
                
                makananBaru.SetActive(true);
            }

            // Kosongkan slot UI tas
            slotGambar[index].enabled = false;
            slotGambar[index].sprite = null;
            slotTerisi[index] = false;
            itemDiSlot[index] = null;
            CekInventoryKosong();
        }
    }

    void CekInventoryKosong()
    {
        bool adaIsi = false;
        foreach (bool isi in slotTerisi) { if (isi) adaIsi = true; }
        if (!adaIsi && backgroundPanel != null) backgroundPanel.enabled = false;
    }
}