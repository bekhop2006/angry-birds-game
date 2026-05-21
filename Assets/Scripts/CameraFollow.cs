using UnityEngine;

/// <summary>Smoothly pans the camera while a bird is in flight, then returns to the start position.</summary>
public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Vector2 _offset = new Vector2(-2f, 0f);
    [SerializeField] private float _smoothTime = 0.35f;
    [SerializeField] private bool _followXOnly = true;
    [SerializeField] private float _minX = -2f;
    [SerializeField] private float _maxX = 12f;

    private Vector3 _initialPosition;
    private Vector3 _velocity;
    private Transform _target;
    private bool _isFollowing;

    /// <summary>Stores the camera position used when no bird is being followed.</summary>
    void Awake()
    {
        _initialPosition = transform.position;
    }

    /// <summary>Starts following the given transform (typically the shot bird).</summary>
    public void Follow(Transform target)
    {
        _target = target;
        _isFollowing = target != null;
    }

    /// <summary>Stops following and smoothly moves the camera back to its initial position.</summary>
    public void ResetPosition()
    {
        _target = null;
        _isFollowing = false;
    }

    /// <summary>Moves toward the bird or back to the slingshot view when idle.</summary>
    void LateUpdate()
    {
        Vector3 desired = _isFollowing && _target != null
            ? GetFollowPosition(_target.position)
            : _initialPosition;

        transform.position = Vector3.SmoothDamp(
            transform.position,
            desired,
            ref _velocity,
            _smoothTime
        );
    }

    /// <summary>Computes the world position the camera should move toward for a target point.</summary>
    private Vector3 GetFollowPosition(Vector3 targetPosition)
    {
        Vector3 desired = targetPosition + (Vector3)_offset;
        desired.z = _initialPosition.z;

        if (_followXOnly)
            desired.y = _initialPosition.y;

        desired.x = Mathf.Clamp(desired.x, _minX, _maxX);
        return desired;
    }
}
