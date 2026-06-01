using System;
using System.Security.Cryptography;
using System.Text;

namespace ProjectGR1
{
    public static class PasswordHasher
    {
        public static string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                // Переводим текстовый пароль в байты
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));

                // Переводим байты в строку шестнадцатеричного формата (hex)
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2")); // Символ "x2" принудительно делает буквы МЕЛКИМИ
                }
                return builder.ToString();
            }
        }
    }
}