using System.Net.Http;
using System.Text.Json;
using Projeto_CSharp_Integracao.Models;

namespace Projeto_CSharp_Integracao.Services
{
    public class UserService
    {
        private readonly HttpClient _httpClient = new HttpClient();

        public async Task<List<User>> GetUsersAsync()
        {
            var response = await _httpClient.GetAsync("https://jsonplaceholder.typicode.com/users");

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                return JsonSerializer.Deserialize<List<User>>(content, options);
            }

            return new List<User>();
        }
    }
}