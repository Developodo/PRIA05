using UnityEngine;

public class Agente_mejorado : MonoBehaviour
{
    public Transform meta;

    public Transform rutaA_Punto1;
    public Transform rutaA_Punto2;

    public Transform rutaB_Punto1;
    public Transform rutaB_Punto2;

    public float velocidad = 4f;
    public float distanciaLlegada = 0.2f;

    [Range(0f, 1f)]
    public float probabilidadExploracion = 0.25f;

    private Transform[] rutaActual;
    private int indicePunto = 0;

    private Vector3 posicionInicial;

    private float tiempoInicioRuta;

    private float tiempoMedioRutaA = 0f;
    private float tiempoMedioRutaB = 0f;

    private int intentosRutaA = 0;
    private int intentosRutaB = 0;

    void Start()
    {
        posicionInicial = transform.position;
        ElegirRuta();
    }

    void Update()
    {
        MoverPorRuta();
    }

    void ElegirRuta()
    {
        bool elegirRutaA;

        bool necesitaProbarAmbasRutas = intentosRutaA == 0 || intentosRutaB == 0;
        bool explorar = Random.value < probabilidadExploracion;

        if (necesitaProbarAmbasRutas || explorar)
        {
            elegirRutaA = Random.value < 0.5f;
        }
        else
        {
            elegirRutaA = tiempoMedioRutaA <= tiempoMedioRutaB;
        }

        if (elegirRutaA)
        {
            rutaActual = new Transform[] { rutaA_Punto1, rutaA_Punto2, meta };
            Debug.Log("El agente elige la Ruta A");
        }
        else
        {
            rutaActual = new Transform[] { rutaB_Punto1, rutaB_Punto2, meta };
            Debug.Log("El agente elige la Ruta B");
        }

        indicePunto = 0;
        tiempoInicioRuta = Time.time;
    }

    void MoverPorRuta()
    {
        if (rutaActual == null || indicePunto >= rutaActual.Length)
        {
            return;
        }

        Transform objetivoActual = rutaActual[indicePunto];

        transform.position = Vector3.MoveTowards(
            transform.position,
            objetivoActual.position,
            velocidad * Time.deltaTime
        );

        float distancia = Vector3.Distance(transform.position, objetivoActual.position);

        if (distancia < distanciaLlegada)
        {
            indicePunto++;

            if (indicePunto >= rutaActual.Length)
            {
                RegistrarResultado();
                ReiniciarIntento();
            }
        }
    }

    void RegistrarResultado()
    {
        float tiempoRuta = Time.time - tiempoInicioRuta;

        if (rutaActual[0] == rutaA_Punto1)
        {
            intentosRutaA++;

            tiempoMedioRutaA = CalcularMediaActualizada(
                tiempoMedioRutaA,
                tiempoRuta,
                intentosRutaA
            );

            Debug.Log("Ruta A completada en " + tiempoRuta.ToString("F2") + " segundos");
        }
        else
        {
            intentosRutaB++;

            tiempoMedioRutaB = CalcularMediaActualizada(
                tiempoMedioRutaB,
                tiempoRuta,
                intentosRutaB
            );

            Debug.Log("Ruta B completada en " + tiempoRuta.ToString("F2") + " segundos");
        }

        Debug.Log(
            "Media A: " + tiempoMedioRutaA.ToString("F2") +
            " | Media B: " + tiempoMedioRutaB.ToString("F2")
        );
    }

    float CalcularMediaActualizada(float mediaAnterior, float nuevoValor, int numeroIntentos)
    {
        return mediaAnterior + (nuevoValor - mediaAnterior) / numeroIntentos;
    }

    void ReiniciarIntento()
    {
        transform.position = posicionInicial;
        ElegirRuta();
    }

    public void ReiniciarExperiencia()
    {
        tiempoMedioRutaA = 0f;
        tiempoMedioRutaB = 0f;

        intentosRutaA = 0;
        intentosRutaB = 0;

        Debug.Log("Experiencia del agente reiniciada");
    }
}