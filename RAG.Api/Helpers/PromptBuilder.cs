using RAG.Api.Models;

namespace RAG.Api.Helpers
{
    public class PromptBuilder
    {
        public string Montar(List<Documento> documentos, string pergunta)
        {
            var contexto = string.Join("\n\n",
                documentos.Select(d => d.Conteudo));

            return $"""
                    Você é um assistente que responde usando apenas o contexto abaixo.

                    CONTEXTO:
                    {contexto}

                    PERGUNTA:
                    {pergunta}

                    Se a resposta não estiver no contexto, diga que não encontrou.
             """;
        }
    }
}
