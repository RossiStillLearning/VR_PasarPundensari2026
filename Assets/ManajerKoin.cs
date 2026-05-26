using UnityEngine;

public class ManajerKoin : MonoBehaviour
{
    // Menggunakan 'static' agar variabel ini menjadi Global State
    // Bisa diakses dari script mana pun tanpa perlu ditarik di Inspector!
    public static int totalKoin = 0; 
}