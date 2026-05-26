using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChapterActivator : MonoBehaviour
{
    [SerializeField] private GameObject chapterButton;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("MainCamera") || other.CompareTag("Player"))
        {
            chapterButton.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("MainCamera") || other.CompareTag("Player"))
        {
            chapterButton.SetActive(false);
        }
    }
}
