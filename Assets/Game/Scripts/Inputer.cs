using System;
using UnityEngine;

public class Inputer : MonoBehaviour
{
    public event Action OnClick;

    private void Update()
    {
       PressKey();
    }

    private void PressKey()
    {
        if (Input.GetKey(KeyCode.Space))
            OnClick?.Invoke();
    }
}