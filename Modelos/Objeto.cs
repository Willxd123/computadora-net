using System.Collections.Generic;
using System.Linq;
using OpenTK.Mathematics;

namespace MiProyectoOpenGL.Modelos
{
    public class Objeto
    {
        public string Nombre { get; set; }
        public List<Parte> Partes { get; set; }
        public Vector3 Posicion { get; set; }
        public Vector3 Rotacion { get; set; }
        public Vector3 Escala { get; set; }
        
        public Objeto(string nombre = "Objeto")
        {
            Nombre = nombre;
            Partes = new List<Parte>();
            Posicion = Vector3.Zero;
            Rotacion = Vector3.Zero;
            Escala = Vector3.One;
        }
        
        public void AgregarParte(Parte parte)
        {
            Partes.Add(parte);
        }
        
        public void EliminarParte(Parte parte)
        {
            Partes.Remove(parte);
        }
        
        // Obtener todos los vértices de todas las partes
        public float[] ObtenerTodosLosVertices()
        {
            return Partes.SelectMany(p => p.ObtenerVerticesPlanos()).ToArray();
        }
        
        // Obtener todos los índices de todas las partes (ajustados)
        public uint[] ObtenerTodosLosCaras()
        {
            var indices = new List<uint>();
            uint offset = 0;
            
            foreach (var parte in Partes)
            {
                var indicesParte = parte.ObtenerCarasPlanos();
                indices.AddRange(indicesParte.Select(i => i + offset));
                offset += (uint)parte.Vertices.Count;
            }
            
            return indices.ToArray();
        }
        
        public Matrix4 ObtenerMatrizModelo()
        {
            return Matrix4.CreateScale(Escala) *
                   Matrix4.CreateRotationX(Rotacion.X) *
                   Matrix4.CreateRotationY(Rotacion.Y) *
                   Matrix4.CreateRotationZ(Rotacion.Z) *
                   Matrix4.CreateTranslation(Posicion);
        }
    }
}