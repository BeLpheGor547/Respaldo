using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace SisremaPrueba.Models.ViewModels.Matricula
{
    public class MatriculaFormViewModel
    {
        [Required]
        public Models.Matricula Matricula {get;set;} = new Models.Matricula();

        public IEnumerable<SelectListItem> ListaPeriodo { get; set; } = [];
        //public IEnumerable<SelectListItem> ListaHabilitado{ get; set; } = [];
        public IEnumerable<SelectListItem> ListaGrados{ get; set; } = [];

        public IEnumerable<SelectListItem> ListaSecciones { get; set; } = [];

        public IEnumerable<SelectListItem> ListaAlumnos { get; set; } = [];


    }
}
