using UnityEngine;

public class PlayerInterface : MonoBehaviour, IDamageable
{
    public delegate void PlayerDownedHandler(PlayerInterface player);
    public static event PlayerDownedHandler playerDownedEvent;
    
    public delegate void PlayerDiedHandler(PlayerInterface playerInterface);
    public static event PlayerDiedHandler playerDiedEvent;
    
    [SerializeField] protected int maxHp;
    [SerializeField] protected int currentHp;
    
    private bool isDowned = false;

    public void TakeDamage(int damage)
    {
        currentHp -= damage;
        
            
    }
    
    public void TakeDamageOwnClass(int damage)
    {
        currentHp -= damage;
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //nos suscribimos
        //cuando se invoque el evento inflictDamageEvent, se va a llamar a la funcion OnReceiveDamage()
        BassEnemy.inflictDamageEvent += OnReceiveDamage;
    }

    void OnReceiveDamage(object objectToDamage, int damage)
    {
        Debug.Log($"{gameObject.name} OnReceiveDamage");
        
        //fui yo quien recibio el daño?
        if ((GameObject)objectToDamage == gameObject)
        {
            Debug.Log($"el player {gameObject.name} está tomando {damage} de daño ");
            //si sí, pues me quito la vida
            currentHp -= damage;
            if (currentHp <= 0)
            {
                if (isDowned)
                {
                    Destroy(gameObject);
                    playerDiedEvent?.Invoke(this);
                }
                else
                {
                    isDowned = true;
                    playerDownedEvent?.Invoke(this);
                }
            }
            
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
