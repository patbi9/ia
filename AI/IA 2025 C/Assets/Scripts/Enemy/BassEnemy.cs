using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent), typeof(SensorySystem))]
public class BassEnemy : MonoBehaviour, IDamageable
{
    //public delegate void EnemyToPlayerCollision(BassEnemy enemy);
    public delegate void InflictDamageHandler(object objectToDamage, int damage);
    
    public static event InflictDamageHandler inflictDamageEvent;
    
    //hp
    [SerializeField] protected int maxHp;
    [SerializeField] protected int currentHp;
    
    //ataque
    [SerializeField] protected int contactDamage;
    [SerializeField] protected int attackDamage;
    [SerializeField] protected float attackRate;
    [SerializeField] protected float attackRange;
    
    [SerializeField] protected float movementSpeed;
    
    protected Senses SensesSystem;

    public Senses GetSensesSystem()
    {
        return SensesSystem;
    }
    
    protected NavMeshAgent NavAgent;
    
    //funcion para que los estados puedan cambiar su posicion objetivo
    public void SetDestination(Vector3 position)
    {
        NavAgent.isStopped = true;
    }
    public void StopMoving()
    {
        NavAgent.destination = transform.position;
    }

    
    private Player _targetPlayer;
    public Vector3 GetTargetPlayerPosition => _targetPlayer.transform.position;

    public void GoToTargetPlayer()
    {
        if (_targetPlayer == null)
        {
            Debug.Log($"El enemigo: {gameObject.name} no tiene target player");
            return;
        }
        NavAgent.destination = _targetPlayer.transform.position;
    }
    
    

    public enum EDamageMethodType
    {
        DirectClass,
        DamageableInterface,
        Events
    }
    
    public EDamageMethodType currentDamageMethodType = EDamageMethodType.DirectClass;

    public float GetAttackRange()
    {
        return attackRange;
    }
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        NavAgent = GetComponent<NavMeshAgent>();
        if (NavAgent == null)
        {
            Debug.LogError($"No NavMeshAgent found in {gameObject.name}");
        }
        
        SensesSystem = GetComponent<Senses>();
        if (SensesSystem == null)
        {
            Debug.LogError($"No Senses found in {gameObject.name}");
        }
    }

    void FixedUpdate()
    {
        List<GameObject> sensedObjects = SensesSystem.foundGameObjects;
        if (sensedObjects != null)
        {
            _targetPlayer = sensedObjects[0].GetComponent<Player>();
            if (_targetPlayer == null)
            {
                Debug.LogError($"gameobject: {SensesSystem.foundGameObjects[0].name} has no player");
            }
        }
        
    }

    //evento cuando chocas con un no trigger
    protected virtual void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.layer == Constants.Layers.PlayerLayer)
        {
            switch (currentDamageMethodType)
            {
                case EDamageMethodType.DirectClass:
                    Debug.Log($"causando {contactDamage} de daño al player: {collision.gameObject.name} con direct class");
                    //metodo uno: checar
                    //normalmente ataca al tocar al enemigo
                    PlayerInterface player = collision.gameObject.GetComponent<PlayerInterface>();
                    if (player == null)
                    {
                        Debug.LogWarning($"Player {player.name} has no BasePlayer");
                        return;
                    }
                    player.TakeDamage(contactDamage);
                    break;
                case EDamageMethodType.DamageableInterface:
                    Debug.Log($"causando {contactDamage} de daño al player: {collision.gameObject.name} con damageable interface");
                    //metodo dos: interfaces
                    //normalmente ataca al tocar al enemigo
                    IDamageable myPlayer = collision.gameObject.GetComponent<IDamageable>();
                    if (myPlayer == null)
                    {
                        Debug.LogWarning($"el {collision.gameObject} has no BasePlayer");
                        return;
                    }
                    myPlayer.TakeDamage(contactDamage);
                    break;
                case EDamageMethodType.Events:
                    Debug.Log($"causando {contactDamage} de daño al player: {collision.gameObject.name} con events");
                    //metodo tres: eventos o delegates
                    inflictDamageEvent?.Invoke(collision.gameObject, contactDamage);
                    break;
            }
            
        }
            
        //chocar contra ataque del player
        //chocar paredes
        // chocar obstaculo
    }
    
    //evento cuando chocas con un trigger
    protected virtual void OnTriggerEnter(Collider other)
    {
        //chocar contra player
        //chocar contra ataqjue del player
        //chocar paredes
        // chocar obstaculo
    }

    public void TakeDamage(int damage)
    {
        currentHp -= damage;
        if (currentHp <= 0)
        {
            Debug.Log($"destruyendo: {gameObject.name}");
            Destroy(gameObject);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
