using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ApiConciertos.Interfaces;
using ApiConciertos.Models;
using System.Security.Claims;
using ApiConciertos.Services;

namespace Replica.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RespuestaController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        private readonly IRespuestasService _respuestaService;

        public RespuestaController(IRespuestasService respuestaService)
        {
            _respuestaService = respuestaService;
        }


        [HttpPost]
        public async Task<IActionResult> Create([FromBody]  RespuestaService newRespuesta)
        {

            var createdRespuesta = await _respuestaService.Create(newRespuesta);
            return Ok(createdRespuesta);
        }

        [HttpPatch("{id}/enjoy")]
        public async Task<IActionResult> EnjoiTicket(Guid id)
        {

            return await _ticketService.ValidateTk(id) ? Ok("Enjoi the event") : NotFound();
        }

        [HttpPatch("{id}/cancell")]
        public async Task<IActionResult> CancelTicket(Guid id)
        {
            return await _ticketService.CancelTk(id) ? Ok("Ticket was cancelled") : NotFound();
        }
    }
}