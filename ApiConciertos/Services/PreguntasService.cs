using ApiConciertos.DAO;
using ApiConciertos.Interfaces;
using ApiConciertos.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiConciertos.Services
{
    public class PreguntasService : IPreguntasService
    {
       

        private readonly ApplicationDbContext _context;

        public PreguntasService(ApplicationDbContext context)
        {
            _context = context;
        }

       

        public async Task<Preguntas> getById(Guid id)  => await _context.Preguntas.FindAsync(id);


        public async Task<Preguntas> Create(Preguntas newPregunta)
        {
            _context.Preguntas.Add(newPregunta);
            await _context.SaveChangesAsync();
            return newPregunta;
        }

       


    }
}
