using System;
using UnityEngine;

public class ServicioPuntajeDoble : MonoBehaviour, IPuntaje
{
    public event Action<int> AlCambiarPuntaje;
    private int puntajeActual = 0;
    public int PuntajeActual => puntajeActual;

    // Da el doble de puntos (para demostrar que podemos cambiar la implementacion)
    public void AgregarPuntos(int cantidad)
    {
        puntajeActual += cantidad * 2;
        AlCambiarPuntaje?.Invoke(puntajeActual);
    }
}