using OpenTK.Mathematics;

namespace MiProyectoOpenGL.Modelos
{
    public struct Vertice
    {
        public Vector3 Posicion { get; set; }
        public Vector3 Color { get; set; }
        
        public Vertice(Vector3 posicion, Vector3 color)
        {
            Posicion = posicion;
            Color = color;
        }
        
        public Vertice(float x, float y, float z, float r, float g, float b)
        {
            Posicion = new Vector3(x, y, z);
            Color = new Vector3(r, g, b);
        }
    }
}