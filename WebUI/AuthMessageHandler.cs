using System.Net;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Components;
using WebUI.Services;

namespace WebUI
{
    public class AuthMessageHandler : DelegatingHandler
    {
        private readonly LocalStorage _localStorage;
        private readonly NavigationManager _navigation;

        public AuthMessageHandler(
            LocalStorage localStorage,
            NavigationManager navigation)
        {
            _localStorage = localStorage;
            _navigation = navigation;
        }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            var token = await _localStorage.GetItemAsync("accessToken");

            if (!string.IsNullOrWhiteSpace(token))
            {
                request.Headers.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }

            var response = await base.SendAsync(request, cancellationToken);

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                await _localStorage.RemoveItemAsync("accessToken");
                _navigation.NavigateTo("/login", true);
            }

            return response;
        }
    }
}
