using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
public class MovimientoJugadorInput : MonoBehaviour
{
    public float velocidad = 5f;

    private Vector2 entradaMovimiento;

    public void OnMove(InputValue value)
    {
        entradaMovimiento = value.Get<Vector2>();
    }

    void Update()
    {
        Vector3 direccion = new Vector3(
            entradaMovimiento.x,
            0f,
            entradaMovimiento.y
        );

        transform.position += direccion * velocidad * Time.deltaTime;
    }
}