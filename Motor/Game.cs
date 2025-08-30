using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Graphics.OpenGL4;
using MiProyectoOpenGL.Configuracion;
using MiProyectoOpenGL.Motor.Render;
using MiProyectoOpenGL.Motor.Input;
using MiProyectoOpenGL.Motor.Recursos;

namespace MiProyectoOpenGL.Motor
{
    public class Game : GameWindow
    {
        private RenderEngine motorRender = null!;
        private InputManager gestorInput = null!;
        private ResourceManager gestorRecursos = null!;
        private SceneManager gestorEscena = null!;

        public Game() : base(GameWindowSettings.Default, NativeWindowSettings.Default)
        {
            Size = ConfiguracionGrafica.TamañoVentana;
            Title = ConfiguracionGrafica.TituloVentana;
        }

        protected override void OnLoad()
        {
            base.OnLoad();
            
            // Configuración básica de OpenGL
            ConfigurarOpenGL();
            
            // Inicializar componentes del motor
            InicializarComponentes();
        }

        private void ConfigurarOpenGL()
        {
            var colorFondo = ConfiguracionGrafica.ColorFondo;
            GL.ClearColor(colorFondo.X, colorFondo.Y, colorFondo.Z, 1.0f);
            GL.Enable(EnableCap.DepthTest);
        }

        private void InicializarComponentes()
        {
            // Inicializar gestores
            gestorRecursos = new ResourceManager();
            gestorEscena = new SceneManager();
            motorRender = new RenderEngine();
            gestorInput = new InputManager();

            // Cargar recursos iniciales
            gestorRecursos.CargarRecursosIniciales();
            
            // Crear escenario de prueba
            gestorEscena.CargarEscenarioPrueba();
            
            // Configurar el motor de renderizado
            motorRender.Inicializar();
        }

        protected override void OnUpdateFrame(FrameEventArgs args)
        {
            base.OnUpdateFrame(args);
            
            // Procesar input
            gestorInput.ProcesarInput(KeyboardState, MouseState, args);
            
            // Actualizar escena
            gestorEscena.ActualizarEscena(gestorInput.EstadoInput, args);
        }

        protected override void OnRenderFrame(FrameEventArgs args)
        {
            base.OnRenderFrame(args);
            
            // Limpiar pantalla
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
            
            // Renderizar objetos directamente desde SceneManager
            motorRender.RenderizarEscena(gestorEscena.ObjetosEnEscena, Size);
            
            SwapBuffers();
        }

        protected override void OnResize(ResizeEventArgs e)
        {
            base.OnResize(e);
            GL.Viewport(0, 0, Size.X, Size.Y);
        }

        protected override void OnUnload()
        {
            motorRender?.Dispose();
            gestorRecursos?.Dispose();
            base.OnUnload();
        }
    }
}