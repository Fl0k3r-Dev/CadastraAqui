using CadastraAqui.Application.Commands.ProdutoCommands;
using CadastraAqui.Application.DTOs;
using CadastraAqui.Application.Queries.ProdutoQuery;
using CadastraAqui.Core.Notifications;
using CadastraAqui.Domain.Repositories;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace CadastraAqui.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProdutoController : ControllerBase
    {
        IMediator _mediator;
        private readonly INotificationService _notification;
        private readonly IProdutoRepository _produtoRepository;

        public ProdutoController(IMediator mediator,
                       INotificationService notification,
                       IProdutoRepository produtoRepository)
        {
            _mediator = mediator;
            _notification = notification;
            _produtoRepository = produtoRepository;
        }

        [HttpGet]
        public async Task<IActionResult> ObterPaginado([FromQuery] ObterPaginadoQuery query)
        {
            var result = await _mediator.Send(query);

            if (_notification.HasNotifications())
            {
                return BadRequest(new { Errors = _notification.GetNotifications() });
            }

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObterPorId(Guid id)
        {
            var query = new ObterPorIdQuery(id);
            var result = await _mediator.Send(query);

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Criar([FromBody] ProdutoDTO item)
        {
            var command = new InserirCommand(item.Nome, item.Descricao, item.Preco, item.QuantidadeEstoque);
            var result = await _mediator.Send(command);

            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Atualizar(Guid id, [FromBody] ProdutoDTO item)
        {
            var command = new EditarCommand(id, item.Nome, item.Descricao, item.Preco, item.QuantidadeEstoque);
            var result = await _mediator.Send(command);

            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Deletar(Guid id)
        {
            var command = new DeletarCommand(id);
            var result = await _mediator.Send(command);

            return Ok(result);
        }
    }
}
