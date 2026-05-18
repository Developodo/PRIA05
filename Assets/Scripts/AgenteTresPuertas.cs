using UnityEngine;

public class AgenteTresPuertas : MonoBehaviour
{
    public Transform puertaIzquierda;
    public Transform puertaCentro;
    public Transform puertaDerecha;

    public float velocidad = 5f;
    public float distanciaLlegada = 0.2f;

    [Range(0f, 1f)]
    public float exploracion = 0.6f;

    public float tasaAprendizaje = 0.5f;

    private Vector3 posicionInicial;
    private Transform objetivoActual;
    private int accionActual;

    public float[] valorAcciones = new float[3];

    void Start()
    {
        posicionInicial = transform.position;
        ElegirNuevaAccion();
    }

    void Update()
    {
        MoverHaciaObjetivo();
    }

    void ElegirNuevaAccion()
    {
        if (Random.value < exploracion)
        {
            accionActual = Random.Range(0, 3);
        }
        else
        {
            accionActual = MejorAccion();
        }

        if (accionActual == 0)
        {
            objetivoActual = puertaIzquierda;
        }
        else if (accionActual == 1)
        {
            objetivoActual = puertaCentro;
        }
        else
        {
            objetivoActual = puertaDerecha;
        }

        Debug.Log("Acción elegida: " + NombreAccion(accionActual));
    }

    int MejorAccion()
    {
        int mejor = 0;

        for (int i = 1; i < valorAcciones.Length; i++)
        {
            if (valorAcciones[i] > valorAcciones[mejor])
            {
                mejor = i;
            }
        }

        return mejor;
    }

    void MoverHaciaObjetivo()
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            objetivoActual.position,
            velocidad * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, objetivoActual.position) < distanciaLlegada)
        {
            EvaluarAccion();
            ReiniciarIntento();
        }
    }

    void EvaluarAccion()
    {
        float recompensa = ObtenerRecompensa(accionActual);

        valorAcciones[accionActual] += tasaAprendizaje *
            (recompensa - valorAcciones[accionActual]);

        Debug.Log(
            "Puerta: " + NombreAccion(accionActual) +
            " | Recompensa: " + recompensa +
            " | Valor izquierda: " + valorAcciones[0].ToString("F2") +
            " | Valor centro: " + valorAcciones[1].ToString("F2") +
            " | Valor derecha: " + valorAcciones[2].ToString("F2")
        );

        ReducirExploracion();
    }

    float ObtenerRecompensa(int accion)
    {
        if (accion == 0)
        {
            return -1f;
        }

        if (accion == 1)
        {
            return 3f;
        }

        return 10f;
    }

    void ReducirExploracion()
    {
        exploracion = Mathf.Max(0.05f, exploracion - 0.03f);
    }

    void ReiniciarIntento()
    {
        transform.position = posicionInicial;
        ElegirNuevaAccion();
    }

    string NombreAccion(int accion)
    {
        if (accion == 0)
        {
            return "Puerta izquierda";
        }

        if (accion == 1)
        {
            return "Puerta central";
        }

        return "Puerta derecha";
    }
}