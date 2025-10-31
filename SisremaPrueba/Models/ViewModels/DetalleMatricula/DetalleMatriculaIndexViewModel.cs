using SisremaPrueba.Infrastructure;
using SisremaPrueba.Models.ViewModels.Matricula;

namespace SisremaPrueba.Models.ViewModels.DetalleMatricula
{
    public class DetalleMatriculaIndexViewModel
    {
        public DetalleMatriculaFilterViewModel Filtro { get; set; } = new DetalleMatriculaFilterViewModel();
        public PaginatedList<Models.DetalleMatricula>? Resultados { get; set; }

    }
}
