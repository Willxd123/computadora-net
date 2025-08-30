using OpenTK.Mathematics;

namespace MiProyectoOpenGL.Configuracion
{
    public static class ConfiguracionGrafica
    {
        public static readonly Vector2i TamañoVentana = new Vector2i(800, 600);
        public static readonly string TituloVentana = "Cubo 3D con teclas en OpenTK";
        public static readonly Vector3 ColorFondo = new Vector3(0.1f, 0.1f, 0.1f);
        public static readonly float CampoVision = 45f;
        public static readonly float PlanosCercano = 0.1f;
        public static readonly float PlanoLejano = 100f;
        
        // Posición de la cámara
        public static readonly Vector3 PosicionCamara = new Vector3(3, 2, 5);
        public static readonly Vector3 ObjetivoCamara = Vector3.Zero;
        public static readonly Vector3 VectorArriba = Vector3.UnitY;
    }
}