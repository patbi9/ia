using UnityEngine;

public class IdleState : BaseState
{
    private void OnCollisionEnter(Collision other)
    {
        //checamos la layer a ver si esta en la que hace daño el enemigo
        if (other.gameObject.layer == Constants.Layers.PlayerBulletLayer ||
            other.gameObject.layer == Constants.Layers.PlayerLayer)
        {
            //nos salimos de ese estado y nos vamos al melee
            //OwnerFsm.ChangeState<MeleeState>();
            return;

        }
    }
    
    private void OnTriggerEnter(Collider other)
    {
        //checamos la layer a ver si esta en la que hace daño el enemigo
        if (other.gameObject.layer == Constants.Layers.PlayerBulletLayer ||
            other.gameObject.layer == Constants.Layers.PlayerLayer)
        {
            //nos salimos de ese estado y nos vamos al melee
            //OwnerFsm.ChangeState<MeleeState>();
            return;

        }
    }

    public override void OnFixedUpdate()
    {
        //checar si este enemigo encontró al player
        
    }

    void Awake()
    {
        stateName = "Idle";
    }
}
