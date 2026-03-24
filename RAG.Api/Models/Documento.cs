namespace RAG.Api.Models
{
    public class Documento
    {
        public int Id { get; set; }

        public string Conteudo { get; set; } = string.Empty;

        public float[] Embedding { get; set; } = Array.Empty<float>();
    }
}
