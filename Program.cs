using MiProyectoOpenGL.Motor;

namespace MiProyectoOpenGL
{
    class Program
    {
        static void Main()
        {
            using (var juego = new Game())
            {
                juego.Run();
            }
        }
    }
}