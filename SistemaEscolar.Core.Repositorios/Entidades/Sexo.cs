using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SistemaEscolar.Core.Repositorios.Entidades
{
    public class Sexo
    {
        [Key]
       
        public int IIDSEXO{get;set;} 
        [Required]
        [StringLength(50)]
        public string NOMBRE { get; set; } = string.Empty;
 
    }
}
