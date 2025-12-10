using System;
using System.Collections;
using UnityEngine;

public class PatrolState : BaseState
{
    void Awake()
    {
        stateName = "Patrol";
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
        OwnerFsm.ChangeState<ChaseState>();
        yield break;
    }
}
