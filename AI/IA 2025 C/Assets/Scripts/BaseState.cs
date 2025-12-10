using UnityEngine;

public class BaseState : MonoBehaviour
{
    
    protected string stateName = "BaseState";
    public string StateName => stateName;

    protected BaseFSM OwnerFsm;

    public virtual void SetFsm(BaseFSM owner)
    {
        OwnerFsm = owner;
        
    }
    
    public virtual void OnEnter()
    {
        Debug.Log($"On Enter: {stateName}");
    }
    
    public virtual void OnUpdate()
    {
        //Debug.Log($"On Update: {stateName}");
    }
    
    public virtual void OnFixedUpdate()
    {
        //Debug.Log($"On Fixed Update: {stateName}");
    }
    
    public virtual void OnExit()
    {
        Debug.Log($"On Exit: {stateName}");
    }
}
