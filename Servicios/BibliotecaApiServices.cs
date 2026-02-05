namespace ImportadoraApi.Servicios;

public class BibliotecaApiServices
{
    private readonly HttpClient _httpClient;

    public BibliotecaApiServices(IHttpClientFactory httpClient)
    {
        _httpClient = httpClient.CreateClient("BibliotecaApi") ;
    }

    public async Task<List<LibroDto>> GetLibros()
    {
        var response = await _httpClient.GetAsync("api/libro");
        if(!response.IsSuccessStatusCode)
        {
            throw new Exception("Error al obtener los libros");
        }
        return await response.Content.ReadFromJsonAsync<List<LibroDto>>();
    }
}