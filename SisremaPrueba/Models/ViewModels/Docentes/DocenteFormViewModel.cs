using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace SisremaPrueba.Models.ViewModels.Docentes
{
    public class DocenteFormViewModel
    {

        [Required]
        public Models.Docente Docente { get; set; } = new Models.Docente();
        //public List<Models.Sexo> ListaSexo { get; set; } = new List<Models.Sexo>();
        public IEnumerable<SelectListItem> ListaSexo { get; set; } = [];
        //public IEnumerable<SelectListItem> ListaHabilitado{ get; set; } = [];
        public IEnumerable<SelectListItem> ListaModalidadContrato { get; set; } = [];
        public IEnumerable<SelectListItem> Modalidad { get; set; } = [];

        // multiselect de flete (bitmask)
        public int[]? ModalidadSeleccionados { get; set; }
    }
}
