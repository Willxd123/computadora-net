using System;
using OpenTK.Graphics.OpenGL4;

namespace MiProyectoOpenGL.Motor.Render
{
    public class ShaderProgram : IDisposable
    {
        public int ID { get; private set; }

        public ShaderProgram(string codigoVertexShader, string codigoFragmentShader)
        {
            CrearPrograma(codigoVertexShader, codigoFragmentShader);
        }

        private void CrearPrograma(string codigoVertexShader, string codigoFragmentShader)
        {
            int vertexShader = CrearShader(ShaderType.VertexShader, codigoVertexShader);
            int fragmentShader = CrearShader(ShaderType.FragmentShader, codigoFragmentShader);

            ID = GL.CreateProgram();
            GL.AttachShader(ID, vertexShader);
            GL.AttachShader(ID, fragmentShader);
            GL.LinkProgram(ID);

            // Verificar si el programa se enlazó correctamente
            GL.GetProgram(ID, GetProgramParameterName.LinkStatus, out int success);
            if (success == 0)
            {
                string infoLog = GL.GetProgramInfoLog(ID);
                throw new Exception($"Error al enlazar el programa de shaders: {infoLog}");
            }

            // Limpiar shaders individuales
            GL.DeleteShader(vertexShader);
            GL.DeleteShader(fragmentShader);
        }

        private int CrearShader(ShaderType tipo, string codigo)
        {
            int shader = GL.CreateShader(tipo);
            GL.ShaderSource(shader, codigo);
            GL.CompileShader(shader);

            // Verificar si el shader se compiló correctamente
            GL.GetShader(shader, ShaderParameter.CompileStatus, out int success);
            if (success == 0)
            {
                string infoLog = GL.GetShaderInfoLog(shader);
                throw new Exception($"Error al compilar {tipo}: {infoLog}");
            }

            return shader;
        }

        public void Usar()
        {
            GL.UseProgram(ID);
        }

        public int ObtenerUbicacionUniforme(string nombre)
        {
            return GL.GetUniformLocation(ID, nombre);
        }

        public void Dispose()
        {
            if (ID != 0)
            {
                GL.DeleteProgram(ID);
                ID = 0;
            }
        }
    }
}