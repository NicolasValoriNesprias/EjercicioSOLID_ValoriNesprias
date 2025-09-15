# Taller de Prototipado - Demo de Proyecto SOLID
Este es un ejercicio realizado para la materia Taller de Prototipado Digital. La idea era demostrar los principios SOLID, específicamente el de Responsabilidad Única (S) y el de Inversión de Dependencias (I).

## ¿De qué va el proyecto?
Hice un mini juego 3D con Unity. Manejás a un entrenador Pokémon (una cápsula, por ahora) que se mueve por un plano y va "atrapando" Pokémon salvajes (unas esferas) que le dan puntos que se muestran en pantalla.

## ¿Cómo usarlo?
1) Abrí el proyecto en Unity. Usé la versión 6.2, por las dudas.
2) Andá a la escena Main.unity en Assets/Scenes/.
3) Dale a Play y listo. Movete con las flechas o WASD para atrapar a los Pokémon.

## Sobre los principios SOLID que apliqué
La idea principal es que el código no sea un quilombo. Separé las responsabilidades en diferentes scripts para que cada uno haga una sola cosa, y que las clases no dependan unas de otras directamente.

- S - Single Responsibility (Responsabilidad Única)
Cada script tiene una tarea bien definida:

1) EntrenadorMovimiento: se encarga solo de mover al personaje.
2) PokemonSalvaje: se ocupa solo de detectar la colisión y de dar puntos.
3) ServicioPuntaje: solo maneja la lógica de sumar puntos.
4) MostrarPuntaje: su única misión es actualizar el texto en la pantalla.

- I - Dependency Inversion (Inversión de Dependencias)
Para que el código fuera flexible, hice que las clases dependieran de una interfaz (IPuntaje) y no de una clase específica. Esto se ve en:

1) IPuntaje.cs: es la interfaz (la abstracción). Define cómo debe funcionar un servicio de puntaje.
2) ServicioPuntaje.cs y ServicioPuntajeDoble.cs: estas son las implementaciones concretas. Una suma puntos normales y la otra da el doble.
3) PokemonSalvaje y MostrarPuntaje: estas clases no saben si están usando ServicioPuntaje o ServicioPuntajeDoble. Les da igual, porque solo interactúan con la interfaz IPuntaje.

## ¿Cómo funciona la Inversión de Dependencias?
En el Inspector, si reemplazás el objeto ServicioPuntaje por ServicioPuntajeDoble en los Pokémon y en el script MostrarPuntaje, vas a ver que el juego da el doble de puntos sin tener que tocar una sola línea de código en las otras clases.

## Notas
Me encontré con un problema al principio porque borré una carpeta importante, pero ya lo solucioné.