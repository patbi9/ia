using UnityEngine;

public class EnemyBaseState : BaseState
{
    protected EnemyFSM OwnerEnemyFsm;
    protected BassEnemy EnemyContext;
    protected Coroutine AttackCoroutine;

    public override void SetFsm(BaseFSM owner)
    {
        OwnerFsm = owner;
        OwnerEnemyFsm = (EnemyFSM)owner;
        EnemyContext = OwnerEnemyFsm.EnemyContext;
    }


    public override void OnEnter()
    {
        EnemyContext.GoToTargetPlayer();
    }
}
