using RAG.Api.Data;
using RAG.Api.Helpers;

namespace RAG.Api.Services
{
    public class RAGService
    {
        private readonly OllamaService _ollama;
        private readonly DatabaseService _database;
        private readonly PromptBuilder _promptBuilder;

        public RAGService(
            OllamaService ollama,
            DatabaseService database,
            PromptBuilder promptBuilder)
        {
            _ollama = ollama;
            _database = database;
            _promptBuilder = promptBuilder;
        }

        public async Task IndexarAsync(string texto)
        {
            var embedding = await _ollama.GerarEmbeddingAsync(texto);
            await _database.SalvarDocumentoAsync(texto, embedding);
        }

        public async Task<string> PerguntarAsync(string pergunta)
        {
            var embeddingPergunta = await _ollama.GerarEmbeddingAsync(pergunta);

            var documentos = await _database.BuscarSimilaresAsync(embeddingPergunta);

            var prompt = _promptBuilder.Montar(documentos, pergunta);

            var resposta = await _ollama.GerarRespostaAsync(prompt);

            return resposta;
        }
    }
}
