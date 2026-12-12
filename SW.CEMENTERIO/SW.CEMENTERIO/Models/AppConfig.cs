using System;
using Microsoft.Extensions.Configuration;

namespace SW.CEMENTERIO.Models
{
    /// <summary>
    /// Acceso a la configuración: appsettings.json, secretos de usuario y variables de entorno.
    /// </summary>
    public static class AppConfig
    {
        private static IConfiguration _configuration;

        public static void Inicializar(IConfiguration configuration) => _configuration = configuration;

        /// <summary>Valor opcional; devuelve null o vacío si no está configurado.</summary>
        public static string Leer(string clave) => _configuration?[clave];

        /// <summary>Valor obligatorio; falla con un mensaje claro si falta.</summary>
        public static string Obtener(string clave)
        {
            string valor = Leer(clave);
            if (string.IsNullOrWhiteSpace(valor))
                throw new InvalidOperationException($"Falta configurar '{clave}' en los secretos de usuario.");
            return valor;
        }
    }
}
