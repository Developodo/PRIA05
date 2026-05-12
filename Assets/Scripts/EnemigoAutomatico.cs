using UnityEngine;

public class EnemigoAutomatico : MonoBehaviour
{
    public Transform jugador;

    public float distanciaDeteccion = 6f;
    public float distanciaAtaque = 2f;
    public float velocidad = 3f;

    void Update()
    {
        float distancia = Vector3.Distance(transform.position, jugador.position);

        if (distancia <= distanciaAtaque)
        {
            Debug.Log("Atacando al jugador");
        }
        else if (distancia <= distanciaDeteccion)
        {
            PerseguirJugador();
        }
        else
        {
            Debug.Log("Esperando...");
        }
    }

    void PerseguirJugador()
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            jugador.position,
            velocidad * Time.deltaTime
        );
        Debug.Log("Persiguiendo al jugador");
    }
}
