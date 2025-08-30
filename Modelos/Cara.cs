namespace MiProyectoOpenGL.Modelos
{
    public class Cara
    {
        public uint[] Caras { get; set; }
        
        public Cara(params uint[] indices)
        {
            Caras = indices;
        }
    }
}