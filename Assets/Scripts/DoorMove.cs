using UnityEngine;

public class MovingDoor : MonoBehaviour
{
    [SerializeField]
    Transform _doorPivot;

    [SerializeField]
    Vector3 _closedPosition;

    [SerializeField]
    Vector3 _openPosition;

    Vector3 _targetPos;

    bool _isOpening;
    bool _isClosing;
    int _speed = 4;

    [SerializeField]
    AnimationCurve _animationCurve;

    // Update is called once per frame
    void Update()
    {
        // only do something if we're opening or closing.
        if (!_isClosing && !_isOpening)
        {
            return;
        }

        if (_isOpening)
        {
            _targetPos = _openPosition;
        }
        else if (_isClosing)
        {
            _targetPos = _closedPosition;
        }

        _doorPivot.transform.localPosition = Vector3.MoveTowards(current: _doorPivot.transform.localPosition, target: _targetPos, maxDistanceDelta: _speed * Time.deltaTime);

        if (Vector3.Distance(a: _doorPivot.transform.localPosition, b: _targetPos) <= 0.001f)
        {
            _isClosing = false;
            _isOpening = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _isOpening = true;
            _isClosing = false;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _isOpening = false;
            _isClosing = true;
        }
    }
}
