using ClaimDocument.Application.Claims.DTOs;
using ClaimDocument.Application.Common.Models;
using Microsoft.AspNetCore.Components.Forms;
using System.Net.Http.Json;
using static WebUI.Pages.Claims.CreateClaim;

namespace WebUI.Services
{
    public class ClaimService
    {
        private readonly HttpClient _http;

        public ClaimService(HttpClient http)
        {
            _http = http;
        }

        public async Task<int?> CreateClaim(CreateClaimRequest model, IBrowserFile? file)
        {
            using var content = new MultipartFormDataContent();

            content.Add(new StringContent(model.Number), "Number");
            content.Add(new StringContent(model.Description ?? ""), "Description");
            content.Add(new StringContent(model.Amount.ToString()), "Amount");

            if (file != null)
            {
                var streamContent = new StreamContent(file.OpenReadStream(10 * 1024 * 1024));
                streamContent.Headers.ContentType =
                    new System.Net.Http.Headers.MediaTypeHeaderValue(file.ContentType);

                content.Add(streamContent, "File", file.Name);
            }

            var response = await _http.PostAsync("api/claims", content);

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<int>();
        }


        public async Task<ClaimDto?> GetClaimAsync(int id)
        {
            var response = await _http.GetAsync($"/api/claims/{id}");

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<ClaimDto>();
        }

        public async Task<Result<PaginatedList<ClaimDto>>> GetClaimsAsync(
            int pageNumber,
            int pageSize,
            CancellationToken ct = default)
        {
            var url = $"api/claims?pageNumber={pageNumber}&pageSize={pageSize}";

            var response = await _http.GetAsync(url, ct);

            if (!response.IsSuccessStatusCode)
                return Result<PaginatedList<ClaimDto>>
                    .Failure(new[] { $"API Error: {response.StatusCode}" });

            var data = await response.Content
                .ReadFromJsonAsync<PaginatedList<ClaimDto>>(cancellationToken: ct);

            return data is null
                ? Result<PaginatedList<ClaimDto>>
                    .Failure(new[] { "Empty response" })
                : Result<PaginatedList<ClaimDto>>
                    .Success(data);
        }

    }
}
