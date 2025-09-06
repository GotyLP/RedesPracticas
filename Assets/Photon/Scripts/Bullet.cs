using Fusion;
using Fusion.Addons.Physics;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : NetworkBehaviour
{
    [SerializeField] private float _initialForce;
    [SerializeField] private float _lifeTime;
    [SerializeField] private int _dmg;

    private TickTimer _lifeTimer;


    public override void Spawned()
    {
        var rb = GetComponent<NetworkRigidbody3D>();

        rb.Rigidbody.AddForce(transform.forward * _initialForce, ForceMode.VelocityChange);


        _lifeTimer = TickTimer.CreateFromSeconds(Runner, _lifeTime);
    }

    public override void FixedUpdateNetwork()
    {
        if (!_lifeTimer.Expired(Runner)) return;

        Runner.Despawn(Object);
        
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("choco");

        if (!HasStateAuthority) return;

        if(other.TryGetComponent(out Player player))
        {
            player.RPC_GetDamage(_dmg);
        }

        Debug.Log("choco 2");
        Runner.Despawn(Object);
    }
}
