using MiProyectoOpenGL.Modelos;
using OpenTK.Mathematics;

namespace MiProyectoOpenGL.Fabricas
{
    public static class FabricaComputadora
    {
        public static Objeto CrearComputadora(Vector3 posicion)
        {
            var computadora = new Objeto("Computadora");
            computadora.Posicion = posicion;

            // Crear las 3 partes de la computadora
            var monitor = CrearParteMonitor(posicion);
            var casePC = CrearParteCase(posicion);
            var teclado = CrearParteTeclado(posicion);

            computadora.AgregarParte(monitor);
            computadora.AgregarParte(casePC);
            computadora.AgregarParte(teclado);

            return computadora;
        }

        private static Parte CrearParteMonitor(Vector3 posicionObjeto)
        {
            var monitor = new Parte("Monitor");
            var colorGris = new Vector3(0.5f, 0.5f, 0.5f); // Gris para marco y lados
            var colorBlanco = new Vector3(0.9f, 0.9f, 0.9f); // Pantalla blanca

            // Dimensiones del monitor
            float ancho = 1.4f;
            float alto = 0.8f;
            float profundidad = 0.1f; // Más grosor para que se vea 3D

            // Posición 
            Vector3 offsetMonitor = new Vector3(0f, 0.3f, -1.2f);

            // Posición absoluta = centro del objeto + offset de la parte
            Vector3 posMonitor = posicionObjeto + offsetMonitor;

            var vertices = new[]
            {
        // Cara frontal - MARCO GRIS (bordes exteriores)
        new Vertice(posMonitor.X - ancho, posMonitor.Y - alto, posMonitor.Z + profundidad, colorGris.X, colorGris.Y, colorGris.Z),
        new Vertice(posMonitor.X + ancho, posMonitor.Y - alto, posMonitor.Z + profundidad, colorGris.X, colorGris.Y, colorGris.Z),
        new Vertice(posMonitor.X + ancho, posMonitor.Y + alto, posMonitor.Z + profundidad, colorGris.X, colorGris.Y, colorGris.Z),
        new Vertice(posMonitor.X - ancho, posMonitor.Y + alto, posMonitor.Z + profundidad, colorGris.X, colorGris.Y, colorGris.Z),

        // PANTALLA BLANCA interior (un poco más adentro)
        new Vertice(posMonitor.X - ancho * 0.85f, posMonitor.Y - alto * 0.85f, posMonitor.Z + profundidad + 0.01f, colorBlanco.X, colorBlanco.Y, colorBlanco.Z),
        new Vertice(posMonitor.X + ancho * 0.85f, posMonitor.Y - alto * 0.85f, posMonitor.Z + profundidad + 0.01f, colorBlanco.X, colorBlanco.Y, colorBlanco.Z),
        new Vertice(posMonitor.X + ancho * 0.85f, posMonitor.Y + alto * 0.85f, posMonitor.Z + profundidad + 0.01f, colorBlanco.X, colorBlanco.Y, colorBlanco.Z),
        new Vertice(posMonitor.X - ancho * 0.85f, posMonitor.Y + alto * 0.85f, posMonitor.Z + profundidad + 0.01f, colorBlanco.X, colorBlanco.Y, colorBlanco.Z),

        // Cara derecha - GRIS
        new Vertice(posMonitor.X + ancho, posMonitor.Y - alto, posMonitor.Z + profundidad, colorGris.X, colorGris.Y, colorGris.Z),
        new Vertice(posMonitor.X + ancho, posMonitor.Y - alto, posMonitor.Z - profundidad, colorGris.X, colorGris.Y, colorGris.Z),
        new Vertice(posMonitor.X + ancho, posMonitor.Y + alto, posMonitor.Z - profundidad, colorGris.X, colorGris.Y, colorGris.Z),
        new Vertice(posMonitor.X + ancho, posMonitor.Y + alto, posMonitor.Z + profundidad, colorGris.X, colorGris.Y, colorGris.Z),

        // Cara trasera - GRIS
        new Vertice(posMonitor.X + ancho, posMonitor.Y - alto, posMonitor.Z - profundidad, colorGris.X, colorGris.Y, colorGris.Z),
        new Vertice(posMonitor.X - ancho, posMonitor.Y - alto, posMonitor.Z - profundidad, colorGris.X, colorGris.Y, colorGris.Z),
        new Vertice(posMonitor.X - ancho, posMonitor.Y + alto, posMonitor.Z - profundidad, colorGris.X, colorGris.Y, colorGris.Z),
        new Vertice(posMonitor.X + ancho, posMonitor.Y + alto, posMonitor.Z - profundidad, colorGris.X, colorGris.Y, colorGris.Z),

        // Cara izquierda - GRIS
        new Vertice(posMonitor.X - ancho, posMonitor.Y - alto, posMonitor.Z - profundidad, colorGris.X, colorGris.Y, colorGris.Z),
        new Vertice(posMonitor.X - ancho, posMonitor.Y - alto, posMonitor.Z + profundidad, colorGris.X, colorGris.Y, colorGris.Z),
        new Vertice(posMonitor.X - ancho, posMonitor.Y + alto, posMonitor.Z + profundidad, colorGris.X, colorGris.Y, colorGris.Z),
        new Vertice(posMonitor.X - ancho, posMonitor.Y + alto, posMonitor.Z - profundidad, colorGris.X, colorGris.Y, colorGris.Z),

        // Cara superior - GRIS
        new Vertice(posMonitor.X - ancho, posMonitor.Y + alto, posMonitor.Z + profundidad, colorGris.X, colorGris.Y, colorGris.Z),
        new Vertice(posMonitor.X + ancho, posMonitor.Y + alto, posMonitor.Z + profundidad, colorGris.X, colorGris.Y, colorGris.Z),
        new Vertice(posMonitor.X + ancho, posMonitor.Y + alto, posMonitor.Z - profundidad, colorGris.X, colorGris.Y, colorGris.Z),
        new Vertice(posMonitor.X - ancho, posMonitor.Y + alto, posMonitor.Z - profundidad, colorGris.X, colorGris.Y, colorGris.Z),

        // Cara inferior - GRIS
        new Vertice(posMonitor.X - ancho, posMonitor.Y - alto, posMonitor.Z - profundidad, colorGris.X, colorGris.Y, colorGris.Z),
        new Vertice(posMonitor.X + ancho, posMonitor.Y - alto, posMonitor.Z - profundidad, colorGris.X, colorGris.Y, colorGris.Z),
        new Vertice(posMonitor.X + ancho, posMonitor.Y - alto, posMonitor.Z + profundidad, colorGris.X, colorGris.Y, colorGris.Z),
        new Vertice(posMonitor.X - ancho, posMonitor.Y - alto, posMonitor.Z + profundidad, colorGris.X, colorGris.Y, colorGris.Z),
    };

            foreach (var vertice in vertices)
            {
                monitor.AgregarVertice(vertice);
            }

            // Caras para todas las caras
            var indices = new[]
            {
        // Marco frontal (gris)
        new Cara(0, 1, 2), new Cara(2, 3, 0),
        // Pantalla interior (blanca)
        new Cara(4, 5, 6), new Cara(6, 7, 4),
        // Cara derecha
        new Cara(8, 9, 10), new Cara(10, 11, 8),
        // Cara trasera
        new Cara(12, 13, 14), new Cara(14, 15, 12),
        // Cara izquierda
        new Cara(16, 17, 18), new Cara(18, 19, 16),
        // Cara superior
        new Cara(20, 21, 22), new Cara(22, 23, 20),
        // Cara inferior
        new Cara(24, 25, 26), new Cara(26, 27, 24)
    };

            foreach (var indice in indices)
            {
                monitor.AgregarCara(indice);
            }

            return monitor;
        }

        private static Parte CrearParteCase(Vector3 posicionObjeto)
        {
            var casePC = new Parte("Case");
            var colorGris = new Vector3(0.5f, 0.5f, 0.5f);
            // Dimensiones del case
            float ancho = 0.4f;
            float alto = 1.2f;
            float profundidad = 0.5f;

            Vector3 offsetCase = new Vector3(2.0f, 0.5f, -0.5f);
            // Posición relativa del case (a la derecha)
            Vector3 posCase = posicionObjeto + offsetCase;

            var vertices = new[]
            {
                // Cara frontal
                new Vertice(posCase.X - ancho, posCase.Y - alto, posCase.Z + profundidad, colorGris.X, colorGris.Y, colorGris.Z),
                new Vertice(posCase.X + ancho, posCase.Y - alto, posCase.Z + profundidad, colorGris.X, colorGris.Y, colorGris.Z),
                new Vertice(posCase.X + ancho, posCase.Y + alto, posCase.Z + profundidad, colorGris.X, colorGris.Y, colorGris.Z),
                new Vertice(posCase.X - ancho, posCase.Y + alto, posCase.Z + profundidad, colorGris.X, colorGris.Y, colorGris.Z),

                // Cara derecha
                new Vertice(posCase.X + ancho, posCase.Y - alto, posCase.Z + profundidad, colorGris.X, colorGris.Y, colorGris.Z),
                new Vertice(posCase.X + ancho, posCase.Y - alto, posCase.Z - profundidad, colorGris.X, colorGris.Y, colorGris.Z),
                new Vertice(posCase.X + ancho, posCase.Y + alto, posCase.Z - profundidad, colorGris.X, colorGris.Y, colorGris.Z),
                new Vertice(posCase.X + ancho, posCase.Y + alto, posCase.Z + profundidad, colorGris.X, colorGris.Y, colorGris.Z),

                // Cara trasera
                new Vertice(posCase.X + ancho, posCase.Y - alto, posCase.Z - profundidad, colorGris.X, colorGris.Y, colorGris.Z),
                new Vertice(posCase.X - ancho, posCase.Y - alto, posCase.Z - profundidad, colorGris.X, colorGris.Y, colorGris.Z),
                new Vertice(posCase.X - ancho, posCase.Y + alto, posCase.Z - profundidad, colorGris.X, colorGris.Y, colorGris.Z),
                new Vertice(posCase.X + ancho, posCase.Y + alto, posCase.Z - profundidad, colorGris.X, colorGris.Y, colorGris.Z),

                // Cara izquierda
                new Vertice(posCase.X - ancho, posCase.Y - alto, posCase.Z - profundidad, colorGris.X, colorGris.Y, colorGris.Z),
                new Vertice(posCase.X - ancho, posCase.Y - alto, posCase.Z + profundidad, colorGris.X, colorGris.Y, colorGris.Z),
                new Vertice(posCase.X - ancho, posCase.Y + alto, posCase.Z + profundidad, colorGris.X, colorGris.Y, colorGris.Z),
                new Vertice(posCase.X - ancho, posCase.Y + alto, posCase.Z - profundidad, colorGris.X, colorGris.Y, colorGris.Z),

                // Cara superior
                new Vertice(posCase.X - ancho, posCase.Y + alto, posCase.Z + profundidad, colorGris.X, colorGris.Y, colorGris.Z),
                new Vertice(posCase.X + ancho, posCase.Y + alto, posCase.Z + profundidad, colorGris.X, colorGris.Y, colorGris.Z),
                new Vertice(posCase.X + ancho, posCase.Y + alto, posCase.Z - profundidad, colorGris.X, colorGris.Y, colorGris.Z),
                new Vertice(posCase.X - ancho, posCase.Y + alto, posCase.Z - profundidad, colorGris.X, colorGris.Y, colorGris.Z),

                // Cara inferior
                new Vertice(posCase.X - ancho, posCase.Y - alto, posCase.Z - profundidad, colorGris.X, colorGris.Y, colorGris.Z),
                new Vertice(posCase.X + ancho, posCase.Y - alto, posCase.Z - profundidad, colorGris.X, colorGris.Y, colorGris.Z),
                new Vertice(posCase.X + ancho, posCase.Y - alto, posCase.Z + profundidad, colorGris.X, colorGris.Y, colorGris.Z),
                new Vertice(posCase.X - ancho, posCase.Y - alto, posCase.Z + profundidad, colorGris.X, colorGris.Y, colorGris.Z),
            };

            foreach (var vertice in vertices)
            {
                casePC.AgregarVertice(vertice);
            }

            // Caras para todas las caras
            var indices = new[]
            {
                // frontal
                new Cara(0, 1, 2), new Cara(2, 3, 0),
                // derecha  
                new Cara(4, 5, 6), new Cara(6, 7, 4),
                // trasera
                new Cara(8, 9,10), new Cara(10,11, 8),
                // izquierda
                new Cara(12,13,14), new Cara(14,15,12),
                // superior
                new Cara(16,17,18), new Cara(18,19,16),
                // inferior
                new Cara(20,21,22), new Cara(22,23,20)
            };

            foreach (var indice in indices)
            {
                casePC.AgregarCara(indice);
            }

            return casePC;
        }

        private static Parte CrearParteTeclado(Vector3 posicionObjeto)
        {
            var teclado = new Parte("Teclado");
            var colorGrisOscuro = new Vector3(0.3f, 0.3f, 0.3f); // Gris oscuro para teclado

            // Dimensiones del teclado
            float ancho = 1.0f;
            float alto = 0.05f; // Muy delgado
            float profundidad = 0.3f;
            Vector3 offsetTeclado = new Vector3(0f, -0.8f, -0.5f);
            // Posición relativa del teclado (adelante)
            Vector3 posTeclado = posicionObjeto + offsetTeclado;

            var vertices = new[]
            {
        // Cara frontal
        new Vertice(posTeclado.X - ancho, posTeclado.Y - alto, posTeclado.Z + profundidad, colorGrisOscuro.X, colorGrisOscuro.Y, colorGrisOscuro.Z),
        new Vertice(posTeclado.X + ancho, posTeclado.Y - alto, posTeclado.Z + profundidad, colorGrisOscuro.X, colorGrisOscuro.Y, colorGrisOscuro.Z),
        new Vertice(posTeclado.X + ancho, posTeclado.Y + alto, posTeclado.Z + profundidad, colorGrisOscuro.X, colorGrisOscuro.Y, colorGrisOscuro.Z),
        new Vertice(posTeclado.X - ancho, posTeclado.Y + alto, posTeclado.Z + profundidad, colorGrisOscuro.X, colorGrisOscuro.Y, colorGrisOscuro.Z),

        // Cara derecha
        new Vertice(posTeclado.X + ancho, posTeclado.Y - alto, posTeclado.Z + profundidad, colorGrisOscuro.X, colorGrisOscuro.Y, colorGrisOscuro.Z),
        new Vertice(posTeclado.X + ancho, posTeclado.Y - alto, posTeclado.Z - profundidad, colorGrisOscuro.X, colorGrisOscuro.Y, colorGrisOscuro.Z),
        new Vertice(posTeclado.X + ancho, posTeclado.Y + alto, posTeclado.Z - profundidad, colorGrisOscuro.X, colorGrisOscuro.Y, colorGrisOscuro.Z),
        new Vertice(posTeclado.X + ancho, posTeclado.Y + alto, posTeclado.Z + profundidad, colorGrisOscuro.X, colorGrisOscuro.Y, colorGrisOscuro.Z),

        // Cara trasera
        new Vertice(posTeclado.X + ancho, posTeclado.Y - alto, posTeclado.Z - profundidad, colorGrisOscuro.X, colorGrisOscuro.Y, colorGrisOscuro.Z),
        new Vertice(posTeclado.X - ancho, posTeclado.Y - alto, posTeclado.Z - profundidad, colorGrisOscuro.X, colorGrisOscuro.Y, colorGrisOscuro.Z),
        new Vertice(posTeclado.X - ancho, posTeclado.Y + alto, posTeclado.Z - profundidad, colorGrisOscuro.X, colorGrisOscuro.Y, colorGrisOscuro.Z),
        new Vertice(posTeclado.X + ancho, posTeclado.Y + alto, posTeclado.Z - profundidad, colorGrisOscuro.X, colorGrisOscuro.Y, colorGrisOscuro.Z),

        // Cara izquierda
        new Vertice(posTeclado.X - ancho, posTeclado.Y - alto, posTeclado.Z - profundidad, colorGrisOscuro.X, colorGrisOscuro.Y, colorGrisOscuro.Z),
        new Vertice(posTeclado.X - ancho, posTeclado.Y - alto, posTeclado.Z + profundidad, colorGrisOscuro.X, colorGrisOscuro.Y, colorGrisOscuro.Z),
        new Vertice(posTeclado.X - ancho, posTeclado.Y + alto, posTeclado.Z + profundidad, colorGrisOscuro.X, colorGrisOscuro.Y, colorGrisOscuro.Z),
        new Vertice(posTeclado.X - ancho, posTeclado.Y + alto, posTeclado.Z - profundidad, colorGrisOscuro.X, colorGrisOscuro.Y, colorGrisOscuro.Z),

        // Cara superior (la más visible)
        new Vertice(posTeclado.X - ancho, posTeclado.Y + alto, posTeclado.Z + profundidad, colorGrisOscuro.X, colorGrisOscuro.Y, colorGrisOscuro.Z),
        new Vertice(posTeclado.X + ancho, posTeclado.Y + alto, posTeclado.Z + profundidad, colorGrisOscuro.X, colorGrisOscuro.Y, colorGrisOscuro.Z),
        new Vertice(posTeclado.X + ancho, posTeclado.Y + alto, posTeclado.Z - profundidad, colorGrisOscuro.X, colorGrisOscuro.Y, colorGrisOscuro.Z),
        new Vertice(posTeclado.X - ancho, posTeclado.Y + alto, posTeclado.Z - profundidad, colorGrisOscuro.X, colorGrisOscuro.Y, colorGrisOscuro.Z),

        // Cara inferior
        new Vertice(posTeclado.X - ancho, posTeclado.Y - alto, posTeclado.Z - profundidad, colorGrisOscuro.X, colorGrisOscuro.Y, colorGrisOscuro.Z),
        new Vertice(posTeclado.X + ancho, posTeclado.Y - alto, posTeclado.Z - profundidad, colorGrisOscuro.X, colorGrisOscuro.Y, colorGrisOscuro.Z),
        new Vertice(posTeclado.X + ancho, posTeclado.Y - alto, posTeclado.Z + profundidad, colorGrisOscuro.X, colorGrisOscuro.Y, colorGrisOscuro.Z),
        new Vertice(posTeclado.X - ancho, posTeclado.Y - alto, posTeclado.Z + profundidad, colorGrisOscuro.X, colorGrisOscuro.Y, colorGrisOscuro.Z),
    };

            foreach (var vertice in vertices)
            {
                teclado.AgregarVertice(vertice);
            }

            // Caras para todas las caras
            var indices = new[]
            {
        // frontal
        new Cara(0, 1, 2), new Cara(2, 3, 0),
        // derecha  
        new Cara(4, 5, 6), new Cara(6, 7, 4),
        // trasera
        new Cara(8, 9, 10), new Cara(10, 11, 8),
        // izquierda
        new Cara(12, 13, 14), new Cara(14, 15, 12),
        // superior  
        new Cara(16, 17, 18), new Cara(18, 19, 16),
        // inferior
        new Cara(20, 21, 22), new Cara(22, 23, 20)
    };

            foreach (var indice in indices)
            {
                teclado.AgregarCara(indice);
            }

            return teclado;
        }
    }
}