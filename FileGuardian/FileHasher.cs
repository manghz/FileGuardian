using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace FileGuardian
{
    /// <summary>
    /// Proporciona funciones para calcular hashes SHA-256 en archivos.
    /// Incluye lógica de reintentos para evitar errores cuando un archivo está en uso
    /// </summary>
    public static class FileHasher
    {
        /// <summary>
        /// Calcula el hash 256 de un archivo especificado
        /// Si el archivo está siendo utilizado por otro proceso, reintenta varias veces antes de fallar.
        /// </summary>
        /// <param name="filePath">Ruta completa del archivo a procesar</param>
        /// <returns>
        /// Cadena hexadecimal con el hash SHA-256 si la lectura fue exitosa.
        /// En caso de que el archivo permanezca bloqueado tras varios intentos
        /// </returns>
        public static string ComputeHash(string filePath)
        {
            int retries = 5;
            int delay = 200; // milisegundos

            for (int i = 0; i < retries; i++)
            {
                try
                {
                    //Crear instancia de SHA256 y abrir el archivo con permisos compartidos
                    using var sha = SHA256.Create();
                    using var stream = File.Open(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                    var hash = sha.ComputeHash(stream);
                    return BitConverter.ToString(hash).Replace("-", "");
                }
                catch (IOException)
                {
                    // Archivo en uso esperar y reintentar
                    Thread.Sleep(delay);
                }
            }

            // Si después de varios intentos sigue sin poder leer  avisamos
            return "FILE_LOCKED";
        }
    }
}
