using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SisremaPrueba.Models.ViewModels.Matricula
{
    public class MatriculaFilterViewModel
    {
        public int? IDMATRICULA { get; set; }

        public string? NUMEROMATRICULA { get; set; }

        public int? IDPERIODO { get; set; }//Fk
        public IEnumerable<SelectListItem> ListaPeriodo { get; set; } = Enumerable.Empty<SelectListItem>();

        [DataType(DataType.Date)] public DateTime? FECHAINICIO { get; set; }
        [DataType(DataType.Date)] public DateTime? FECHAFIN { get; set; }
      
        [DataType(DataType.Date)]

        public byte? IDGRADO { get; set; }
        public IEnumerable<SelectListItem> ListaGrados { get; set; } = Enumerable.Empty<SelectListItem>();

        public int? IDSECCION { get; set; }//Fk
        public IEnumerable<SelectListItem> ListaSecciones { get; set; } = Enumerable.Empty<SelectListItem>();

        public int? IIDALUMNO { get; set; }//Fk
        public IEnumerable<SelectListItem> ListaAlumnos { get; set; } = Enumerable.Empty<SelectListItem>();



        public bool MostrarTodos { get; set; }

        // Paginación
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;





    }
}
