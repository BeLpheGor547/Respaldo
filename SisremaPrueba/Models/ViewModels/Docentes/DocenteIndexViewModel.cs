using SisremaPrueba.Infrastructure;
using SisremaPrueba.Models.ViewModels.Alumno;

namespace SisremaPrueba.Models.ViewModels.Docentes
{
    public class DocenteIndexViewModel
    {
        public DocenteFilterViewModel Filtro { get; set; } = new DocenteFilterViewModel();
        public PaginatedList<Models.Docente>? Resultados { get; set; }
    }
}
