using System.Collections;
using UnityEngine;

public class ChaseState : BaseState
{
    private void Awake()
    {
        stateName = "Chase";
    }
    
    public override void OnEnter()
    {
        base.OnEnter();
        StartCoroutine(ChangeState());
    }

    private IEnumerator ChangeState()
    {
        yield return new WaitForSeconds(3.0f);
        
        //le pide a la maquina que cambie a otro estado
        OwnerFsm.ChangeState<AttackState>();
    }
}
