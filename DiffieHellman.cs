using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hellman
{
    using System;
    using System.Numerics;
    using System.Security.Cryptography;
    using System.Text;

    public class DiffieHellman
    {
        public BigInteger Prime { get; private set; }
        public BigInteger Generator { get; private set; }
        public BigInteger PrivateKey { get; private set; }
        public BigInteger PublicKey { get; private set; }
        public BigInteger SharedSecret { get; private set; }

        public DiffieHellman(int bitLength = 256) => GenerateParameters(bitLength);

        private void GenerateParameters(int bitLength)
        {
            Prime = GeneratePrime(bitLength);

            Generator = 2;

            using (var rng = RandomNumberGenerator.Create())
            {
                byte[] privateKeyBytes = new byte[bitLength / 8];
                rng.GetBytes(privateKeyBytes);
                PrivateKey = new BigInteger(privateKeyBytes);

                if (PrivateKey < 0)
                    PrivateKey = -PrivateKey;

                PrivateKey = PrivateKey % (Prime - 2) + 1;
            }

            PublicKey = BigInteger.ModPow(Generator, PrivateKey, Prime);
        }

        private BigInteger GeneratePrime(int bitLength)
        {
            using (var rng = RandomNumberGenerator.Create())
            {
                while (true)
                {
                    byte[] bytes = new byte[bitLength / 8 + 1];
                    rng.GetBytes(bytes);
                    bytes[bytes.Length - 1] = 0;
                    BigInteger candidate = new BigInteger(bytes);

                    candidate |= (BigInteger.One << (bitLength - 1)) | BigInteger.One;

                    if (candidate > 0 && IsProbablyPrime(candidate))
                        return candidate;
                }
            }
        }

        private bool IsProbablyPrime(BigInteger n, int k = 10)
        {
            if (n == 2 || n == 3)
                return true;
            if (n < 2 || n % 2 == 0)
                return false;

            BigInteger d = n - 1;
            int s = 0;
            while (d % 2 == 0)
            {
                d /= 2;
                s++;
            }

            using (var rng = RandomNumberGenerator.Create())
            {
                for (int i = 0; i < k; i++)
                {
                    byte[] bytes = new byte[n.ToByteArray().Length];
                    BigInteger a;
                    do
                    {
                        rng.GetBytes(bytes);
                        a = new BigInteger(bytes);
                    } while (a < 2 || a >= n - 2);

                    BigInteger x = BigInteger.ModPow(a, d, n);
                    if (x == 1 || x == n - 1)
                        continue;

                    for (int j = 0; j < s - 1; j++)
                    {
                        x = BigInteger.ModPow(x, 2, n);
                        if (x == 1)
                            return false;
                        if (x == n - 1)
                            break;
                    }

                    if (x != n - 1)
                        return false;
                }
            }

            return true;
        }

        public void CalculateSharedSecret(BigInteger otherPublicKey)
        {
            SharedSecret = BigInteger.ModPow(otherPublicKey, PrivateKey, Prime);
        }

        public byte[] GetSharedSecretBytes()
        {
            if (SharedSecret == 0)
                throw new InvalidOperationException("Не удалось посчитать общий секрет");

            byte[] secretBytes = SharedSecret.ToByteArray();

            using (var sha256 = SHA256.Create())
            {
                return sha256.ComputeHash(secretBytes);
            }
        }
    }
}
