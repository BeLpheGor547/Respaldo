using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace SisremaPrueba.Models.ViewModels.DetalleMatricula
{
    public class DetalleMatriculaFormViewModel
    {
        [Required]
        public Models.DetalleMatricula ListaDetalleMatricula { get; set; } = new Models.DetalleMatricula();

        public IEnumerable<SelectListItem> ListaMatricula { get; set; } = [];
        //public IEnumerable<SelectListItem> ListaHabilitado{ get; set; } = [];
        public IEnumerable<SelectListItem> ListaCurso { get; set; } = [];

       
    }
}
