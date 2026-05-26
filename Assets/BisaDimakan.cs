using UnityEngine;

public class BisaDimakan : MonoBehaviour
{
    [Header("Benda Setelah Dimakan")]
    public GameObject wujudBekas; // Tempat menaruh Prefab gelas kosong

    private void OnTriggerEnter(Collider objekYangDitabrak)
    {
        // Mengecek apakah benda ini menabrak mulut
        if (objekYangDitabrak.gameObject.CompareTag("Mulut"))
        {
            Debug.Log("Nyam nyam! Makanan tertelan, sisa bungkusnya!");
            
            // 1. Sembunyikan wujud makanan utuh
            MeshRenderer kulitMakanan = GetComponent<MeshRenderer>();
            if (kulitMakanan != null) 
            {
                kulitMakanan.enabled = false;
            }

            // 2. Munculkan gelas kosong
            if (wujudBekas != null)
            {
                GameObject bekas = Instantiate(wujudBekas);
                bekas.transform.SetParent(this.transform); 
                
                // Reset posisi agar pas di tengah tangan
                bekas.transform.localPosition = Vector3.zero;
                bekas.transform.localRotation = Quaternion.identity;
                
                
                bekas.transform.localScale = wujudBekas.transform.localScale; 
            }

            // 3. Ubah KTP (Tag) benda di tanganmu menjadi "Sampah"
            gameObject.tag = "Sampah";

            // 4. Matikan sensor makan ini agar tidak ikut tertelan 2x
            this.enabled = false;
        }
    }
}