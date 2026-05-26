using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class EnableInputSystem : MonoBehaviour
{
    public InputActionAsset inputActions;

    void OnEnable()
    {
        if (inputActions != null)
            inputActions.Enable();
    }
}

