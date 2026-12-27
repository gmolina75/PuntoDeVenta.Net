using System;
using System.Security.Cryptography;
using System.Text;

namespace OpenPOS.Servicios.Helpers
{
    /// <summary>
    /// Helper para encriptar y desencriptar credenciales sensibles usando DPAPI (Windows only).
    /// </summary>
    public static class CredentialHelper
    {
        /// <summary>
        /// Encripta un texto usando DPAPI (Data Protection API) de Windows.
        /// Devuelve una cadena hexadecimal que puede almacenarse de forma segura.
        /// </summary>
        /// <param name="plaintext">Texto a encriptar</param>
        /// <returns>Cadena hexadecimal encriptada</returns>
        public static string Encrypt(string plaintext)
        {
            if (string.IsNullOrEmpty(plaintext))
                return string.Empty;

            byte[] plaintextBytes = Encoding.UTF8.GetBytes(plaintext);
            byte[] encryptedBytes = ProtectedData.Protect(
                plaintextBytes,
                null,
                DataProtectionScope.CurrentUser
            );
            return ToHexString(encryptedBytes);
        }

        /// <summary>
        /// Desencripta un texto previamente encriptado con Encrypt().
        /// </summary>
        /// <param name="hexString">Cadena hexadecimal encriptada</param>
        /// <returns>Texto desencriptado</returns>
        public static string Decrypt(string hexString)
        {
            if (string.IsNullOrEmpty(hexString))
                return string.Empty;

            byte[] encryptedBytes = FromHexString(hexString);
            byte[] plaintextBytes = ProtectedData.Unprotect(
                encryptedBytes,
                null,
                DataProtectionScope.CurrentUser
            );
            return Encoding.UTF8.GetString(plaintextBytes);
        }

        private static string ToHexString(byte[] bytes)
        {
            StringBuilder sb = new StringBuilder();
            foreach (byte b in bytes)
            {
                sb.Append(b.ToString("x2"));
            }
            return sb.ToString();
        }

        private static byte[] FromHexString(string hex)
        {
            int len = hex.Length / 2;
            byte[] bytes = new byte[len];
            for (int i = 0; i < len; i++)
            {
                bytes[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
            }
            return bytes;
        }
    }
}
