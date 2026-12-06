using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using PushValidator.Library;
using PushValidator.SDK;
using Xunit;

namespace PushValidator.Tests
{
    public class TransactionTests
    {
        private static StringContent Json(object value)
        {
            return new StringContent(JsonConvert.SerializeObject(value), Encoding.UTF8, "application/json");
        }

        [Fact]
        public async Task UnknownApplicationAndTransactionReturnNotFound()
        {
            using (var fixture = new ServiceFixture())
            {
                var request = Web.GenerateRequest(TestData.Secret, TestData.ApplicationId.ToString(),
                    "192.0.2.10", "alice@example.test");
                var login = await fixture.Client.PostAsync("/Transaction/LoginAttempt", Json(request));
                Assert.Equal(HttpStatusCode.NotFound, login.StatusCode);
                var result = await fixture.Client.GetAsync("/Transaction/CheckAuthentication?transactionId=" + TestData.TransactionId);
                Assert.Equal(HttpStatusCode.NotFound, result.StatusCode);
            }
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("invalid-base64!")]
        [InlineData("AA==")]
        [InlineData("AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA=")]
        public async Task InvalidLoginSignatureIsRejectedWithoutCreatingTransaction(string signature)
        {
            using (var fixture = new ServiceFixture())
            {
                fixture.SeedApplication();
                var request = Web.GenerateRequest(TestData.Secret, TestData.ApplicationId.ToString(),
                    "192.0.2.10", "alice@example.test");
                request["Signature"] = signature;
                var response = await fixture.Client.PostAsync("/Transaction/LoginAttempt", Json(request));
                Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
                fixture.WithDatabase(db => Assert.Empty(db.Transactions));
            }
        }

        [Fact]
        public async Task NullRequestBodiesReturnBadRequest()
        {
            using (var fixture = new ServiceFixture())
            {
                var login = await fixture.Client.PostAsync("/Transaction/LoginAttempt", Json(null));
                Assert.Equal(HttpStatusCode.BadRequest, login.StatusCode);
                var result = await fixture.Client.PutAsync("/Transaction/SubmitAuthenticationResult", Json(null));
                Assert.Equal(HttpStatusCode.BadRequest, result.StatusCode);
                fixture.WithDatabase(db =>
                {
                    Assert.Empty(db.Transactions);
                    Assert.Empty(db.AuthenticationResults);
                });
            }
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task SignedDeviceDecisionIsStoredReturnedAndValidatedBySdk(bool approved)
        {
            using (var fixture = new ServiceFixture())
            {
                fixture.SeedTransaction();
                var decision = TestData.DeviceResult(approved);
                var submission = await fixture.Client.PutAsync("/Transaction/SubmitAuthenticationResult", Json(decision));
                Assert.Equal(HttpStatusCode.OK, submission.StatusCode);

                var response = await fixture.Client.GetAsync("/Transaction/CheckAuthentication?transactionId=" + TestData.TransactionId);
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
                var result = JsonConvert.DeserializeObject<GetAuthenticationResultModel>(await response.Content.ReadAsStringAsync());
                Assert.Equal(TestData.TransactionId, result.TransactionId);
                Assert.Equal(approved, result.Result);
                Assert.Equal(decision.ActualClientIP, result.ActualClientIP);
                Assert.Equal(decision.ClientIPMatch, result.ClientIPMatch);
                Assert.True(SdkTests.Validate(result));
                fixture.WithDatabase(db => Assert.Single(db.AuthenticationResults));

                var replay = await fixture.Client.PutAsync("/Transaction/SubmitAuthenticationResult", Json(decision));
                Assert.Equal(HttpStatusCode.BadRequest, replay.StatusCode);
                fixture.WithDatabase(db => Assert.Single(db.AuthenticationResults));
            }
        }

        [Fact]
        public async Task TamperedDeviceDecisionIsRejectedWithoutStoringResult()
        {
            using (var fixture = new ServiceFixture())
            {
                fixture.SeedTransaction();
                var decision = TestData.DeviceResult();
                decision.Result = false;
                var response = await fixture.Client.PutAsync("/Transaction/SubmitAuthenticationResult", Json(decision));
                Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
                fixture.WithDatabase(db => Assert.Empty(db.AuthenticationResults));
            }
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("invalid-base64!")]
        [InlineData("AA==")]
        public async Task MalformedDeviceSignatureIsRejectedWithoutStoringResult(string signature)
        {
            using (var fixture = new ServiceFixture())
            {
                fixture.SeedTransaction();
                var decision = TestData.DeviceResult();
                decision.Signature = signature;
                var response = await fixture.Client.PutAsync("/Transaction/SubmitAuthenticationResult", Json(decision));
                Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
                fixture.WithDatabase(db => Assert.Empty(db.AuthenticationResults));
            }
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("invalid-base64!")]
        [InlineData("AA==")]
        [InlineData("MAA=")]
        [InlineData("   ")]
        [InlineData(TestData.NonEcPublicKey)]
        public async Task InvalidDevicePublicKeyIsRejectedWithoutStoringResult(string publicKey)
        {
            using (var fixture = new ServiceFixture())
            {
                fixture.SeedTransaction();
                fixture.WithDatabase(db =>
                {
                    db.Devices.Single().PublicKey = publicKey;
                    db.SaveChanges();
                });
                var response = await fixture.Client.PutAsync("/Transaction/SubmitAuthenticationResult", Json(TestData.DeviceResult()));
                Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
                fixture.WithDatabase(db => Assert.Empty(db.AuthenticationResults));
            }
        }
    }
}
