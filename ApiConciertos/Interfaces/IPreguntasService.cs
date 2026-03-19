using ApiConciertos.Models;

namespace ApiConciertos.Interfaces
{
    public interface IPreguntasService
    {
        Task<Preguntas> getById(Guid id);
        Task<Preguntas> Create(Preguntas preguntas);

        
    }
}
