using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ReliefData", menuName = "Relief/Relief Data")]
public class ReliefData : ScriptableObject
{
    public string title;

    [TextArea(4, 10)]
    public string narrativeText;

    public AudioClip voiceOverClip;
}

