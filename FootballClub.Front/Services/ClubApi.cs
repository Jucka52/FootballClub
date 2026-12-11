using System.Net.Http.Json;
using FootballClub.Domain;
namespace FootballClub.Front.Services;
public class ClubApi(HttpClient http)
{
    public async Task<List<T>> List<T>(string route) => await http.GetFromJsonAsync<List<T>>("api/" + route) ?? new();
    public async Task<T> Get<T>(string route, Guid id) => (await http.GetFromJsonAsync<T>($"api/{route}/{id}"))!;
    public async Task Save<T>(string route, T item) where T : IEntity
    {
        using var response = item.Id == Guid.Empty ? await http.PostAsJsonAsync("api/" + route, item) : await http.PutAsJsonAsync($"api/{route}/{item.Id}", item);
        await Check(response);
    }
    public async Task Delete(string route, Guid id) { using var response = await http.DeleteAsync($"api/{route}/{id}"); await Check(response); }
    private static async Task Check(HttpResponseMessage response)
    {
        if (!response.IsSuccessStatusCode) throw new InvalidOperationException((await response.Content.ReadAsStringAsync()).Trim('"'));
    }
}
