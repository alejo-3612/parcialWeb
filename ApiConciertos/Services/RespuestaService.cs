using ApiConciertos.DAO;
using ApiConciertos.Interfaces;
using ApiConciertos.Models;
using Microsoft.EntityFrameworkCore;
using System.Net.Sockets;

namespace ApiConciertos.Services
{
    public class RespuestaService : IRespuestasService
    {
        private readonly ApplicationDbContext _context;

        public RespuestaService(ApplicationDbContext context)
        {
            _context = context;
        }


        public async Task<Respuestas> Create(Respuestas newRespuesta, Guid id, string estado)
        {
            int PreguntaExiste = _context.Preguntas.Where(p => p.id_pregunta == newRespuesta.idPregunta).Count();
            if (PreguntaExiste == 0) throw new Exception("Pregunta not found");
            //Agregamos el registro a la lista
            _context.Respuestas.Add(newRespuesta);
            var pregunta = await _context.Preguntas.FindAsync(newRespuesta.IdPregunta);
            await _context.SaveChangesAsync();
            ChangeStatus( id,  estado);
            return newRespuesta;
        }
        public async Task<Preguntas> ChangeStatus(Guid id,string estado)
        {
            // Verificamos si existe o no el registro
            var pregunta = await _context.Preguntas.FindAsync(id);
            if (pregunta == null) return null;

            pregunta.estado = "Resuelta";
            _context.Preguntas.Update(pregunta);

            await _context.SaveChangesAsync();

            return pregunta;
        }

        
    }
}
