using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Fusion;
using Fusion.Addons.Physics;

public class Player : NetworkBehaviour
{
    [SerializeField] private float _speed = 5f;
    [SerializeField] private float _jumpForce = 5f;
    [SerializeField] private int _maxLife = 100;
    private int _currentLife;
    
    [SerializeField] private Bullet _bulletPrefab;
    [SerializeField] private Transform _bulletSpawnerTransform;




    private float _horizontalInput;

    private bool _isJumpPressed;
    private bool _isShootPressed;

    private NetworkRigidbody3D _rb;

    
    public override void Spawned()
    {
        _rb = GetComponent<NetworkRigidbody3D>();

        _currentLife = _maxLife;

        if (HasStateAuthority)
        {
            Camera.main.GetComponent<FollowTarget>().SetTarget(this);
        }
    }


    void Update()
    {
        if (!HasStateAuthority)
        {
            return;
        }

        _horizontalInput = Input.GetAxis("Horizontal");

        if(Input.GetKeyDown(KeyCode.Space))
        {
            _isJumpPressed = true;
        }

        if (Input.GetKeyDown(KeyCode.F))
        {
            _isShootPressed = true;
        }

    }

    public override void FixedUpdateNetwork()
    {
        //transform.position += transform.right * (_horizontalInput * _speed * Runner.DeltaTime);
        // Esta es la taza de refresco que se usa en red, no se usa deltaTime sino ticks 
        // Esto se actualiza cuando se actualiza la red, no es el tiempo real de ejecución

        Movement(_horizontalInput);

        if(_isJumpPressed )
        {
            Jump();
            _isJumpPressed=false;
        }

        if (_isShootPressed )
        {
            Shoot();
            _isShootPressed=false;

        }


    }

    void Movement(float xAxis)
    {
        if (xAxis != 0)
        {
            transform.right = Vector3.right * Mathf.Sign(xAxis);

            _rb.Rigidbody.velocity += Vector3.right * (xAxis * _speed * 10 * Runner.DeltaTime);

            if(Mathf.Abs(_rb.Rigidbody.velocity.x) > _speed)
            {
                var velocity = Vector3.ClampMagnitude(_rb.Rigidbody.velocity, _speed);

                velocity.y = _rb.Rigidbody.velocity.y;

                _rb.Rigidbody.velocity = velocity;

            }

        } 
        else
        {
            var velocity = _rb.Rigidbody.velocity;

            velocity.x = 0; 

            _rb.Rigidbody.velocity = velocity;
        }
    }

    void Jump()
    {
        _rb.Rigidbody.AddForce(Vector3.up * _jumpForce, ForceMode.VelocityChange);
    }

    void Shoot()
    {
        Runner.Spawn(_bulletPrefab, _bulletSpawnerTransform.position, _bulletSpawnerTransform.rotation);
    }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    public void RPC_GetDamage(int dmg)
    {
        Local_GetDamage(dmg);
    }

    private void Local_GetDamage(int dmg)
    {
        _currentLife -= dmg;

        if ( _currentLife < 0 )
            Death();
    }


    void Death()
    {
        Debug.Log("Muerteee");

        Runner.Despawn(Object);
    }
}
