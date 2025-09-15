using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class EntrenadorMovimiento : MonoBehaviour
{
    [SerializeField] private float velocidad = 5f;
    private Rigidbody rb;
    private Vector3 movimiento;

    private void Awake() => rb = GetComponent<Rigidbody>();

    private void Update()
    {
        float h = Input.GetAxisRaw("Horizontal"); // Me muevo con A/D o flechas
        float v = Input.GetAxisRaw("Vertical");   // Me muevo con W/S o flechas
        movimiento = new Vector3(h, 0f, v).normalized;
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = movimiento * velocidad;
    }
}