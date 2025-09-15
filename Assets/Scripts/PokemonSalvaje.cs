using UnityEngine;

public class PokemonSalvaje : MonoBehaviour
{
    [Tooltip("Arrastrar el GameObject que contiene un componente que implemente IPuntaje")]
    [SerializeField] private MonoBehaviour servicioPuntajeMono;

    [Tooltip("Cuantos puntos da este Pokemon")]
    [SerializeField] private int puntosPokemon = 10;

    private IPuntaje servicioPuntaje;

    private void Awake()
    {
        servicioPuntaje = servicioPuntajeMono as IPuntaje;
        if (servicioPuntaje == null)
        {
            Debug.LogError($"PokemonSalvaje ({name}): El objeto arrastrado no implementa IPuntaje");
            enabled = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!enabled) return;
        if (other.CompareTag("Entrenador"))
        {
            servicioPuntaje.AgregarPuntos(puntosPokemon);
            Destroy(gameObject);
        }
    }
}