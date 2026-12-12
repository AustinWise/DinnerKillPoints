using Austin.DkpLib;
using Microsoft.AspNetCore.Components.Forms;
using System.Net.Http.Json;

namespace DkpWeb.Blazor.Services;

public sealed class HttpBillSplitterServices : IBillSplitterServices
{
    private readonly HttpClient mClient;

    public HttpBillSplitterServices(HttpClient httpClient)
    {
        this.mClient = httpClient;
    }

    public async Task<SplitPerson[]> GetAllPeopleAsync()
    {
        return (await mClient.GetFromJsonAsync<SplitPerson[]>("api/Person/")) ?? [];
    }

    public async Task SaveBillSplitResult(BillSplitResult result)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "api/BillSplit");
        JsonContent content = JsonContent.Create(result);
        request.Content = content;
        await mClient.SendAsync(request);
    }
}
