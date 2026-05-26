using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DebugHeadRotation : MonoBehaviour
{
    void Update() 
    {
    Debug.Log("Y Rot: " + transform.rotation.eulerAngles.y);
    }

}
