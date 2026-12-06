using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PushValidator.Data;
using PushValidator.Models;

namespace PushValidator.Tests
{
    internal sealed class ServiceFixture : IDisposable
    {
        private readonly string databasePath = Path.Combine(Path.GetTempPath(), "pushvalidator-" + Guid.NewGuid() + ".db");
        private readonly TestServer server;
        internal HttpClient Client { get; }

        internal ServiceFixture()
        {
            var root = new DirectoryInfo(AppContext.BaseDirectory);
            while (root != null && !File.Exists(Path.Combine(root.FullName, "PushValidator.sln"))) root = root.Parent;
            if (root == null) throw new InvalidOperationException("Could not locate the repository root.");

            server = new TestServer(new WebHostBuilder()
                .UseEnvironment("Testing")
                .UseContentRoot(Path.Combine(root.FullName, "PushValidator"))
                .UseSetting(WebHostDefaults.ApplicationKey, typeof(Startup).Assembly.GetName().Name)
                .ConfigureAppConfiguration((context, configuration) =>
                {
                    configuration.Sources.Clear();
                    configuration.AddInMemoryCollection(new Dictionary<string, string>
                    {
                        ["ConnectionStrings:DefaultConnection"] = "Data Source=" + databasePath,
                        ["APNS:CertificatePath"] = "/nonexistent/test-only-apns.pfx",
                        ["APNS:CertificatePassword"] = "test-only-password"
                    });
                })
                .UseStartup<Startup>());
            Client = server.CreateClient();
            WithDatabase(db => db.Database.EnsureCreated());
        }

        internal void WithDatabase(Action<ApplicationDbContext> action)
        {
            using (var scope = server.Host.Services.CreateScope())
            {
                action(scope.ServiceProvider.GetRequiredService<ApplicationDbContext>());
            }
        }

        internal void SeedApplication()
        {
            WithDatabase(db =>
            {
                db.Applications.Add(new ApplicationModel
                {
                    Id = TestData.ApplicationId,
                    Name = "Test application",
                    Key = TestData.Secret,
                    UserId = "test-user"
                });
                db.SaveChanges();
            });
        }

        internal void SeedTransaction()
        {
            SeedApplication();
            WithDatabase(db =>
            {
                db.Transactions.Add(new TransactionModel
                {
                    Id = TestData.TransactionId,
                    ApplicationId = TestData.ApplicationId,
                    UserId = "test-user",
                    UserName = "alice@example.test",
                    ClientIP = "192.0.2.10"
                });
                db.Devices.Add(new DeviceModel
                {
                    Id = Guid.NewGuid(),
                    UserId = "test-user",
                    PublicKey = TestData.PublicKey,
                    DeviceToken = "test-only-no-push-delivery",
                    Registered = true
                });
                db.SaveChanges();
            });
        }

        public void Dispose()
        {
            Client.Dispose();
            server.Dispose();
            File.Delete(databasePath);
        }
    }
}
