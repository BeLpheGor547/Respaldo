using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SisremaPrueba.Infrastructure;
using SisremaPrueba.Models;
using SisremaPrueba.Models.ViewModels.DetalleMatricula;
using SisremaPrueba.Models.ViewModels.Matricula;
using SistemaEmpresarial.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DetalleMatriculaEntity = SisremaPrueba.Models.DetalleMatricula;


namespace SisremaPrueba.Controllers
{
    public class DetalleMatriculaController : Controller
    {
        private readonly AppDbContext _context;

        public DetalleMatriculaController(AppDbContext context)
        {
            _context = context;
        }
        private async Task<DetalleMatriculaFilterViewModel> HydrateFilterAsync(DetalleMatriculaFilterViewModel f)
        {
            f.ListaMatricula = await _context.Matriculas.AsNoTracking()
                .OrderBy(x => x.NUMEROMATRICULA)
                .Select(x => new SelectListItem(x.NUMEROMATRICULA, x.IDMATRICULA.ToString(),
                                                f.IDMATRICULA == x.IDMATRICULA))
                .ToListAsync();


            f.ListaCurso = await _context.Cursos.AsNoTracking()
                .OrderBy(x => x.IDCURSO)
                .Select(x => new SelectListItem(x.NOMBRE, x.IDCURSO.ToString(),
                                                f.IDCURSO == x.IDCURSO))
                .ToListAsync();

          
            return f;
        }
        [HttpGet]
        public async Task<IActionResult> Index(
          [Bind(Prefix = "Filtro")] DetalleMatriculaFilterViewModel filtro,
          string? mode)
        {
            filtro.Page = filtro.Page <= 0 ? 1 : filtro.Page;
            filtro.PageSize = 10;
            await HydrateFilterAsync(filtro);

            IQueryable<DetalleMatriculaEntity> q = _context.DetalleMatriculas
                .AsNoTracking()
                .Include(p => p.MATRICULA)
                .Include(p => p.CURSOS);
               

            bool aplicarFiltro = mode == "filter" ||
                (!filtro.MostrarTodos && (
                    filtro.IDDETALLEMATRICULA.HasValue ||
                    filtro.IDMATRICULA.HasValue ||
                    filtro.IDCURSO.HasValue ||
                    filtro.NOTA1.HasValue ||
                    filtro.NOTA2.HasValue ||
                    filtro.NOTA3.HasValue ||
                    filtro.NOTA4.HasValue ||
                    filtro.PROMEDIO.HasValue));

            if (aplicarFiltro)
            {
                if (filtro.IDDETALLEMATRICULA.HasValue) q = q.Where(p => p.IDDETALLEMATRICULA == filtro.IDDETALLEMATRICULA.Value);
                if (filtro.IDMATRICULA.HasValue) q = q.Where(p => p.IDMATRICULA == filtro.IDMATRICULA.Value);
                if (filtro.IDCURSO.HasValue) q = q.Where(p => p.IDCURSO == filtro.IDCURSO.Value);
                if (filtro.NOTA1.HasValue) q = q.Where(p => p.NOTA1 == filtro.NOTA1.Value);
                if (filtro.NOTA2.HasValue) q = q.Where(p => p.NOTA2 == filtro.NOTA2.Value);
                if (filtro.NOTA3.HasValue) q = q.Where(p => p.NOTA3 == filtro.NOTA3.Value);
                if (filtro.NOTA4.HasValue) q = q.Where(p => p.NOTA4 == filtro.NOTA4.Value);
                if (filtro.PROMEDIO.HasValue) q = q.Where(p => p.PROMEDIO == filtro.PROMEDIO.Value);
            }

            var paged = await PaginatedList<DetalleMatriculaEntity>.CreateAsync(q, filtro.Page, filtro.PageSize);
            var vm = new DetalleMatriculaIndexViewModel { Filtro = filtro, Resultados = paged };
            return View(vm);
        }


        // GET: DetalleMatricula
        /*  public async Task<IActionResult> Index()
          {
              var appDbContext = _context.DetalleMatriculas.Include(d => d.CURSOS).Include(d => d.MATRICULA);
              return View(await appDbContext.ToListAsync());
          }*/
        private async Task<DetalleMatriculaFormViewModel> BuildFormVMAsync(DetalleMatricula? p = null)
        {
            var vm = new DetalleMatriculaFormViewModel
            {
                ListaDetalleMatricula = p ?? new DetalleMatriculaEntity
                {

                },
                ListaMatricula = await _context.Matriculas.AsNoTracking()
                    .OrderBy(x => x.IDMATRICULA)
                    .Select(x => new SelectListItem(
                        x.ALUMNO != null
                            ? (x.ALUMNO.APPATERNO + " " + x.ALUMNO.APMATERNO + " " + x.ALUMNO.NOMBRE)
                            : x.IDMATRICULA.ToString(),
                        x.IDMATRICULA.ToString(),
                        p != null && p.IDMATRICULA == x.IDMATRICULA))
                    .ToListAsync(),
                /*ListaMatricula = await _context.Matriculas.AsNoTracking()
                    .OrderBy(x => x.IDMATRICULA)
                    .Select(x => new SelectListItem(x.ALUMNO.ToString(), x.IDMATRICULA.ToString(),
                                                    p != null && p.IDMATRICULA == x.IDMATRICULA))
                    .ToListAsync(),*/

                ListaCurso = await _context.Cursos.AsNoTracking()
                    .OrderBy(x => x.IDCURSO)
                    .Select(x => new SelectListItem(x.NOMBRE, x.IDCURSO.ToString(),
                                                    p != null && p.IDCURSO == x.IDCURSO))

                    .ToListAsync(),
            };


            return vm;
        }

        // GET: DetalleMatricula/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            var p = await _context.DetalleMatriculas
               .Include(x => x.MATRICULA)
               .Include(x => x.CURSOS)
               .AsNoTracking()
               .FirstOrDefaultAsync(x => x.IDDETALLEMATRICULA == id);
            if (p == null) return NotFound();
            return View(p);
        }

        // GET: DetalleMatricula/Create
        public async Task<IActionResult> Create()
        {
            var vm = await BuildFormVMAsync();
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DetalleMatriculaFormViewModel vm)
        {
            if (vm is null) return BadRequest();

            // Calcular promedio seguro en servidor (promedia notas no nulas)
            var notas = new[] { vm.ListaDetalleMatricula.NOTA1, vm.ListaDetalleMatricula.NOTA2, vm.ListaDetalleMatricula.NOTA3, vm.ListaDetalleMatricula.NOTA4 }
                .Where(n => n.HasValue)
                .Select(n => n!.Value)
                .ToArray();
            vm.ListaDetalleMatricula.PROMEDIO = notas.Length > 0 ? Math.Round(notas.Average(), 2) : (decimal?)null;

            // Punto importante: coloca un breakpoint aquí y revisa vm.ListaDetalleMatricula
            if (!ModelState.IsValid)
            {
                // Recolecta errores para depuración (usa ILogger en producción)
                var errores = ModelState
                    .Where(kvp => kvp.Value.Errors.Count > 0)
                    .Select(kvp => new { Key = kvp.Key, Errors = kvp.Value.Errors.Select(e => e.ErrorMessage).ToArray() })
                    .ToList();

                System.Diagnostics.Debug.WriteLine("ModelState inválido en Create DetalleMatricula:");
                foreach (var e in errores)
                {
                    System.Diagnostics.Debug.WriteLine($"{e.Key}: {string.Join("; ", e.Errors)}");
                }

                // Rehidrata listas para que la vista vuelva a renderizar correctamente con los mismos valores del formulario
                var reload = await BuildFormVMAsync(vm.ListaDetalleMatricula);
                reload.ListaDetalleMatricula = vm.ListaDetalleMatricula; // conserva valores del formulario
                return View(reload);
            }

            _context.DetalleMatriculas.Add(vm.ListaDetalleMatricula);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        // POST: DetalleMatricula/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        /*  [HttpPost]
          [ValidateAntiForgeryToken]

          public async Task<IActionResult> Create(DetalleMatriculaFormViewModel vm)
          {
              if (!ModelState.IsValid)
              {
                  var reload = await BuildFormVMAsync(vm.ListaDetalleMatricula);


                  return View(reload);
              }
              _context.Add(vm.ListaDetalleMatricula);
              await _context.SaveChangesAsync();
              return RedirectToAction(nameof(Index));
          }*/

        // GET: DetalleMatricula/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            var p = await _context.DetalleMatriculas.FindAsync(id);
            if (p == null) return NotFound();

            var vm = await BuildFormVMAsync(p);
            return View(vm);
        }

        // POST: DetalleMatricula/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DetalleMatriculaFormViewModel vm)

        {
            if (vm is null) return BadRequest();
            if (id != vm.ListaDetalleMatricula.IDDETALLEMATRICULA) 
                return NotFound();

            var notas = new[] { vm.ListaDetalleMatricula.NOTA1, vm.ListaDetalleMatricula.NOTA2, vm.ListaDetalleMatricula.NOTA3, vm.ListaDetalleMatricula.NOTA4 }
                        .Where(n => n.HasValue)
                        .Select(n => n!.Value)
                        .ToArray();
            vm.ListaDetalleMatricula.PROMEDIO = notas.Length > 0 ? Math.Round(notas.Average(), 2) : (decimal?)null;

            if (!ModelState.IsValid)
            {
                var vmWithLists = await BuildFormVMAsync(vm.ListaDetalleMatricula);
                vmWithLists.ListaDetalleMatricula = vm.ListaDetalleMatricula;
                return View(vmWithLists);
            }

            _context.Entry(vm.ListaDetalleMatricula).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: DetalleMatricula/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            var p = await _context.DetalleMatriculas
              .Include(x => x.MATRICULA)
                 .Include(x => x.CURSOS)
                
              .AsNoTracking()
              .FirstOrDefaultAsync(x => x.IDDETALLEMATRICULA == id);
            if (p == null) return NotFound();
            return View(p);
        }

        // POST: DetalleMatricula/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var detallematricula = await _context.DetalleMatriculas.FindAsync(id);
            if (detallematricula != null)
            {
                _context.DetalleMatriculas.Remove(detallematricula);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        //Acción JSON
        [HttpGet]
        public async Task<IActionResult> Search(string? term, int take = 20)
        {
            var q = _context.DetalleMatriculas.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(term)) q = q.Where(p => EF.Functions.Like(p.IDMATRICULA.ToString(), $"%{term}%"));
            var items = await q.OrderBy(p => p.IDMATRICULA).Take(take)
                .Select(p => new { p.IDDETALLEMATRICULA, p.IDMATRICULA, p.IDCURSO })
                .ToListAsync();
            return Json(items);
        }

        //Filtro Producto
        // GET: /Producto/LookupMeta
        // Devuelve listas para popular el modal (líneas y estatus)
        [HttpGet]
        public async Task<IActionResult> LookupMeta()
        {
            var lineas = await _context.Cursos.AsNoTracking()
                .OrderBy(x => x.NOMBRE)
                .Select(x => new { id = x.IDCURSO, nombre = x.NOMBRE })
                .ToListAsync();

         

            return Json(new { lineas });
        }

        // GET: /Producto/Lookup
        // Filtro para el modal: id, lineaId, term (nombre contiene), status (lista), take (límite)
        [HttpGet]
        public async Task<IActionResult> Lookup(int? id, int? lineaId, string? term,
                                                [FromQuery] List<char> status, int take = 50)
        {
            var q = _context.DetalleMatriculas.AsNoTracking()
                .Include(p => p.IDMATRICULA)
                .Include(p => p.IDCURSO)
                .AsQueryable();

            if (id.HasValue) q = q.Where(p => p.IDDETALLEMATRICULA == id.Value);
            if (lineaId.HasValue) q = q.Where(p => p.IDMATRICULA == lineaId.Value);
            if (lineaId.HasValue) q = q.Where(p => p.IDCURSO == lineaId.Value);

            var items = await q.OrderBy(p => p.IDMATRICULA).Take(take)
                .Select(p => new
                {
                    p.IDMATRICULA,

                    DetalleMatricula = p.CURSOS!.NOMBRE,
                   
                })
                .ToListAsync();

            return Json(items);
        }
        private bool DetalleMatriculaExists(int id)
        {
            return _context.DetalleMatriculas.Any(e => e.IDDETALLEMATRICULA == id);
        }
    }
}
