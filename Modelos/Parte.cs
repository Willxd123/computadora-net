using System.Collections.Generic;
using System.Linq;

namespace MiProyectoOpenGL.Modelos
{
    public class Parte
    {
        public string Nombre { get; set; }
        public List<Vertice> Vertices { get; set; }
        public List<Cara> Caras { get; set; }
        
        public Parte(string nombre = "Parte")
        {
            Nombre = nombre;
            Vertices = new List<Vertice>();
            Caras = new List<Cara>();
        }
        
        public void AgregarVertice(Vertice vertice)
        {
            Vertices.Add(vertice);
        }
        
        public void AgregarCara(Cara indice)
        {
            Caras.Add(indice);
        }
        
        // Obtener todos los índices como array plano
        public uint[] ObtenerCarasPlanos()
        {
            return Caras.SelectMany(i => i.Caras).ToArray();
        }
        
        // Obtener todos los vértices como array plano para OpenGL
        public float[] ObtenerVerticesPlanos()
        {
            var resultado = new List<float>();
            foreach (var vertice in Vertices)
            {
                resultado.AddRange(new[] { 
                    vertice.Posicion.X, vertice.Posicion.Y, vertice.Posicion.Z,
                    vertice.Color.X, vertice.Color.Y, vertice.Color.Z 
                });
            }
            return resultado.ToArray();
        }
    }
}