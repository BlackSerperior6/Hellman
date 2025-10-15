using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Hellman
{
    internal static class FileEncryptor
    {
        public static void EncryptFile(string inputFile, string outputFile, byte[] key)
        {
            using (var aes = Aes.Create())
            {
                aes.Key = key;
                aes.GenerateIV();

                using (var inputStream = File.OpenRead(inputFile))
                using (var outputStream = File.Create(outputFile))
                {
                    outputStream.Write(aes.IV, 0, aes.IV.Length);

                    using (var cryptoStream = new CryptoStream(outputStream, aes.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        inputStream.CopyTo(cryptoStream);
                    }
                }
            }
        }

        public static void DecryptFile(string inputFile, string outputFile, byte[] key)
        {
            using (var aes = Aes.Create())
            {
                using (var inputStream = File.OpenRead(inputFile))
                {
                    byte[] iv = new byte[aes.BlockSize / 8];
                    inputStream.ReadExactly(iv);
                    aes.IV = iv;
                    aes.Key = key;

                    using (var outputStream = File.Create(outputFile))
                    using (var cryptoStream = new CryptoStream(inputStream, aes.CreateDecryptor(), CryptoStreamMode.Read))
                    {
                        cryptoStream.CopyTo(outputStream);
                    }
                }
            }
        }
    }
}
