using ApiConciertos.Models;

namespace ApiConciertos.Interfaces
{
    public interface IRespuestasService
    {              
        Task<Respuestas?> Create(Respuestas respuestas, Guid id, string estado);
               
    }
}
