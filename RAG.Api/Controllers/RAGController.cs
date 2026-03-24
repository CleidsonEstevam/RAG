using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RAG.Api.Models;
using RAG.Api.Services;

namespace RAG.Api.Controllers
{
    [ApiController]
    [Route("api/rag")]
    public class RAGController : ControllerBase
    {
        private readonly RAGService _ragService;

        public RAGController(RAGService ragService)
        {
            _ragService = ragService;
        }

        [HttpPost("indexar")]
        public async Task<IActionResult> Indexar(IndexarRequest request)
        {
            await _ragService.IndexarAsync(request.Texto);
            return Ok();
        }

        [HttpPost("perguntar")]
        public async Task<IActionResult> Perguntar(PerguntaRequest request)
        {
            var resposta = await _ragService.PerguntarAsync(request.Pergunta);
            return Ok(resposta);
        }
    }
}
