using System;
using System.Security.Cryptography;
using System.Text;
using Org.BouncyCastle.Security;
using PushValidator.Library;
using PushValidator.Models.APIModels;

namespace PushValidator.Tests
{
    internal static class TestData
    {
        // Public, deterministic fixtures. These keys must never be used by a real service.
        internal const string Secret = "AAECAwQFBgcICQoLDA0ODxAREhMUFRYXGBkaGxwdHh8=";
        internal const string PublicKey = "MFkwEwYHKoZIzj0CAQYIKoZIzj0DAQcDQgAE+1A4jylJjQqTrSXsTDQDe508w8ykeH62/tq+KzAD6sifd2XKnWKI5v9zT1zQjzpZIc9UshuzmLUKwNJXf6B0cg==";
        internal const string NonEcPublicKey = "MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEAnKXgvCurcLWeAcUxYQma16fcMhMO5Zq1McQSqWNO//3UnkqxKenF0hqohlKrl42MZA4JgMUh7RMULWivC0j9UxZFUnYs0NF5H0tb0zxglzSF7x1SwqGMbRF/d1EyFZylodviQUVKZa26JP1quK97wp19qtG6RbXe5L9VxYo7adeMLVqcrO7yUR3QduLWUmaz7cSedKfA/YC4++tIADh9I1q4JK9lcZLsdtrmq3R0mD3gQd6lcZ2yvqygmWyWMtg4Mx/xVlwexr03Zt7jk28rjvRpC7uco+SCfzc864TcWM6ygQFYs7/ObURryyx9j/OxaCDGQ5VnXrwV9mVA5krCNQIDAQAB";
        private const string PrivateKey = "MIGHAgEAMBMGByqGSM49AgEGCCqGSM49AwEHBG0wawIBAQQgAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAdbzRWhRANCAAT7UDiPKUmNCpOtJexMNAN7nTzDzKR4frb+2r4rMAPqyJ93ZcqdYojm/3NPXNCPOlkhz1SyG7OYtQrA0ld/oHRy";
        internal static readonly Guid ApplicationId = Guid.Parse("11111111-2222-3333-4444-555555555555");
        internal static readonly Guid TransactionId = Guid.Parse("aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee");

        internal static GetAuthenticationResultModel Response(bool approved = true)
        {
            var response = new GetAuthenticationResultModel
            {
                TransactionId = TransactionId,
                Result = approved,
                CertificateFingerprint = "test-fingerprint",
                ActualClientIP = "192.0.2.10",
                ClientIPMatch = true,
                ServerIP = "198.51.100.5",
                ServerURI = "https://login.example.test/sign-in"
            };
            SignResponse(response);
            return response;
        }

        internal static void SignResponse(GetAuthenticationResultModel response)
        {
            var data = Encoding.UTF8.GetBytes(response.TransactionId.ToString() + response.Result.ToString()
                + response.CertificateFingerprint + response.ServerIP + response.ServerURI);
            using (var hmac = new HMACSHA256(Convert.FromBase64String(Secret)))
            {
                response.Signature = Convert.ToBase64String(hmac.ComputeHash(data));
            }
        }

        internal static AddAuthenticationResultModel DeviceResult(bool approved = true)
        {
            var response = Response(approved);
            var model = new AddAuthenticationResultModel
            {
                TransactionId = response.TransactionId,
                Result = response.Result,
                CertificateFingerprint = response.CertificateFingerprint,
                ActualClientIP = response.ActualClientIP,
                ClientIPMatch = response.ClientIPMatch,
                ServerIP = response.ServerIP,
                ServerURI = response.ServerURI
            };
            // Device protocol uses uppercase GUIDs, unlike the service-to-SDK HMAC protocol.
            var data = Encoding.UTF8.GetBytes(model.TransactionId.ToString().ToUpperInvariant()
                + model.Result.ToString() + model.CertificateFingerprint + model.ServerIP + model.ServerURI);
            var signer = SignerUtilities.GetSigner("SHA256withECDSA");
            signer.Init(true, PrivateKeyFactory.CreateKey(Convert.FromBase64String(PrivateKey)));
            signer.BlockUpdate(data, 0, data.Length);
            model.Signature = Convert.ToBase64String(signer.GenerateSignature());
            return model;
        }
    }
}
