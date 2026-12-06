# PushValidator

PushValidator service, shared protocol models, and .NET SDK.

## Validation

The solution retains its existing .NET Core 2.1 target. GitHub Actions restores and
builds all projects, then runs the service and SDK tests using the official
Microsoft .NET Core 2.1 Bionic SDK image pinned by digest in
`.github/workflows/dotnet.yml`. Microsoft continues to host the archived image on
[MCR](https://devblogs.microsoft.com/dotnet/net-core-2-1-container-images-will-be-deleted-from-docker-hub/).
The framework is out of support; this validation does not upgrade the runtime.

With a compatible SDK, the equivalent commands are:

```sh
dotnet restore PushValidator.sln
dotnet build PushValidator.sln --configuration Release --no-restore
dotnet test tests/PushValidator.Tests/PushValidator.Tests.csproj --configuration Release --no-build --no-restore
```

The tests check request HMAC vectors, response authentication and server matching,
malformed input rejection, signed device decisions, persisted results, and replay
rejection. Integration tests use the real MVC pipeline with an in-memory HTTP
test server, a disposable SQLite database, and public test-only cryptographic
keys. They do not invoke APNS delivery or load production configuration. CI allows
network access for package restore, then builds and tests with container networking
disabled. Test reports are retained as workflow artifacts.
