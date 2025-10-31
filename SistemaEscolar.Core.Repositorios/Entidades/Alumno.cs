using System.ComponentModel;
using System.ComponentModel.DataAnnotations;


namespace SistemaEscolar.Core.Repositorios.Entidades
{
    [Flags]
    public enum HABILITADO
    {
        Ninguno = 0,
        Activo = 1 << 0,
        Inactivo = 1 << 1, //=2
        Baja = 1 << 2 //=4
    }
    public class Alumno
    {
        [Key]
        public int IIDALUMNO { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Nombre")]
        public string NOMBRE { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Apellido Paterno")]
        public string APPATERNO { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Apellido Materno")]
        public string APMATERNO { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de Nacimiento")]
        public DateTime FECHANACIMIENTO { get; set; } 

        [Display(Name = "Sexo")]
        [Required]
        public int IIDSEXO { get; set; }
        public Sexo? SEXO { get; set; }

        [StringLength(15)]
        [Display(Name = "Teléfono")]
        public string TELEFONO { get; set; }

       /* [StringLength(20)]
        [Display(Name = "Contraseña")]
        public string contraseña { get; set; }*/

        [Display(Name = "Habilitado")]
        [Required]
        public HABILITADO BHABILITADO { get; set; } = HABILITADO.Ninguno;
        public string MATRICULA { get; set; }
        public string Contrasena { get; set; }
    }
}

