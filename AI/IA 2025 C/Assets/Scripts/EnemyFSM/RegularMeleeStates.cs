using System.Collections;
using UnityEngine;

public class BasicMeleeAttackState : EnemyBaseState
{
    void Awake()
    {
        stateName = "Basic Melee";
    }
    
    public override void OnFixedUpdate()
    {
        //cuando está cerca del rango de ataque, hace el ataque
        Vector3 playerPosition = EnemyContext.GetTargetPlayerPosition;
        if (Utilities.IsObjectInRange(transform.position, playerPosition, EnemyContext.GetAttackRange()))
        {
            //triggereamos el ataque básico solo si no se está ejecutando ya
            if (AttackCoroutine == null)
            {
                AttackCoroutine = StartCoroutine(DoAttack());
            }
        }
    }
    
     private IEnumerator DoAttack()
     {
         //esperamos el tiempo que tardaría el ataque en realizarse
         yield return new WaitForSeconds(1.0f);
         //cuando ya acaba, pasamos al siguiente estado
         OwnerFsm.ChangeState<AreaMeleeAttackState>();
         yield break;
     }    
    
}

public class DashMeleeAttackState : EnemyBaseState
{ 
    void Awake()
    {
        stateName = "Dash Melee";
    }
    
    public override void OnFixedUpdate()
    {
        //cuando está cerca del rango de ataque, hace el ataque
        Vector3 playerPosition = EnemyContext.GetTargetPlayerPosition;
        if (Utilities.IsObjectInRange(transform.position, playerPosition, EnemyContext.GetAttackRange()))
        {
            //triggereamos el ataque básico solo si no se está ejecutando ya
            if (AttackCoroutine == null)
            {
                AttackCoroutine = StartCoroutine(DoAttack());
            }
        }
    }
    
    private IEnumerator DoAttack()
    {
        //esperamos el tiempo que tardaría el ataque en realizarse
        yield return new WaitForSeconds(0.5f);
        //cuando ya acaba, pasamos al siguiente estado
        OwnerFsm.ChangeState<UltimateMeleeAttackState>();
        yield break;
    }    
}

public class AreaMeleeAttackState : EnemyBaseState
{ 
    void Awake()
    {
        stateName = "Area Melee";
    }
    
    public override void OnFixedUpdate()
    {
        //cuando está cerca del rango de ataque, hace el ataque
        Vector3 playerPosition = EnemyContext.GetTargetPlayerPosition;
        if (Utilities.IsObjectInRange(transform.position, playerPosition, EnemyContext.GetAttackRange()))
        {
            //triggereamos el ataque básico solo si no se está ejecutando ya
            if (AttackCoroutine == null)
            {
                AttackCoroutine = StartCoroutine(DoAttack());
            }
        }
    }
    
    private IEnumerator DoAttack()
    {
        //esperamos el tiempo que tardaría el ataque en realizarse
        yield return new WaitForSeconds(2.0f);
        //cuando ya acaba, pasamos al siguiente estado
        OwnerFsm.ChangeState<DashMeleeAttackState>();
        yield break;
    }   
}

public class UltimateMeleeAttackState : EnemyBaseState
{ 
    void Awake()
    {
        stateName = "Ultimate Melee";
    }
    
    public override void OnFixedUpdate()
    {
        //cuando está cerca del rango de ataque, hace el ataque
        Vector3 playerPosition = EnemyContext.GetTargetPlayerPosition;
        if (Utilities.IsObjectInRange(transform.position, playerPosition, EnemyContext.GetAttackRange()))
        {
            //triggereamos el ataque básico solo si no se está ejecutando ya
            if (AttackCoroutine == null)
            {
                AttackCoroutine = StartCoroutine(DoAttack());
            }
        }
    }
    
    private IEnumerator DoAttack()
    {
        //esperamos el tiempo que tardaría el ataque en realizarse
        yield return new WaitForSeconds(3.5f);
        //cuando ya acaba, pasamos al siguiente estado
        OwnerFsm.ChangeState<BasicMeleeAttackState>();
        yield break;
    }   
}