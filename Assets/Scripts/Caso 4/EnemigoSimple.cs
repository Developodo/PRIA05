using UnityEngine;

public class EnemigoSimple : MonoBehaviour
{
    public Transform jugador;

    public float velocidad = 2.5f;
    public float distanciaAtaque = 1.5f;
    public float danio = 10f;
    public float tiempoEntreAtaques = 2f;

    private float temporizadorAtaque = 0f;

    void Update()
    {
        if (jugador == null)
        {
            return;
        }

        temporizadorAtaque += Time.deltaTime;

        float distancia = Vector3.Distance(transform.position, jugador.position);

        if (distancia > distanciaAtaque)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                jugador.position,
                velocidad * Time.deltaTime
            );
        }
        else
        {
            Atacar();
        }
    }

    void Atacar()
    {
        if (temporizadorAtaque < tiempoEntreAtaques)
        {
            return;
        }

        temporizadorAtaque = 0f;

        JugadorSimple jugadorSimple = jugador.GetComponent<JugadorSimple>();

        if (jugadorSimple != null)
        {
            jugadorSimple.RecibirDanio(danio);
        }
    }
}