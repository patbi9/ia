using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerRBController : MonoBehaviour
{
    [Header("Movimiento")]
    public float moveSpeed = 5f;

    [Header("Empuje externo")]
    public float pushDamping = 4f;      // Qué tan rápido se disipa el empuje

    private Rigidbody rb;
    private Vector2 input;              // x = horizontal, y = vertical (para el plano XZ)
    private Vector3 externalVelocity;   // Velocidad extra por empujones

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        // Opcional pero MUY recomendable:
        rb.constraints = RigidbodyConstraints.FreezeRotationX |
                         RigidbodyConstraints.FreezeRotationZ;
    }

    void Update()
    {
        if (Keyboard.current == null)
        {
            input = Vector2.zero;
            return;
        }

        float h = 0f;
        float v = 0f;

        // Flechas
        if (Keyboard.current.leftArrowKey.isPressed)  h = -1f;
        if (Keyboard.current.rightArrowKey.isPressed) h = 1f;
        if (Keyboard.current.upArrowKey.isPressed)    v = 1f;
        if (Keyboard.current.downArrowKey.isPressed)  v = -1f;

        // WASD opcional
        if (Keyboard.current.aKey.isPressed) h = -1f;
        if (Keyboard.current.dKey.isPressed) h = 1f;
        if (Keyboard.current.wKey.isPressed) v = 1f;
        if (Keyboard.current.sKey.isPressed) v = -1f;

        input = new Vector2(h, v).normalized;
    }

    void FixedUpdate()
    {
        // Dirección de input en el plano XZ
        Vector3 inputDir = new Vector3(input.x, 0f, input.y);

        // El empuje externo también solo en XZ (por si acaso)
        externalVelocity = new Vector3(externalVelocity.x, 0f, externalVelocity.z);

        Vector3 totalVelocity = inputDir * moveSpeed + externalVelocity;

        Vector3 targetPos = rb.position + totalVelocity * Time.fixedDeltaTime;
        rb.MovePosition(targetPos);

        // Que el empuje se vaya apagando poco a poco
        externalVelocity = Vector3.Lerp(
            externalVelocity,
            Vector3.zero,
            pushDamping * Time.fixedDeltaTime
        );
    }

    // 👇 Esto lo usarán los cubos naranjas
    public void AddPush(Vector3 push)
    {
        // Ignoramos Y para que NUNCA empuje “hacia abajo del mapa”
        push.y = 0f;
        externalVelocity += push;
    }
}
