using RAG.Api.Models;
using RAG.Api.Models.Ollama;

namespace RAG.Api.Services
{
    public class OllamaService
    {

        private readonly HttpClient _httpClient;

        public OllamaService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri("http://localhost:11434");
        }

        public async Task<float[]> GerarEmbeddingAsync(string texto)
        {
            var requestBody = new
            {
                model = "nomic-embed-text",
                prompt = texto
            };

            var response = await _httpClient.PostAsJsonAsync("/api/embeddings", requestBody);

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<OllamaEmbeddingResponse>();

            return result?.Embedding ?? Array.Empty<float>();
        }
        public async Task<string> GerarRespostaAsync(string prompt)
        {
            var request = new
            {
                model = "llama3", // ou o modelo que você está usando
                prompt = prompt,
                stream = false
            };

            var response = await _httpClient.PostAsJsonAsync(
                "http://localhost:11434/api/generate",
                request);

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<OllamaGenerateResponse>();

            return result?.response ?? "";
        }

    }
}
