using UnityEngine;

public class Agente: MonoBehaviour
{
    public Transform meta;

    public Transform rutaA_Punto1;
    public Transform rutaA_Punto2;

    public Transform rutaB_Punto1;
    public Transform rutaB_Punto2;

    public float velocidad = 4f;
    public float distanciaLlegada = 0.2f;

    private Transform[] rutaActual;
    private int indicePunto = 0;

    private Vector3 posicionInicial;

    private float tiempoInicioRuta;

    private float mejorTiempoRutaA = Mathf.Infinity;
    private float mejorTiempoRutaB = Mathf.Infinity;

    private int intentosTotales = 0;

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
        intentosTotales++;

        bool elegirRutaA;

        if (intentosTotales <= 4)
        {
            elegirRutaA = Random.value < 0.5f;
        }
        else
        {
            elegirRutaA = mejorTiempoRutaA <= mejorTiempoRutaB;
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
            if (tiempoRuta < mejorTiempoRutaA)
            {
                mejorTiempoRutaA = tiempoRuta;
            }

            Debug.Log("Ruta A completada en " + tiempoRuta.ToString("F2") + " segundos");
        }
        else
        {
            if (tiempoRuta < mejorTiempoRutaB)
            {
                mejorTiempoRutaB = tiempoRuta;
            }

            Debug.Log("Ruta B completada en " + tiempoRuta.ToString("F2") + " segundos");
        }

        Debug.Log("Mejor A: " + mejorTiempoRutaA.ToString("F2") + " | Mejor B: " + mejorTiempoRutaB.ToString("F2"));
    }

    void ReiniciarIntento()
    {
        transform.position = posicionInicial;
        ElegirRuta();
    }
}