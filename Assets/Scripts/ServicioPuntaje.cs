using System;
using UnityEngine;

public class ServicioPuntaje : MonoBehaviour, IPuntaje
{
    public event Action<int> AlCambiarPuntaje;
    private int puntajeActual = 0;
    public int PuntajeActual => puntajeActual;

    //Es responsable solo de la logica del puntaje
    public void AgregarPuntos(int cantidad)
    {
        puntajeActual += cantidad;
        AlCambiarPuntaje?.Invoke(puntajeActual);
    }
}