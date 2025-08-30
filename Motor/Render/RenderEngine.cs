using System;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using MiProyectoOpenGL.Configuracion;
using MiProyectoOpenGL.Modelos;

namespace MiProyectoOpenGL.Motor.Render
{
    public class RenderEngine : IDisposable
    {
        private int bufferObjetoVertice;
        private int arregloObjetoVertice;
        private int bufferElementoObjeto;
        private ShaderProgram programaShader = null!;

        public void Inicializar()
        {
            ConfigurarShaders();
        }

        public void ConfigurarBuffersParaObjeto(Objeto objeto)
        {
            var vertices = objeto.ObtenerTodosLosVertices();
            var indices = objeto.ObtenerTodosLosCaras();
            
            ConfigurarBuffers(vertices, indices);
        }

        private void ConfigurarBuffers(float[] vertices, uint[] indices)
        {
            // Limpiar buffers anteriores si existen
            if (arregloObjetoVertice != 0)
            {
                GL.DeleteVertexArray(arregloObjetoVertice);
                GL.DeleteBuffer(bufferObjetoVertice);
                GL.DeleteBuffer(bufferElementoObjeto);
            }

            arregloObjetoVertice = GL.GenVertexArray();
            GL.BindVertexArray(arregloObjetoVertice);

            bufferObjetoVertice = GL.GenBuffer();
            GL.BindBuffer(BufferTarget.ArrayBuffer, bufferObjetoVertice);
            GL.BufferData(BufferTarget.ArrayBuffer, vertices.Length * sizeof(float), vertices, BufferUsageHint.StaticDraw);

            bufferElementoObjeto = GL.GenBuffer();
            GL.BindBuffer(BufferTarget.ElementArrayBuffer, bufferElementoObjeto);
            GL.BufferData(BufferTarget.ElementArrayBuffer, indices.Length * sizeof(uint), indices, BufferUsageHint.StaticDraw);

            // Configurar atributos de vértice
            GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 6 * sizeof(float), 0);
            GL.EnableVertexAttribArray(0);

            GL.VertexAttribPointer(1, 3, VertexAttribPointerType.Float, false, 6 * sizeof(float), 3 * sizeof(float));
            GL.EnableVertexAttribArray(1);
        }

        private void ConfigurarShaders()
        {
            string codigoVertexShader = @"
                #version 330 core
                layout (location = 0) in vec3 aPosicion;
                layout (location = 1) in vec3 aColor;
                out vec3 colorFragmento;
                uniform mat4 modelo;
                uniform mat4 vista;
                uniform mat4 proyeccion;
                void main()
                {
                    gl_Position = proyeccion * vista * modelo * vec4(aPosicion, 1.0);
                    colorFragmento = aColor;
                }";

            string codigoFragmentShader = @"
                #version 330 core
                in vec3 colorFragmento;
                out vec4 ColorFragmento;
                void main()
                {
                    ColorFragmento = vec4(colorFragmento, 1.0);
                }";

            programaShader = new ShaderProgram(codigoVertexShader, codigoFragmentShader);
        }

        public void RenderizarEscena(List<Objeto> objetos, Vector2i tamañoVentana)
        {
            if (objetos?.Count > 0)
            {
                // Renderizar TODOS los objetos de la lista
                foreach (var objeto in objetos)
                {
                    RenderizarObjeto(objeto, tamañoVentana);
                }
            }
        }

        private void RenderizarObjeto(Objeto objeto, Vector2i tamañoVentana)
        {
            // Configurar buffers para el objeto actual
            ConfigurarBuffersParaObjeto(objeto);
            
            // Calcular matrices
            var matrices = CalcularMatrices(objeto, tamañoVentana);
            
            // Configurar uniformes del shader
            ConfigurarUniformes(matrices);
            
            // Renderizar
            GL.UseProgram(programaShader.ID);
            GL.BindVertexArray(arregloObjetoVertice);
            
            var indicesTotal = objeto.ObtenerTodosLosCaras();
            GL.DrawElements(PrimitiveType.Triangles, indicesTotal.Length, DrawElementsType.UnsignedInt, 0);
        }

        private (Matrix4 modelo, Matrix4 vista, Matrix4 proyeccion) CalcularMatrices(Objeto objeto, Vector2i tamañoVentana)
        {
            Matrix4 modelo = objeto.ObtenerMatrizModelo();
            
            Matrix4 vista = Matrix4.LookAt(
                ConfiguracionGrafica.PosicionCamara,
                ConfiguracionGrafica.ObjetivoCamara,
                ConfiguracionGrafica.VectorArriba
            );
            
            Matrix4 proyeccion = Matrix4.CreatePerspectiveFieldOfView(
                MathHelper.DegreesToRadians(ConfiguracionGrafica.CampoVision),
                tamañoVentana.X / (float)tamañoVentana.Y,
                ConfiguracionGrafica.PlanosCercano,
                ConfiguracionGrafica.PlanoLejano
            );

            return (modelo, vista, proyeccion);
        }

        private void ConfigurarUniformes((Matrix4 modelo, Matrix4 vista, Matrix4 proyeccion) matrices)
        {
            int ubicacionModelo = GL.GetUniformLocation(programaShader.ID, "modelo");
            int ubicacionVista = GL.GetUniformLocation(programaShader.ID, "vista");
            int ubicacionProyeccion = GL.GetUniformLocation(programaShader.ID, "proyeccion");

            var modelo = matrices.modelo;
            var vista = matrices.vista;
            var proyeccion = matrices.proyeccion;

            GL.UniformMatrix4(ubicacionModelo, false, ref modelo);
            GL.UniformMatrix4(ubicacionVista, false, ref vista);
            GL.UniformMatrix4(ubicacionProyeccion, false, ref proyeccion);
        }

        public void Dispose()
        {
            if (arregloObjetoVertice != 0)
            {
                GL.DeleteBuffer(bufferObjetoVertice);
                GL.DeleteBuffer(bufferElementoObjeto);
                GL.DeleteVertexArray(arregloObjetoVertice);
            }
            programaShader?.Dispose();
        }
    }
}