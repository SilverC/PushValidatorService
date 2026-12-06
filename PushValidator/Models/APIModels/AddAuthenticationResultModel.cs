using System;
using System.Text;
using PushValidator.Services;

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
            return Encoding.UTF8.GetBytes(data);
        }

        public bool VerifySignature(string publicKey)
        {
            return EcdsaSignatureVerifier.Verify(publicKey, Signature, GetCombinedByteString());
        }
    }
}
