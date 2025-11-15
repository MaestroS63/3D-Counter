using System;
using UnityEngine;

public class InputHandler : MonoBehaviour
{
    private const int _interactionButton = 0;

    public event Action InteractionTriggered;

    private void Update()
    {
        if (Input.GetMouseButtonDown(_interactionButton))
            InteractionTriggered?.Invoke();
    }
}