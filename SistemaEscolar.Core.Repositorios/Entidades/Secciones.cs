using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SistemaEscolar.Core.Repositorios.Entidades
{
    public class Periodo
    {
        [Key]
        [DisplayName("Periodo ")]
        public int IDPERIODO { get; set; }
        [Required, StringLength(20)]
        public string NOMBRE { get; set; } = string.Empty;
 
  
}
    public class Grado
    {
        [Key]
        public byte IDGRADO { get; set; }
        [Required, StringLength(20)]
        public string NOMBRE { get; set; } = string.Empty;
    }
    public class Seccion
    {
        [Key]
        public int IDSECCION { get; set; }
        [Required, StringLength(20)]
        public string NOMBRE { get; set; } = string.Empty;

    }

    public class Curso
    {
        [Key]
        public int IDCURSO { get; set; }
        [Required, StringLength(50)]
        public string NOMBRE { get; set; } = string.Empty;
        [Required, StringLength(200)]
        public string DESCRIPCION { get; set; } = string.Empty;


    }

      public class DocentePeriodo
    {
        [Key]
        public int IDDOCENTEPERIODO { get; set; }
        [Required, StringLength(50)]
        public int IDDOCENTE { get; set; }
        public Docente? DOCENTE { get; set; }
        [Required, StringLength(50)]
        public int IDPERIODO { get; set; }
        public Periodo? PERIODO { get; set; }

    }
    public class ModalidadContrato
    {
        [Key]
        public int IDMODALIDADCONTRATO {get; set; }
        [Required, StringLength(50)]

        public string NOMBRE { get; set; } = string.Empty;

        [Required, StringLength(200)]

        public string DESCRIPCION { get; set; }= string.Empty;

    }




}
