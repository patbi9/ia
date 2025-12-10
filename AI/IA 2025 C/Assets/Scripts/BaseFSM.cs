using System.Collections.Generic;
using System;
using UnityEngine;

public class BaseFSM : MonoBehaviour
{
    //el estado ejecutandose actualmente en la maquina de estado
    private BaseState _currentState;
    
    private Dictionary<Type, BaseState> _states = new Dictionary<Type, BaseState>();
    protected Dictionary<Type, BaseState> States => _states;

    private void FixedUpdate()
    {
        if (!_currentState)
            _currentState.OnFixedUpdate();
    }

    private void Update()
    {
        if (!_currentState)
            _currentState.OnUpdate();
    }

    protected T AddState<T>() where T : BaseState
    {
        T newState = gameObject.AddComponent<T>();
        
        //le dices que esa maquina de estados es su dueña
        newState.SetFsm(this);
        
        _states.Add(typeof(T), newState);
        return newState;
    }

    public void ChangeState<T>() where T : BaseState
    {
        if (!_states.TryGetValue(typeof(T), out var newState))
        {
            Debug.LogError($"GameObject {gameObject.name} has no state of {typeof(T).Name} in their FSM, change state fail :(");
            return;
        }
        //sacamos el current
        _currentState.OnExit();
        //ponemos el nuevo disco
        _currentState = newState;
        //llamamos el onenter del nuevo
        _currentState.OnEnter();
    }

    protected virtual void InitializeFSM()
    {
        //no hace nada
    }
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //hace que el estado inicial sea el actual
        _currentState = GetInitialState();
        if (_currentState == null)
        {
            Debug.LogError($"GameObject {gameObject.name} has no initial state");
        }
        
        _currentState.OnEnter();
        //encargada de la configuracion inicial necesaria para cada maquina de estados
        InitializeFSM();
    }

    protected virtual BaseState GetInitialState()
    {
        return null;
    }

    private void OnGUI()
    {
        string content = _currentState==null? "No current state" : _currentState.StateName;
        GUILayout.Label($"<color=black><size=80>{content}</size></color>");
    }
}
