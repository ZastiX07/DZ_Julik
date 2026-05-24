using System;
using UnityEngine;

public class AlarmTrigger : MonoBehaviour
{
    public event Action<bool> OnScammerInside;

    private void OnTriggerEnter(Collider other)
    {
        if(other.TryGetComponent(out Scammer scammer))
            OnScammerInside?.Invoke(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out Scammer scammer))
            OnScammerInside?.Invoke(false);
    }
}