using OpenTK.Windowing.Common;
using OpenTK.Mathematics;
using MiProyectoOpenGL.Modelos;
using MiProyectoOpenGL.Fabricas;
using MiProyectoOpenGL.Motor.Input;
using System.Collections.Generic;

namespace MiProyectoOpenGL.Motor.Recursos
{
    public class SceneManager
    {
        // Manejo directo de objetos, sin clase Escenario
        public List<Objeto> ObjetosEnEscena { get; private set; }
        private float rotacionX = 0.0f;
        private float rotacionY = 0.0f;

        public SceneManager()
        {
            ObjetosEnEscena = new List<Objeto>();
        }

        public void CargarEscenarioPrueba()
        {
            // Limpiar objetos anteriores
            ObjetosEnEscena.Clear();
            
       
            var computadora = FabricaComputadora.CrearComputadora(new Vector3(0.0f, 0f, 1.0f));
            ObjetosEnEscena.Add(computadora);
        }

        // Método preparado para futuro - cargar múltiples objetos
        public void CargarEscenarioPersonalizado(List<Objeto> objetos)
        {
            ObjetosEnEscena.Clear();
            ObjetosEnEscena.AddRange(objetos);
        }

        public void ActualizarEscena(EstadoInput estadoInput, FrameEventArgs args)
        {
            if (ObjetosEnEscena.Count > 0)
            {
                // Actualizar rotación basada en input
                rotacionX += estadoInput.DeltaRotacionX;
                rotacionY += estadoInput.DeltaRotacionY;

                // Aplicar la MISMA rotación a TODOS los objetos
                foreach (var objeto in ObjetosEnEscena)
                {
                    objeto.Rotacion = new Vector3(rotacionX, rotacionY, 0);
                }

                // Lógica de actualización futura
                ActualizarAnimaciones(args);
                ActualizarFisicas(args);
            }
        }

        private void ActualizarAnimaciones(FrameEventArgs args)
        {
            // Lógica de animaciones futuras
            // Por ejemplo: rotación automática, movimientos, etc.
        }

        private void ActualizarFisicas(FrameEventArgs args)
        {
            // Lógica de físicas futuras
            // Por ejemplo: colisiones, gravedad, etc.
        }

        // Métodos para manejar objetos individuales
        public void AgregarObjeto(Objeto objeto)
        {
            ObjetosEnEscena.Add(objeto);
        }

        public void EliminarObjeto(Objeto objeto)
        {
            ObjetosEnEscena.Remove(objeto);
        }

        public void LimpiarEscena()
        {
            ObjetosEnEscena.Clear();
        }

        // Método preparado para el futuro - escenarios predefinidos
        public void CargarEscenarioMultiple()
        {
            ObjetosEnEscena.Clear();
            
            // Ejemplo de múltiples objetos independientes
            var computadora1 = FabricaComputadora.CrearComputadora(new Vector3(-3, 0, 0));
            var computadora2 = FabricaComputadora.CrearComputadora(new Vector3(3, 0, 0));
            
            ObjetosEnEscena.Add(computadora1);
            ObjetosEnEscena.Add(computadora2);
        }
    }
}