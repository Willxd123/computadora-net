using OpenTK.Windowing.GraphicsLibraryFramework;
using OpenTK.Windowing.Common;
using MiProyectoOpenGL.Configuracion;

namespace MiProyectoOpenGL.Motor.Input
{
    public class InputManager
    {
        public EstadoInput EstadoInput { get; private set; }

        public InputManager()
        {
            EstadoInput = new EstadoInput();
        }

        public void ProcesarInput(KeyboardState teclado, MouseState raton, FrameEventArgs args)
        {
            ProcesarTeclado(teclado, args);
            ProcesarRaton(raton, args);
        }

        private void ProcesarTeclado(KeyboardState teclado, FrameEventArgs args)
        {
            float velocidad = ConfiguracionJuego.VelocidadRotacion;

            EstadoInput.DeltaRotacionX = 0f;
            EstadoInput.DeltaRotacionY = 0f;

            if (teclado.IsKeyDown(Keys.Left))
                EstadoInput.DeltaRotacionY = -velocidad * (float)args.Time;

            if (teclado.IsKeyDown(Keys.Right))
                EstadoInput.DeltaRotacionY = velocidad * (float)args.Time;

            if (teclado.IsKeyDown(Keys.Up))
                EstadoInput.DeltaRotacionX = -velocidad * (float)args.Time;

            if (teclado.IsKeyDown(Keys.Down))
                EstadoInput.DeltaRotacionX = velocidad * (float)args.Time;

            // Teclas adicionales para futuras funcionalidades
            EstadoInput.TeclaEscapePresionada = teclado.IsKeyDown(Keys.Escape);
            EstadoInput.TeclaEspacioPresionada = teclado.IsKeyDown(Keys.Space);
        }

        private void ProcesarRaton(MouseState raton, FrameEventArgs args)
        {
            EstadoInput.PosicionRaton = raton.Position;
            EstadoInput.BotonIzquierdoPresionado = raton.IsButtonDown(MouseButton.Left);
            EstadoInput.BotonDerechoPresionado = raton.IsButtonDown(MouseButton.Right);
        }
    }

    public class EstadoInput
    {
        public float DeltaRotacionX { get; set; }
        public float DeltaRotacionY { get; set; }
        public bool TeclaEscapePresionada { get; set; }
        public bool TeclaEspacioPresionada { get; set; }
        public OpenTK.Mathematics.Vector2 PosicionRaton { get; set; }
        public bool BotonIzquierdoPresionado { get; set; }
        public bool BotonDerechoPresionado { get; set; }
    }
}