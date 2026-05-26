using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ChapterData", menuName = "Chapter/Chapter Data")]
public class ChapterData : ScriptableObject
{
    public string title;
    [TextArea] public string narrativeText;
    public AudioClip voiceOverClip;
}

