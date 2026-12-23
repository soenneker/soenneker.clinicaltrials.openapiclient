using System.Threading.Tasks;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Soenneker.ClinicalTrials.OpenApiClient.Tests;

public sealed class ClinicalTrialsOpenApiClientTests
{
    [Test]
    public async Task SetsDefaultServerAndPreservesOverrides()
    {
        using var adapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider());
        _ = new ClinicalTrialsOpenApiClient(adapter);
        await Assert.That(adapter.BaseUrl.TrimEnd('/')).IsEqualTo("https://clinicaltrials.gov/api/v2");
        adapter.BaseUrl = "https://example.org";
        _ = new ClinicalTrialsOpenApiClient(adapter);
        await Assert.That(adapter.BaseUrl).IsEqualTo("https://example.org");
    }
}
