using UnityEngine;

public class DirectorDificultadSimple : MonoBehaviour
{
    public GameObject jugador;
    public GameObject enemigo;

    private JugadorSimple jugadorScript;
    private EnemigoSimple enemigoScript;

    public float tiempoSinDanio = 0f;

    private float vidaAnterior;
    private string estadoActual = "";

    void Start()
    {
        jugadorScript = jugador.GetComponent<JugadorSimple>();
        enemigoScript = enemigo.GetComponent<EnemigoSimple>();

        vidaAnterior = jugadorScript.vida;

        AplicarEstado("Normal");
    }

    void Update()
    {
        ActualizarTiempoSinDanio();
        AjustarDificultad();
    }

    void ActualizarTiempoSinDanio()
    {
        if (jugadorScript.vida < vidaAnterior)
        {
            tiempoSinDanio = 0f;
            vidaAnterior = jugadorScript.vida;
        }
        else
        {
            tiempoSinDanio += Time.deltaTime;
        }
    }

    void AjustarDificultad()
    {
        if (jugadorScript.vida < 30f)
        {
            AplicarEstado("Baja");
        }
        else if (
            jugadorScript.vida > 70f &&
            tiempoSinDanio > 15f
        )
        {
            AplicarEstado("Alta");
        }
        else
        {
            AplicarEstado("Normal");
        }
    }

    void AplicarEstado(string nuevoEstado)
    {
        if (estadoActual == nuevoEstado)
        {
            return;
        }

        estadoActual = nuevoEstado;

        if (nuevoEstado == "Baja")
        {
            enemigoScript.velocidad = 1.5f;
            enemigoScript.danio = 5f;
            enemigoScript.tiempoEntreAtaques = 3f;

            Debug.Log(
                "Dificultad reducida: el jugador está en peligro."
            );
        }
        else if (nuevoEstado == "Alta")
        {
            enemigoScript.velocidad = 4f;
            enemigoScript.danio = 15f;
            enemigoScript.tiempoEntreAtaques = 1f;

            Debug.Log(
                "Dificultad aumentada: el jugador domina la partida."
            );
        }
        else
        {
            enemigoScript.velocidad = 2.5f;
            enemigoScript.danio = 10f;
            enemigoScript.tiempoEntreAtaques = 2f;

            Debug.Log(
                "Dificultad normal: experiencia equilibrada."
            );
        }
    }
}