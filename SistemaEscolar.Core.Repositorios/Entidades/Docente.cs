using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaEscolar.Core.Repositorios.Entidades
{
    [Flags]
    public enum Modalidad
    {

        Ninguno = 0,
        Presencia = 1 << 0,
        Hibrido = 1 << 1, //=2
        Linea = 1 << 2 //=4

    }

    public class Docente
    {
        [Key]
        public int IDDOCENTE { get; set; }

        [Required]
        [StringLength(50)]
        [DisplayName("Nombre")]
        public string NOMBRE { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        [DisplayName("Apellido paterno")]
        public string APPATERNO { get; set; } = string.Empty;
        [Required]
        [StringLength(50)]
        [DisplayName("Apellido materno")]
        public string APMATERNO { get; set; } = string.Empty;
       
        [Display(Name = "Sexo")]
        [Required]
        public int IIDSEXO { get; set; }
        public Sexo? SEXO { get; set; }

        [StringLength(15)]
        [DisplayName("Dirección")]
        public string DIRECCION { get; set; } = string.Empty;

        [Phone]
        [StringLength(15)]
        [DisplayName("Teléfono celular")]
        public string TELEFONOCELULAR { get; set; } = string.Empty;

        [Phone]
        [StringLength(15)]
        [DisplayName("Teléfono fijo")]
        public string TELEFONOFIJO { get; set; } = string.Empty;

        [EmailAddress]
        [StringLength(100)]
        [DisplayName("Correo electrónico")]
        public string EMAIL { get; set; } = string.Empty;

       
        [DisplayName("Fecha de contrato")]
        [DataType(DataType.Date)]
        public DateTime? FECHACONTRATO { get; set; }
           

        [Display(Name = "Modalidad de contrato")]
        [Required]
        public int IDMODALIDADCONTRATO { get; set; }
        public ModalidadContrato? MODALIDADCONTRATO { get; set; }

        [Display(Name = "Modalidad")]
        [Required]
        public Modalidad BMODALIDAD { get; set; } = Modalidad.Ninguno;


    }
}
