using SisremaPrueba.Infrastructure;

namespace SisremaPrueba.Models.ViewModels.Alumno
{
    public class AlumnoIndexViewModel
    {
        public AlumnoFilterViewModel Filtro { get; set; } = new AlumnoFilterViewModel();
        public PaginatedList<Models.Alumno>? Resultados { get; set; }


    }
}
