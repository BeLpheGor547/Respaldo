using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace SisremaPrueba.Models.ViewModels.DetalleMatricula
{
    public class DetalleMatriculaFilterViewModel
    {
        public int? IDDETALLEMATRICULA { get; set; }

        public int? IDMATRICULA { get; set; }
      
        public IEnumerable<SelectListItem> ListaMatricula{ get; set; } = Enumerable.Empty<SelectListItem>();

        public int? IDCURSO { get; set; }

        public IEnumerable<SelectListItem> ListaCurso { get; set; } = Enumerable.Empty<SelectListItem>();

        public decimal? NOTA1 { get; set; }

        [Display(Name = "Nota 2")]
        [Range(typeof(decimal), "0", "20", ErrorMessage = "La nota debe estar entre {1} y {2}.")]
        [DisplayFormat(DataFormatString = "{0:N2}", ApplyFormatInEditMode = true)]

        public decimal? NOTA2 { get; set; }
        [Display(Name = "Nota 3")]
        [Range(typeof(decimal), "0", "20", ErrorMessage = "La nota debe estar entre {1} y {2}.")]
        [DisplayFormat(DataFormatString = "{0:N2}", ApplyFormatInEditMode = true)]

        public decimal? NOTA3 { get; set; }
        [Display(Name = "Nota 1")]
        [Range(typeof(decimal), "0", "20", ErrorMessage = "La nota debe estar entre {1} y {2}.")]
        [DisplayFormat(DataFormatString = "{0:N2}", ApplyFormatInEditMode = true)]

        public decimal? NOTA4 { get; set; }

        [Display(Name = "Promedio")]
        [Range(typeof(decimal), "0", "20", ErrorMessage = "El promedio debe estar entre {1} y {2}.")]
        [DisplayFormat(DataFormatString = "{0:N2}", ApplyFormatInEditMode = true)]

       public decimal? PROMEDIO { get; set; }


        public bool MostrarTodos { get; set; }

        // Paginación
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;



    }
}
