using System;
using System.Collections.Generic;
using MiProyectoOpenGL.Motor.Render;

namespace MiProyectoOpenGL.Motor.Recursos
{
    public class ResourceManager : IDisposable
    {
        private Dictionary<string, ShaderProgram> shadersCache;
        private Dictionary<string, int> texturasCache;
        private Dictionary<string, object> recursosGenericos;

        public ResourceManager()
        {
            shadersCache = new Dictionary<string, ShaderProgram>();
            texturasCache = new Dictionary<string, int>();
            recursosGenericos = new Dictionary<string, object>();
        }

        public void CargarRecursosIniciales()
        {
            // Aquí cargarías recursos que necesitas al inicio
            // Por ejemplo: texturas por defecto, shaders base, etc.
            
            CargarShadersBasicos();
        }

        private void CargarShadersBasicos()
        {
            // Ejemplo: cargar shaders desde archivos en el futuro
            // Por ahora solo preparamos la infraestructura
        }

        public ShaderProgram? ObtenerShader(string nombre)
        {
            if (shadersCache.TryGetValue(nombre, out ShaderProgram? shader))
            {
                return shader;
            }
            return null;
        }

        public void CargarShader(string nombre, string codigoVertex, string codigoFragment)
        {
            if (!shadersCache.ContainsKey(nombre))
            {
                var shader = new ShaderProgram(codigoVertex, codigoFragment);
                shadersCache[nombre] = shader;
            }
        }

        public int ObtenerTextura(string nombre)
        {
            if (texturasCache.TryGetValue(nombre, out int texturaId))
            {
                return texturaId;
            }
            return 0; // Textura por defecto o error
        }

        public void CargarTextura(string nombre, string rutaArchivo)
        {
            // TODO: Implementar carga de texturas desde archivo
            // texturasCache[nombre] = CargarTexturaDesdeArchivo(rutaArchivo);
        }

        public T? ObtenerRecurso<T>(string nombre) where T : class
        {
            if (recursosGenericos.TryGetValue(nombre, out object? recurso))
            {
                return recurso as T;
            }
            return null;
        }

        public void GuardarRecurso<T>(string nombre, T recurso) where T : class
        {
            recursosGenericos[nombre] = recurso;
        }

        public void Dispose()
        {
            // Limpiar todos los shaders
            foreach (var shader in shadersCache.Values)
            {
                shader?.Dispose();
            }
            shadersCache.Clear();

            // TODO: Limpiar texturas cuando se implementen
            foreach (var texturaId in texturasCache.Values)
            {
                // GL.DeleteTexture(texturaId);
            }
            texturasCache.Clear();

            // Limpiar otros recursos
            recursosGenericos.Clear();
        }
    }
}