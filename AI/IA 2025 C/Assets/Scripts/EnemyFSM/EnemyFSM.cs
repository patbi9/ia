using UnityEngine;

public class EnemyFSM : BaseFSM
{
    //variables que le pueden importar a los estados del dueño de esta máquina de estados
    private BassEnemy _enemyContext;
    public BassEnemy EnemyContext => _enemyContext;
    
    // se hace override para que esta se ejecute en el start de la máquina de estados

    protected override void InitializeFSM()
    {   
        //se añade al componente, se dice al estado que esta fsm es su dueña, se añade al diccionario
        AddState<RangedState>();
        
        AddState<AreaMeleeAttackState>();
        AddState<DashMeleeAttackState>();
        AddState<UltimateMeleeAttackState>();
    }
    
    protected override BaseState GetInitialState()
    {
        BasicMeleeAttackState initialState = AddState<BasicMeleeAttackState>();
        
        return initialState;
    }
}
