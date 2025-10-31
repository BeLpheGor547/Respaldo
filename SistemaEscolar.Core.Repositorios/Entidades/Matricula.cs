using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SistemaEscolar.Core.Repositorios.Entidades
{
    public class Matricula
    {
        [Key]
        public int IDMATRICULA { get; set; }

        [DisplayName("Número de matrícula")]
        [StringLength(50)]
     
        public string? NUMEROMATRICULA { get; set; }


        [DisplayName("Periodos")]
        [Required]
        public int IDPERIODO { get; set; }//Fk
        public Periodo? PERIODO { get; set; }

        [DisplayName("Fecha de inicio")]
        [DataType(DataType.Date)]
        public DateTime? FECHAINICIO { get; set; } //

        [DisplayName("Fecha de Fin")]
        [DataType(DataType.Date)]
        public DateTime? FECHAFIN { get; set; } //
             
        

        [DisplayName("Grado")]
        [Required]
        public byte IDGRADO { get; set; }//Fk
     
        public Grado? GRADO { get; set; }

        [DisplayName("Seccion")]
        [Required]
        public int? IDSECCION { get; set; }//Fk
        public Seccion? SECCION { get; set; }

        [DisplayName("Alumno")]
        [Required]
        public int? IIDALUMNO { get; set; }//Fk
        public Alumno? ALUMNO { get; set; }






    }
}
