using UnityEngine;

public class Inputer : MonoBehaviour
{
    [SerializeField] private MoverToPoints _moverToPoints;

    private void Update()
    {
       PressKey();
    }

    private void PressKey()
    {
        if (Input.GetKey(KeyCode.Space))
            _moverToPoints.Move();
    }
}
