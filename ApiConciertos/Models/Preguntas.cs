using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiConciertos.Models
{
    public class Preguntas
    {
        //SE agrega el dataAnnotation de Key para que EF (Entity Framework) conozca cuál es la llave primaria
        [Key]
        //Se agrega DataAnnotation para que el ID se genere automáticamente con la propiedad NewID()
        // para columnas UNIQUEIDENTIFIER
       
        public Guid id_pregunta { get; set; }

        // Relación con Eventos
        public string enunciado { get; set; }

        public string categoria { get; set; }

        public string estado { get; set; } = "Sin resolver";
        // Para poner la fecha por defecto y no enviarla en el body reemplace la línea de arriba por esta de abajo
        //public DateTime FechaCompra { get; set; } = DateTime.UtcNow;

    }
}
