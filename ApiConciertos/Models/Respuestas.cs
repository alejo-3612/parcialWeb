using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiConciertos.Models
{
    public class Respuestas
    {

        //SE agrega el dataAnnotation de Key para que EF (Entity Framework) conozca cuál es la llave primaria
        [Key]
        //Se agrega DataAnnotation para que el ID se genere automáticamente con la propiedad NewID()
        // para columnas UNIQUEIDENTIFIER
        public Guid id_respuesta { get; set; }


        // Los DataAnnotation nos ayudan a agregar reglas y validaciones que serían muy tediosas de replicar
        // con condiciones u otras clases de estructuras
        [Required(ErrorMessage = "Debe ingresar la respuesta")]

        public string contenido { get; set; }

        [Required]
        public Guid idPregunta { get; set; } 

        [ForeignKey("idPregunta")]
        public Preguntas? IdPregunta { get; set; }

        public DateTime fecha_creacion { get; set; } = DateTime.Now;
        
    }
}
