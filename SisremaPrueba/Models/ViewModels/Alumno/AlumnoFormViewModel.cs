using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace SisremaPrueba.Models.ViewModels.Alumno
{
    public class AlumnoFormViewModel
    {
        [Required]
        public Models.Alumno Alumno { get; set; } = new Models.Alumno();
        //public List<Models.Sexo> ListaSexo { get; set; } = new List<Models.Sexo>();
        public IEnumerable<SelectListItem> ListaSexo { get; set; } = [];
        //public IEnumerable<SelectListItem> ListaHabilitado{ get; set; } = [];
        public IEnumerable<SelectListItem> Habilitados { get; set; } = [];

        // multiselect de flete (bitmask)
        public int[]? HabilitadosSeleccionados { get; set; }

    }
}
