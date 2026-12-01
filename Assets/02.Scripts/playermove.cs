using UnityEngine;

public class playerMove : MonoBehaviour
{
    private Rigidbody2D _rigid;
    private Animator _animator;

    [Header("플레이어 이동 속도")]
    [SerializeField] private float _speed = 5f;

    public float Speed => _speed;


    private void Awake()
    {
        _rigid = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
    }


    private void Update()
    {
        Move();
    }


    private void Move()
    {
        float h = Input.GetAxisRaw("Horizontal");

        Vector2 velocity = _rigid.linearVelocity;

        velocity.x = h * _speed;

        _rigid.linearVelocity = velocity;

        _animator.SetInteger("x", (int)h);
    }


    public void IncreaseMoveSpeed(float amount)
    {
        _speed += amount;
    }
}