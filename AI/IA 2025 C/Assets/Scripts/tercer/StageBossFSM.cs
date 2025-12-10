using UnityEngine;

public class StageBossFSM : MonoBehaviour
{
    public enum MainState
    {
        Puños,
        Pelotas
    }

    public enum PunchSubState
    {
        Juntar,
        Aplastar
    }

    public enum BallSubState
    {
        Rojas,
        Blancas,
        EmpujeHaciaAbajo
    }

    [Header("Estado actual (solo lectura en runtime)")]
    [SerializeField] private MainState mainState = MainState.Puños;
    [SerializeField] private PunchSubState punchSubState = PunchSubState.Juntar;
    [SerializeField] private BallSubState ballSubState = BallSubState.Rojas;

    [Header("Tiempos de cada subestado (segundos)")]
    public float tiempoPuñosJuntar = 2f;
    public float tiempoPuñosAplastar = 2f;
    public float tiempoPelotasRojas = 3f;
    public float tiempoPelotasBlancas = 3f;
    public float tiempoEmpujeAbajo = 2f;
    
    [Header("Puños - Juntar")]
    public Transform[] sideFists;        // cubos naranjas de los lados
    public Transform[] sideFistTargets;  // puntos a donde llegan cuando se juntan
    public float fistsMoveInDuration = 1.5f;
    public float fistsHoldDuration = 0.5f;
    public float fistsReturnDuration = 1.5f;

    private Vector3[] fistsStartPositions;
    
    [Header("Puños - Aplastar")]
    public Transform crusher;                // cubo rojo
    public float crusherDownDistance = 3f;   // cuánto baja en Y
    public float crusherMoveDownDuration = 0.6f;
    public float crusherHoldDownDuration = 0.4f;
    public float crusherMoveUpDuration = 0.6f;

    private Vector3 crusherStartPos;
    
    [Header("Balls - Yellow")]
    public BallCreator ballCreater;
    
    [Header("Balls - Cian")]
    public BallCreator ballCreaterCia1;


    private float stateTimer;

    void Start()
    {
        // Guardar posiciones iniciales de los puños
        fistsStartPositions = new Vector3[sideFists.Length];
        for (int i = 0; i < sideFists.Length; i++)
        {
            fistsStartPositions[i] = sideFists[i].position;
        }
        
        //puño rojo
        if (crusher != null)
        {
            crusherStartPos = crusher.position;
        }
        
        if (ballCreater != null)
        {
            ballCreater.StopSpawning();
        }
        
        if (ballCreaterCia1 != null)
        {
            ballCreaterCia1.StopSpawning();
        }
        
        // Arrancamos en Puños/Juntar
        CambiarAMainState(MainState.Puños);
        CambiarAPunchSubState(PunchSubState.Juntar);
    }

    void Update()
    {
        stateTimer += Time.deltaTime;

        switch (mainState)
        {
            case MainState.Puños:
                ActualizarPuños();
                break;

            case MainState.Pelotas:
                ActualizarPelotas();
                break;
        }
    }

    // ================== LÓGICA DE PUÑOS ==================

    void ActualizarPuños()
    {
        switch (punchSubState)
        {
            case PunchSubState.Juntar:
                UpdatePunchJuntar();
                break;

            case PunchSubState.Aplastar:
                UpdatePunchAplastar();
                break;
        }
    }

    // ================== LÓGICA DE PELOTAS ==================

    void ActualizarPelotas()
    {
        switch (ballSubState)
        {
            case BallSubState.Rojas:
                // AQUÍ LUEGO: spawnear pelotas rojas que dañan
                if (stateTimer >= tiempoPelotasRojas)
                {
                    CambiarABallSubState(BallSubState.Blancas);
                }
                break;

            case BallSubState.Blancas:
                // AQUÍ LUEGO: spawnear pelotas blancas (más daño)
                if (stateTimer >= tiempoPelotasBlancas)
                {
                    CambiarABallSubState(BallSubState.EmpujeHaciaAbajo);
                }
                break;

            case BallSubState.EmpujeHaciaAbajo:
                // AQUÍ LUEGO: bajar cilindro magenta y empujar al jugador
                if (stateTimer >= tiempoEmpujeAbajo)
                {
                    // Termina la fase de pelotas, volvemos a puños/juntar
                    CambiarAMainState(MainState.Puños);
                    CambiarAPunchSubState(PunchSubState.Juntar);
                }
                break;
        }
    }

    // ================== CAMBIOS DE ESTADO ==================

    void CambiarAMainState(MainState nuevo)
    {
        mainState = nuevo;
        stateTimer = 0f;
        Debug.Log("MAIN STATE -> " + mainState);
    }

    void CambiarAPunchSubState(PunchSubState nuevo)
    {
        punchSubState = nuevo;
        stateTimer = 0f;
        Debug.Log("PUÑOS SUBSTATE -> " + punchSubState);
    }

    void CambiarABallSubState(BallSubState nuevo)
    {
        ballSubState = nuevo;
        stateTimer = 0f;
        Debug.Log("PELOTAS SUBSTATE -> " + ballSubState);

        // Apagar todo por defecto
        if (ballCreater != null)
            ballCreater.StopSpawning();
        if (ballCreaterCia1 != null)
            ballCreaterCia1.StopSpawning();

        // Encender lo que toque
        switch (ballSubState)
        {
            case BallSubState.Rojas:
                if (ballCreater != null)
                    ballCreater.StartSpawning();
                break;

            case BallSubState.Blancas:
                if (ballCreaterCia1 != null)
                    ballCreaterCia1.StartSpawning();
                break;

            case BallSubState.EmpujeHaciaAbajo:
                // ninguna pelota
                break;
        }
    }

    
    void UpdatePunchJuntar()
    {
        // Fase 1: moverse hacia el centro
        float inEnd = fistsMoveInDuration;
        float holdEnd = fistsMoveInDuration + fistsHoldDuration;
        float returnEnd = fistsMoveInDuration + fistsHoldDuration + fistsReturnDuration;

        if (stateTimer <= inEnd)
        {
            float t = Mathf.Clamp01(stateTimer / fistsMoveInDuration);
            for (int i = 0; i < sideFists.Length; i++)
            {
                sideFists[i].position = Vector3.Lerp(
                    fistsStartPositions[i],
                    sideFistTargets[i].position,
                    t
                );
            }
        }
        else if (stateTimer <= holdEnd)
        {
            // Fase 2: mantener en el centro
            for (int i = 0; i < sideFists.Length; i++)
            {
                sideFists[i].position = sideFistTargets[i].position;
            }
        }
        else if (stateTimer <= returnEnd)
        {
            // Fase 3: regresar a posición inicial
            float localTime = stateTimer - holdEnd;
            float t = Mathf.Clamp01(localTime / fistsReturnDuration);

            for (int i = 0; i < sideFists.Length; i++)
            {
                sideFists[i].position = Vector3.Lerp(
                    sideFistTargets[i].position,
                    fistsStartPositions[i],
                    t
                );
            }
        }
        else
        {
            // Termina el ciclo de juntar -> pasamos a Aplastar
            for (int i = 0; i < sideFists.Length; i++)
            {
                sideFists[i].position = fistsStartPositions[i];
            }

            CambiarAPunchSubState(PunchSubState.Aplastar);
        }
    }
    
    void UpdatePunchAplastar()
    {
        if (crusher == null)
        {
            // Si no está asignado, simplemente esperamos y seguimos
            // por si acaso, para que no truene.
            float totalTime =
                crusherMoveDownDuration +
                crusherHoldDownDuration +
                crusherMoveUpDuration;

            if (stateTimer >= totalTime)
            {
                CambiarAMainState(MainState.Pelotas);
                CambiarABallSubState(BallSubState.Rojas);
            }
            return;
        }

        float downEnd = crusherMoveDownDuration;
        float holdEnd = crusherMoveDownDuration + crusherHoldDownDuration;
        float upEnd   = crusherMoveDownDuration + crusherHoldDownDuration + crusherMoveUpDuration;

        // Posición a la que baja
        Vector3 downPos = crusherStartPos + Vector3.down * crusherDownDistance;

        if (stateTimer <= downEnd)
        {
            // Fase 1: bajar
            float t = Mathf.Clamp01(stateTimer / crusherMoveDownDuration);
            crusher.position = Vector3.Lerp(
                crusherStartPos,
                downPos,
                t
            );
        }
        else if (stateTimer <= holdEnd)
        {
            // Fase 2: mantener abajo
            crusher.position = downPos;
        }
        else if (stateTimer <= upEnd)
        {
            // Fase 3: subir
            float localTime = stateTimer - holdEnd;
            float t = Mathf.Clamp01(localTime / crusherMoveUpDuration);

            crusher.position = Vector3.Lerp(
                downPos,
                crusherStartPos,
                t
            );
        }
        else
        {
            // Termina el ciclo de aplastar → pasa a pelotas rojas
            crusher.position = crusherStartPos;

            CambiarAMainState(MainState.Pelotas);
            CambiarABallSubState(BallSubState.Rojas);
        }
    }


}

