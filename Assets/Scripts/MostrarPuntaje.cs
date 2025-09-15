using UnityEngine;
using UnityEngine.UI;

public class MostrarPuntaje : MonoBehaviour
{
    [Tooltip("Arrastrar el GameObject que contiene un componente que implemente IPuntaje (por ejemplo ServicioPuntaje)")]
    [SerializeField] private MonoBehaviour servicioPuntajeMono;

    [Tooltip("Arrastrar el Text de la UI (Canvas)")]
    [SerializeField] private Text textoPuntaje;

    private IPuntaje servicioPuntaje;

    private void Awake()
    {
        servicioPuntaje = servicioPuntajeMono as IPuntaje;
        if (servicioPuntaje == null)
        {
            Debug.LogError("MostrarPuntaje: El objeto arrastrado no implementa IPuntaje");
            enabled = false;
            return;
        }
    }

    private void OnEnable()
    {
        servicioPuntaje.AlCambiarPuntaje += ActualizarTexto;
    }

    private void OnDisable()
    {
        servicioPuntaje.AlCambiarPuntaje -= ActualizarTexto;
    }

    private void Start()
    {
        ActualizarTexto(servicioPuntaje.PuntajeActual);
    }

    private void ActualizarTexto(int nuevoPuntaje)
    {
        if (textoPuntaje != null)
            textoPuntaje.text = $"PokePuntos: {nuevoPuntaje}";
    }
}