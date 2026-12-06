using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using PushValidator.Models.APIModels;
using Xunit;

namespace PushValidator.Tests
{
    public class VerificationEndpointTests
    {
        private static TestVerifyModel Request()
        {
            var decision = TestData.DeviceResult();
            return new TestVerifyModel
            {
                Key = TestData.PublicKey,
                Signature = decision.Signature,
                Data = "AAAAAAAA-BBBB-CCCC-DDDD-EEEEEEEEEEEETruetest-fingerprint198.51.100.5https://login.example.test/sign-in"
            };
        }

        private static Task<HttpResponseMessage> Submit(ServiceFixture fixture, TestVerifyModel request)
        {
            return fixture.Client.PostAsync("/Transaction/TestVerify",
                new StringContent(JsonConvert.SerializeObject(request), Encoding.UTF8, "application/json"));
        }

        [Fact]
        public async Task DiagnosticVerificationPreservesValidAndTamperedResultContract()
        {
            using (var fixture = new ServiceFixture())
            {
                var request = Request();
                var valid = await Submit(fixture, request);
                Assert.Equal(HttpStatusCode.OK, valid.StatusCode);
                Assert.True(JsonConvert.DeserializeObject<bool>(await valid.Content.ReadAsStringAsync()));

                request.Data += "tampered";
                var invalid = await Submit(fixture, request);
                Assert.Equal(HttpStatusCode.OK, invalid.StatusCode);
                Assert.False(JsonConvert.DeserializeObject<bool>(await invalid.Content.ReadAsStringAsync()));
            }
        }

        [Theory]
        [InlineData("key", null)]
        [InlineData("key", "   ")]
        [InlineData("key", "invalid-base64!")]
        [InlineData("key", "AA==")]
        [InlineData("key", TestData.NonEcPublicKey)]
        [InlineData("signature", null)]
        [InlineData("signature", "invalid-base64!")]
        [InlineData("signature", "AA==")]
        public async Task DiagnosticVerificationRejectsMalformedCryptoInputs(string field, string value)
        {
            using (var fixture = new ServiceFixture())
            {
                var request = Request();
                if (field == "key") request.Key = value;
                else request.Signature = value;
                var response = await Submit(fixture, request);
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
                Assert.False(JsonConvert.DeserializeObject<bool>(await response.Content.ReadAsStringAsync()));
            }
        }

        [Fact]
        public async Task DiagnosticVerificationRejectsMissingPayloadOrData()
        {
            using (var fixture = new ServiceFixture())
            {
                var empty = await Submit(fixture, null);
                Assert.Equal(HttpStatusCode.BadRequest, empty.StatusCode);
                var request = Request();
                request.Data = null;
                var missingData = await Submit(fixture, request);
                Assert.Equal(HttpStatusCode.BadRequest, missingData.StatusCode);
            }
        }
    }
}
