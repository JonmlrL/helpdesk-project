using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;

namespace HelpDesk.Utils
{
    public static class RandomPassword
    {
        /// <summary>
        ///   genera de manera aleatoria una clave nueva
        /// </summary>
        /// <remarks>
        ///        
        /// </remarks>
        /// <returns>
        ///     ## Success
        ///         Retorna la clave generada
        ///     ## Failed
        ///         
        /// </returns>
        /// 
        public static string GenerarClaveAleatoria()
        {
            const string caracteresValidos = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890";
            var random = new Random();
            var claveAleatoria = new StringBuilder();

            // Generar una clave aleatoria de 8 caracteres
            for (int i = 0; i < 10; i++)
            {
                int indiceCaracter = random.Next(caracteresValidos.Length);
                claveAleatoria.Append(caracteresValidos[indiceCaracter]);
            }

            return claveAleatoria.ToString();
        }
    }
}