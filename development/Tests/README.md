# Development tests

Run commands from the repository root.

## Azure Decision API tests

Run the unit tests with:

```powershell
dotnet test development/Tests/Tests.csproj --configuration Release --filter FullyQualifiedName~AzureOpenAIDecisionFactoryTests
```

The Decision live tests reuse `AzureOpenAiEndpoint` and `AzureOpenAiKey` from
the shared .NET User Secrets store. Set the endpoint to the Foundry resource
URL (`https://YOUR_RESOURCE.services.ai.azure.com`). The tests use the
`Decision-1.1` deployment.

Sign in with Azure CLI for RBAC access. Run all four live cases, covering API-key
and RBAC authentication, with:

```powershell
dotnet test development/Tests/Tests.csproj --configuration Release --filter FullyQualifiedName~AzureOpenAIDecisionFactoryLiveTests
```

Live tests make billable API calls.
