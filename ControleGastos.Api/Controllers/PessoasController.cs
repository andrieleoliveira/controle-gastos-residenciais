using ControleGastos.Api.Entities;
using Microsoft.AspNetCore.Mvc;

namespace ControleGastos.Api.Controllers
{
    [ApiController]
    [Route("api/pessoas")]
    public class PessoasController : ControllerBase
    {
        private static readonly List<Pessoa> pessoas = new();

        [HttpGet]
        public ActionResult<List<Pessoa>> Listar()
        {
            return pessoas;
        }

        [HttpPost]
        public ActionResult<Pessoa> Cadastrar(Pessoa pessoa)
        {
            pessoa.Id = pessoas.Count + 1;
            pessoas.Add(pessoa);
            return Ok(pessoa);
        }
    }
}