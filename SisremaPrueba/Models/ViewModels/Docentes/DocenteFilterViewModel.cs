using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SisremaPrueba.Models.ViewModels.Docentes
{
    public class DocenteFilterViewModel
    {
        public int? IDDOCENTE { get; set; }

        [Display(Name = "Patrón de Nombre")]
        public string? NOMBRE { get; set; }

        [Display(Name = "Apellido Paterno")]
        public string? APPATERNO { get; set; }

        [Display(Name = "Apellido Materno")]
        public string? APMATERNO { get; set; }

        
        public int? IIDSEXO { get; set; }
        public IEnumerable<SelectListItem> ListaSexo { get; set; } = Enumerable.Empty<SelectListItem>();

        
        [DisplayName("Dirección")]
        public string? DIRECCION { get; set; } 


        
        [DisplayName("Teléfono celular")]
        public string? TELEFONOCELULAR { get; set; } 

       
        [DisplayName("Teléfono fijo")]
        public string? TELEFONOFIJO { get; set; } 

      
        [DisplayName("Correo electrónico")]
        public string? EMAIL { get; set; } 

        // Fecha (alta/modif/ninguna) + rango
        [DataType(DataType.Date)] 
        public DateTime? FECHACONTRATO { get; set; }

        
        public int? IDMODALIDADCONTRATO { get; set; }
        public IEnumerable<SelectListItem> ListaModalidadContrato { get; set; } = Enumerable.Empty<SelectListItem>();


        public List<int> ModalidadSeleccionados { get; set; } = new();
        public IEnumerable<SelectListItem> Modalidad { get; set; } = Enumerable.Empty<SelectListItem>();



        public bool MostrarTodos { get; set; }

        // Paginación
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
