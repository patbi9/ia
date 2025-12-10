//using UnityEditor.VersionControl;
using UnityEngine;

public class PatrollerFSM : BaseFSM
{
    // se hace override para que esta se ejecute en el start de la máquina de estados

    protected override void InitializeFSM()
    {   
        //se añade al componente, se dice al estado que esta fsm es su dueña, se añade al diccionario
        AddState<ChaseState>();
        AddState<AttackState>();
        
    }
    
    
    protected override BaseState GetInitialState()
    {
        PatrolState initialState = AddState<PatrolState>();
        
        return initialState;
    }
}
