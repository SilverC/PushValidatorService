using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;

namespace PushValidator.Models.APIModels
{
    public class AddAuthenticationResultModel
    {
        public Guid TransactionId { get; set; }
        public bool Result { get; set; }
        public string CertificateFingerprint { get; set; }
        public string ActualClientIP { get; set; }
        public bool ClientIPMatch { get; set; }
        public string ServerIP { get; set; }
        public string ServerURI { get; set; }
        public string Signature { get; set; }

        public byte[] GetCombinedByteString()
        {
            var data = TransactionId.ToString().ToUpper() + Result.ToString() + CertificateFingerprint + ServerIP + ServerURI;
            Console.WriteLine(data);
            using (var hash = SHA256.Create())
            {
                PrintByteArray(hash.ComputeHash(Encoding.UTF8.GetBytes(data)));
            }
                return Encoding.UTF8.GetBytes(data);
        }

        // Display the byte array in a readable format.
        private static void PrintByteArray(byte[] array)
        {
            for (int i = 0; i < array.Length; i++)
            {
                Console.Write($"{array[i]:X2}");
                if ((i % 4) == 3) Console.Write(" ");
            }
            Console.WriteLine();
        }

        public bool VerifySignature(string publicKey)
        {
            if (string.IsNullOrEmpty(Signature) || string.IsNullOrEmpty(publicKey))
            {
                return false;
            }

            byte[] publicKeyBytes;
            byte[] signatureBytes;
            try
            {
                publicKeyBytes = Convert.FromBase64String(publicKey);
                signatureBytes = Convert.FromBase64String(Signature);
            }
            catch (FormatException)
            {
                return false;
            }

            ECPublicKeyParameters pubkey;
            try
            {
                pubkey = PublicKeyFactory.CreateKey(publicKeyBytes) as ECPublicKeyParameters;
            }
            catch (Exception exception) when (exception is IOException
                                             || exception is ArgumentException
                                             || exception is InvalidCastException
                                             || exception is SecurityUtilityException)
            {
                return false;
            }
            if (pubkey == null)
            {
                return false;
            }

            var dataBytes = GetCombinedByteString();

            Console.WriteLine("Public Key:");
            PrintByteArray(publicKeyBytes);
            Console.WriteLine("-------------------------");
            Console.WriteLine("Signature:");
            PrintByteArray(signatureBytes);
            Console.WriteLine("-------------------------");
            Console.WriteLine("Data: ");
            PrintByteArray(dataBytes);
            Console.WriteLine("-------------------------");

            var signerAlgorithm = "SHA256withECDSA";
            var signer = SignerUtilities.GetSigner(signerAlgorithm);
            signer.Init(false, pubkey);
            signer.BlockUpdate(dataBytes, 0, dataBytes.Length);
            var result = signer.VerifySignature(signatureBytes);

            return result;
        }
    }
}
