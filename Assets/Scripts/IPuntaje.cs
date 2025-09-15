using System;

public interface IPuntaje
{
    event Action<int> AlCambiarPuntaje;
    int PuntajeActual { get; }
    void AgregarPuntos(int cantidad);
}