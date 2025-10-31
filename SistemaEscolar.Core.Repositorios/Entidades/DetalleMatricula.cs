using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaEscolar.Core.Repositorios.Entidades
{
    public class DetalleMatricula
    {
        [Key]
        [DisplayName("ID Detalle Matrícula")]
        public int IDDETALLEMATRICULA { get; set; }

        [DisplayName("Matrícula-Alumno")]
        [Required]
        public int IDMATRICULA { get; set; }
        public Matricula? MATRICULA { get; set; }

        [DisplayName("Curso")]
        [Required]
        public int IDCURSO { get; set; }
        public Curso? CURSOS { get; set; }

        [DisplayName("Nota 1")]
        [Column(TypeName = "decimal(5,2)")]
        [Range(typeof(decimal), "0", "20", ErrorMessage = "La nota debe estar entre {1} y {2}.")]
        [DisplayFormat(DataFormatString = "{0:N2}", ApplyFormatInEditMode = true)]
        public decimal? NOTA1 { get; set; }

        [DisplayName("Nota 2")]
        [Column(TypeName = "decimal(5,2)")]
        [Range(typeof(decimal), "0", "20", ErrorMessage = "La nota debe estar entre {1} y {2}.")]
        [DisplayFormat(DataFormatString = "{0:N2}", ApplyFormatInEditMode = true)]
        public decimal? NOTA2 { get; set; }

        [DisplayName("Nota 3")]
        [Column(TypeName = "decimal(5,2)")]
        [Range(typeof(decimal), "0", "20", ErrorMessage = "La nota debe estar entre {1} y {2}.")]
        [DisplayFormat(DataFormatString = "{0:N2}", ApplyFormatInEditMode = true)]
        public decimal? NOTA3 { get; set; }

        [DisplayName("Nota 4")]
        [Column(TypeName = "decimal(5,2)")]
        [Range(typeof(decimal), "0", "20", ErrorMessage = "La nota debe estar entre {1} y {2}.")]
        [DisplayFormat(DataFormatString = "{0:N2}", ApplyFormatInEditMode = true)]
        public decimal? NOTA4 { get; set; }

        [DisplayName("Promedio")]
        [Column(TypeName = "decimal(5,2)")]
        [Range(typeof(decimal), "0", "20", ErrorMessage = "El promedio debe estar entre {1} y {2}.")]
        [DisplayFormat(DataFormatString = "{0:N2}", ApplyFormatInEditMode = true)]

        public decimal? PROMEDIO { get; set; }

    }
}
