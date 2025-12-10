using System.Collections;
using UnityEngine;

public class AttackState : BaseState
{
    private void Awake()
    {
        stateName = "Attack";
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
        OwnerFsm.ChangeState<PatrolState>();
    }
}
