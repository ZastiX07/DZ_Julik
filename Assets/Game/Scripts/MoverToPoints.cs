using UnityEngine;

public class MoverToPoints : MonoBehaviour
{
    [SerializeField] private Inputer _inputer;
    [SerializeField] private Rigidbody _prefab;
    [SerializeField] private Transform _pointA;
    [SerializeField] private Transform _pointB;
    [SerializeField] private float _speed = 2f;

    private Transform _currentTarget;

    private void Start()
    {
        _prefab.transform.position = _pointA.position;
        _currentTarget = _pointB;
    }

    private void OnEnable()
    {
        _inputer.OnClick += Move;
    }

    private void OnDisable()
    {
        _inputer.OnClick -= Move;
    }

    public void Move()
    {
        _prefab.transform.position = Vector3.MoveTowards(
            _prefab.transform.position,
            _currentTarget.position,
            _speed * Time.deltaTime
        );

        if (Vector3.Distance(_prefab.transform.position, _currentTarget.position) < 0.01f)
        {
            _currentTarget = _currentTarget == _pointB ? _pointA : _pointB;
        }
    }
}