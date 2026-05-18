using UnityEngine;

public class JugadorSimple : MonoBehaviour
{
    public float vida = 100f;

    public void RecibirDanio(float cantidad)
    {
        vida -= cantidad;
        vida = Mathf.Clamp(vida, 0f, 100f);

        Debug.Log("Vida del jugador: " + vida);
    }
}