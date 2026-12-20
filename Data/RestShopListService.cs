using PetreusMihaelaLab7.Models;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http.Json;
using System.Text;

namespace PetreusMihaelaLab7.Data
{
    public class RestShopListService : IShopListService
    {
        readonly HttpClient client;
        public RestShopListService(HttpClient client)
        {
            this.client = client;
        }
        // GET api/shoplists → 200 OK + listele in format JSON
        public async Task<List<ShopList>> GetShopListsAsync()
        {
            return await client.GetFromJsonAsync<List<ShopList>>("api/shoplists")
           ?? [];
        }
        // lista noua (ID = 0) → POST; lista existenta → PUT
        public async Task SaveShopListAsync(ShopList slist)
        {
            HttpResponseMessage response = slist.ID == 0
            ? await client.PostAsJsonAsync("api/shoplists", slist)
            : await client.PutAsJsonAsync($"api/shoplists/{slist.ID}", slist);

            if (response.StatusCode == HttpStatusCode.Conflict)
            {
                var message = await response.Content.ReadAsStringAsync();
                throw new InvalidOperationException(
                    string.IsNullOrWhiteSpace(message)
                        ? "Există deja o listă cu această descriere."
                        : message.Trim('"'));
            }

            response.EnsureSuccessStatusCode();
        }
        public async Task<List<ShopList>> SearchShopListsAsync(string text)
        {
            var encoded = Uri.EscapeDataString(text ?? string.Empty);
            return await client.GetFromJsonAsync<List<ShopList>>($"api/shoplists/search?text={encoded}") ?? [];
        }

        // DELETE api/shoplists/{id} → 204 No Content
        public async Task DeleteShopListAsync(ShopList slist)
        {
            HttpResponseMessage response = await
           client.DeleteAsync($"api/shoplists/{slist.ID}");
            response.EnsureSuccessStatusCode();
        }
    }
}
