using System;
using System.IO;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;

namespace PushValidator.Services
{
    internal static class EcdsaSignatureVerifier
    {
        internal static bool Verify(string publicKey, string signature, byte[] data)
        {
            if (string.IsNullOrWhiteSpace(signature) || string.IsNullOrWhiteSpace(publicKey) || data == null)
            {
                return false;
            }

            byte[] publicKeyBytes;
            byte[] signatureBytes;
            try
            {
                publicKeyBytes = Convert.FromBase64String(publicKey);
                signatureBytes = Convert.FromBase64String(signature);
            }
            catch (FormatException)
            {
                return false;
            }

            ECPublicKeyParameters key;
            try
            {
                key = PublicKeyFactory.CreateKey(publicKeyBytes) as ECPublicKeyParameters;
            }
            catch (Exception exception) when (exception is IOException
                                             || exception is ArgumentException
                                             || exception is InvalidCastException
                                             || exception is SecurityUtilityException)
            {
                return false;
            }
            if (key == null)
            {
                return false;
            }

            var verifier = SignerUtilities.GetSigner("SHA256withECDSA");
            verifier.Init(false, key);
            verifier.BlockUpdate(data, 0, data.Length);
            return verifier.VerifySignature(signatureBytes);
        }
    }
}
