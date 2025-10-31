

using System.ComponentModel.DataAnnotations;

namespace SistemaEscolar.Core.Dtos
{
    public class InicioSecionDto
    {
        //Numero de Matricula
        [Required]
      public string Matricula { get; set; }

        //Contraseña
        [Required]  

        public string Contrasena { get; set; }



    }
}
