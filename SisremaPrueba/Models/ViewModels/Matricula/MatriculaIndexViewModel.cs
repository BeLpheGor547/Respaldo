using SisremaPrueba.Infrastructure;
using SisremaPrueba.Models.ViewModels.Alumno;

namespace SisremaPrueba.Models.ViewModels.Matricula
{
    public class MatriculaIndexViewModel
    {
        public MatriculaFilterViewModel Filtro { get; set; } = new MatriculaFilterViewModel();
        public PaginatedList<Models.Matricula>? Resultados { get; set; }

    }
}
