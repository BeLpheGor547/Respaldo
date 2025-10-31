using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace SisremaPrueba.Models.ViewModels.Alumno
{
    public class AlumnoFilterViewModel
    {

        public int? IIDALUMNO { get; set; }

        [Display(Name = "Patrón de Nombre")] 
        public string? NOMBRE { get; set; }

        [Display(Name = "Apellido Paterno")]
        public string? APPATERNO { get; set; }

        [Display(Name = "Apellido Materno")]
        public string? APMATERNO { get; set; }

        // Fecha (alta/modif/ninguna) + rango
        [DataType(DataType.Date)] public DateTime? FECHANACIMIENTO { get; set; }
      
        public int? IIDSEXO { get; set; }
        public IEnumerable<SelectListItem> ListaSexo { get; set; } = Enumerable.Empty<SelectListItem>();

        [Display(Name = "Teléfono")]
        public string? TELEFONO { get; set; }


        // Habilitado (flags múltiple)

       
        [Display(Name = "Contraseña")]
        public string? CONTRASEÑA { get; set; }
        public List<int> HabilitadosSeleccionados { get; set; } = new();
        public IEnumerable<SelectListItem> Habilitados { get; set; } = Enumerable.Empty<SelectListItem>();
         
            
             
        public bool MostrarTodos { get; set; }

        // Paginación
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
