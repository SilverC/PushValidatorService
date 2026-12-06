using PushValidator.Library;
using PushValidator.SDK;
using Xunit;

namespace PushValidator.Tests
{
    public class SdkTests
    {
        internal static bool Validate(GetAuthenticationResultModel result)
        {
            return Web.ValidateResponse(TestData.Secret, result,
                new[] { "198.51.100.5" }, new[] { "test-fingerprint" }, new[] { "login.example.test" });
        }

        [Fact]
        public void GenerateRequestMatchesKnownHmacVectorAndJsonContract()
        {
            var request = Web.GenerateRequest(TestData.Secret, TestData.ApplicationId.ToString(),
                "192.0.2.10", "alice@example.test");

            Assert.Equal(TestData.ApplicationId.ToString(), (string)request["ApplicationId"]);
            Assert.Equal("192.0.2.10", (string)request["ClientIP"]);
            Assert.Equal("alice@example.test", (string)request["UserName"]);
            Assert.Equal("DNp8C57/XrApT2jImVlVbzoNuNnrPAr+5gaK98YJOMY=", (string)request["Signature"]);
        }

        [Fact]
        public void ValidateResponseAcceptsKnownHmacVector()
        {
            var response = TestData.Response();
            response.Signature = "wNIVO6Vsqq699SKA8/Vvy7wKA03wb8GnMc0slqobt/s=";
            Assert.True(Validate(response));
        }

        [Fact]
        public void AuthenticDenialRemainsDistinctFromApproval()
        {
            var response = TestData.Response(false);
            Assert.True(Validate(response));
            Assert.False(response.Result);
        }

        [Theory]
        [InlineData("payload")]
        [InlineData("ip")]
        [InlineData("certificate")]
        [InlineData("host")]
        public void ValidateResponseRejectsTamperingAndUnexpectedServers(string change)
        {
            var response = TestData.Response();
            if (change == "payload") response.Result = false;
            if (change == "ip") response.ServerIP = "203.0.113.8";
            if (change == "certificate") response.CertificateFingerprint = "unexpected-certificate";
            if (change == "host") response.ServerURI = "https://unexpected.example.test/sign-in";
            if (change != "payload") TestData.SignResponse(response);

            Assert.False(Validate(response));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("invalid-base64!")]
        [InlineData("AA==")]
        public void ValidateResponseRejectsMalformedSignatures(string signature)
        {
            var response = TestData.Response();
            response.Signature = signature;
            Assert.False(Validate(response));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("/relative")]
        [InlineData("https://")]
        public void ValidateResponseRejectsMalformedServerUris(string uri)
        {
            var response = TestData.Response();
            response.ServerURI = uri;
            TestData.SignResponse(response);
            Assert.False(Validate(response));
        }

        [Fact]
        public void ValidateResponseRejectsMissingResponse()
        {
            Assert.False(Validate(null));
        }
    }
}
