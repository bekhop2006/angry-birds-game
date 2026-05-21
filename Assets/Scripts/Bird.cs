using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Bird : MonoBehaviour
{
    public enum BirdState { Idle, Thrown, HitSomething }
    public GameObject Parent;
    public Rigidbody2D RigidBody;
    public CircleCollider2D Collider;

    public UnityAction OnBirdDestroyed = delegate { };
    public UnityAction<Bird> OnBirdShot = delegate { };

    public BirdState State { get { return _state; } }

    private BirdState _state;
    private float _minVelocity = 0.05f;
    private bool _flagDestroy = false;

    // Mematikan fungsi physics dan collider dari burung
    void Start()
    {
        RigidBody.bodyType = RigidbodyType2D.Kinematic;
        Collider.enabled = false;
        _state = BirdState.Idle;
    }

    void OnDestroy()
    {
        if (!Application.isPlaying) return;
        if (_state != BirdState.Thrown && _state != BirdState.HitSomething) return;

        OnBirdDestroyed();
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        _state = BirdState.HitSomething;
    }

    void FixedUpdate()
    {
        if (_state == BirdState.Idle &&
            RigidBody.linearVelocity.sqrMagnitude >= _minVelocity)
        {
            _state = BirdState.Thrown;
        }

        if ((_state == BirdState.Thrown || _state == BirdState.HitSomething) &&
            RigidBody.linearVelocity.sqrMagnitude < _minVelocity &&
            !_flagDestroy)
        {
            //Hancurkan gameobject setelah 2 detik
            //jika kecepatannya sudah kurang dari batas minimum
            _flagDestroy = true;
            StartCoroutine(DestroyAfter(2));
        }

    }

    private IEnumerator DestroyAfter(float second)
    {
        yield return new WaitForSeconds(second);
        Destroy(gameObject);
    }

    /// <summary>Places the bird on the slingshot and parents it when the anchor is still valid.</summary>
    public void MoveTo(Vector2 target, GameObject parent)
    {
        Parent = parent;
        transform.position = target;

        if (parent == null || !parent.activeInHierarchy)
        {
            transform.SetParent(null);
            return;
        }

        transform.SetParent(parent.transform, worldPositionStays: true);
        transform.position = target;
    }

    /// <summary>Launches the bird and detaches it from the slingshot transform.</summary>
    public void Shoot(Vector2 velocity, float distance, float speed)
    {
        transform.SetParent(null);
        Collider.enabled = true;
        RigidBody.bodyType = RigidbodyType2D.Dynamic;
        RigidBody.linearVelocity = velocity * speed * distance;
        OnBirdShot(this);
    }

    public virtual void OnTap()
    {
        //Do nothing
    }

}