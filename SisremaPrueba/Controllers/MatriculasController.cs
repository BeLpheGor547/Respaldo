using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SisremaPrueba.Infrastructure;
using SisremaPrueba.Models;
using SisremaPrueba.Models.ViewModels.Matricula;
using SistemaEmpresarial.Data;
using MatriculaEntity = SisremaPrueba.Models.Matricula;

namespace SisremaPrueba.Controllers
{
    public class MatriculasController : Controller
    {
        private readonly AppDbContext _context;

        public MatriculasController(AppDbContext context)
        {
            _context = context;
        }
        // ---------- INDEX: FILTRO + PAGINACIÓN ----------
        private async Task<MatriculaFilterViewModel> HydrateFilterAsync(MatriculaFilterViewModel f)
        {
            f.ListaPeriodo = await _context.Periodos.AsNoTracking()
                .OrderBy(x => x.NOMBRE)
                .Select(x => new SelectListItem(x.NOMBRE, x.IDPERIODO.ToString(),
                                                f.IDPERIODO == x.IDPERIODO))
                .ToListAsync();

            f.ListaGrados = await _context.Grados.AsNoTracking()
                .OrderBy(x => x.IDGRADO)
                .Select(x => new SelectListItem(x.NOMBRE, x.IDGRADO.ToString(),
                                                f.IDGRADO == x.IDGRADO))
                .ToListAsync();
            f.ListaSecciones = await _context.Secciones.AsNoTracking()
                .OrderBy(x => x.NOMBRE)
                .Select(x => new SelectListItem(x.NOMBRE, x.IDSECCION.ToString(),
                                                f.IDSECCION == x.IDSECCION))
                .ToListAsync();

            f.ListaAlumnos = await _context.Alumnos.AsNoTracking()
                .OrderBy(x => x.NOMBRE)
                .Select(x => new SelectListItem(x.NOMBRE, x.IIDALUMNO.ToString(),
                                                f.IIDALUMNO == x.IIDALUMNO))
                .ToListAsync();


            return f;
        }
        private async Task<MatriculaFormViewModel> BuildFormVMAsync(Matricula? m = null)
        {
            var vm = new MatriculaFormViewModel
            {

                Matricula = m ?? new MatriculaEntity
                {
                    FECHAINICIO = DateTime.Now,
                    FECHAFIN = DateTime.Now.AddMonths(10)

                },


                ListaPeriodo = await _context.Periodos.AsNoTracking()
                    .OrderBy(x => x.NOMBRE)
                    .Select(x => new SelectListItem(x.NOMBRE, x.IDPERIODO.ToString(),
                                                    m != null && m.IDPERIODO == x.IDPERIODO))
                    .ToListAsync(),
                ListaGrados = await _context.Grados.AsNoTracking()
                    .OrderBy(x => x.IDGRADO)
                    .Select(x => new SelectListItem(x.NOMBRE, x.IDGRADO.ToString(),
                                                    m != null && m.IDGRADO == x.IDGRADO))
                    .ToListAsync(),
                ListaSecciones = await _context.Secciones.AsNoTracking()
                    .OrderBy(x => x.NOMBRE)
                    .Select(x => new SelectListItem(x.NOMBRE, x.IDSECCION.ToString(),
                                                    m != null && m.IDSECCION == x.IDSECCION))
                    .ToListAsync(),
                ListaAlumnos = await _context.Alumnos.AsNoTracking()
                    .OrderBy(x => x.IIDALUMNO)
                    .Select(x => new SelectListItem(x.APPATERNO + " " + x.APMATERNO + " " + x.NOMBRE, x.IIDALUMNO.ToString(),
                                                    m != null && m.IIDALUMNO == x.IIDALUMNO))
                    .ToListAsync()


            };
            return vm;

        }


        [HttpGet]
        public async Task<IActionResult> Index(
            [Bind(Prefix = "Filtro")] MatriculaFilterViewModel filtro,
            string? mode)
        {
            filtro.Page = filtro.Page <= 0 ? 1 : filtro.Page;
            filtro.PageSize = 10;
            await HydrateFilterAsync(filtro);

            IQueryable<MatriculaEntity> q = _context.Matriculas
                .AsNoTracking()
                .Include(p => p.PERIODO)
                .Include(p => p.GRADO)
                .Include(p => p.SECCION)
                .Include(p => p.ALUMNO);
                

            bool aplicarFiltro = mode == "filter" ||
                (!filtro.MostrarTodos && (
                    filtro.IDMATRICULA.HasValue ||
                    filtro.IDPERIODO.HasValue ||
                    filtro.FECHAINICIO.HasValue ||
                    filtro.FECHAFIN.HasValue || 
                    filtro.IDGRADO.HasValue ||
                    filtro.IDSECCION.HasValue ||
                    filtro.IIDALUMNO.HasValue
                    ));


            if (aplicarFiltro)
            {
                if (filtro.IDMATRICULA.HasValue) q = q.Where(p => p.IDMATRICULA == filtro.IDMATRICULA.Value);
                if (filtro.IDPERIODO.HasValue) q = q.Where(p => p.IDPERIODO == filtro.IDPERIODO.Value);
                if (filtro.FECHAINICIO.HasValue) q = q.Where(p => p.FECHAINICIO.Value.Date == filtro.FECHAINICIO.Value.Date);
                if (filtro.FECHAFIN.HasValue) q = q.Where(p => p.FECHAFIN.Value.Date == filtro.FECHAFIN.Value.Date);
                if (filtro.IDGRADO.HasValue) q = q.Where(p => p.IDGRADO == filtro.IDGRADO.Value);
                if (filtro.IDSECCION.HasValue) q = q.Where(p => p.IDSECCION == filtro.IDSECCION.Value);
                if (filtro.IIDALUMNO.HasValue) q = q.Where(p => p.IIDALUMNO == filtro.IIDALUMNO.Value);

            }

            q = q.OrderBy(p => p.IDMATRICULA);
            var paged = await PaginatedList<MatriculaEntity>.CreateAsync(q, filtro.Page, filtro.PageSize);
            var vm = new MatriculaIndexViewModel { Filtro = filtro, Resultados = paged };
            return View(vm);
        }

        private async Task<string> GenerateMatriculaNumberAsync(int periodoId)
        {
            // Prefijo: usa Periodo.NOMBRE si existe, sino año actual
            var periodo = await _context.Periodos.AsNoTracking().FirstOrDefaultAsync(p => p.IDPERIODO == periodoId);
            var prefix = periodo?.NOMBRE ?? DateTime.Now.Year.ToString();

            // Buscar el último número con ese prefijo
            var last = await _context.Matriculas
                .Where(m => m.NUMEROMATRICULA != null && m.NUMEROMATRICULA.StartsWith(prefix + "-"))
                .OrderByDescending(m => m.IDMATRICULA)
                .Select(m => m.NUMEROMATRICULA)
                .FirstOrDefaultAsync();

            int next = 1;
            if (!string.IsNullOrEmpty(last))
            {
                var parts = last.Split('-');
                if (parts.Length >= 2 && int.TryParse(parts.Last(), out var n))
                    next = n + 1;
            }

            return $"{prefix}-{next:00000}";
        }

        /*  // GET: Matriculas
          public async Task<IActionResult> Index()
          {
              var appDbContext = _context.Matriculas.Include(m => m.ALUMNO).Include(m => m.GRADO).Include(m => m.PERIODO).Include(m => m.SECCION);
              return View(await appDbContext.ToListAsync());

              var lista = await _context.Matriculas
                 .Include(p => p.PERIODO)
                 .Include(p => p.GRADO)
                 .Include(p => p.SECCION)
                  .Include(p => p.ALUMNO)
                 .OrderBy(p => p.IDMATRICULA).ToListAsync();
              return View(lista);
          }*/

        // GET: Matriculas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var matricula = await _context.Matriculas
                .Include(m => m.ALUMNO)
                .Include(m => m.GRADO)
                .Include(m => m.PERIODO)
                .Include(m => m.SECCION)
                .FirstOrDefaultAsync(m => m.IDMATRICULA == id);
            if (matricula == null)
            {
                return NotFound();
            }

            return View(matricula);
        }

        // GET: Matriculas/Create
         public async Task<IActionResult> Create()
         {
             var vm = await BuildFormVMAsync();
             return View(vm);
         }

         // POST: Matriculas/Create
         // To protect from overposting attacks, enable the specific properties you want to bind to.
         // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
       /*  [HttpPost]
         [ValidateAntiForgeryToken]
         public async  Task<IActionResult> Create(MatriculaFormViewModel vm)
         {
          if (!ModelState.IsValid) {
                 return View(vm);
             }

             _context.Add(vm.Matricula);
             await _context.SaveChangesAsync();
             return RedirectToAction(nameof(Index));
         }*/
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MatriculaFormViewModel vm)
        {
            if (vm == null || vm.Matricula == null)
            {
                return BadRequest();
            }

            // Validaciones básicas
            if (vm.Matricula.IDPERIODO <= 0)
                ModelState.AddModelError(nameof(vm.Matricula.IDPERIODO), "Periodo requerido.");
            if (vm.Matricula.IIDALUMNO == null || vm.Matricula.IIDALUMNO <= 0)
                ModelState.AddModelError(nameof(vm.Matricula.IIDALUMNO), "Alumno requerido.");

            if (!ModelState.IsValid)
            {
                var reload = await BuildFormVMAsync(vm.Matricula);
                return View(reload);
            }

            // Evitar duplicado: mismo alumno en el mismo periodo
            var existe = await _context.Matriculas
                .AnyAsync(m => m.IIDALUMNO == vm.Matricula.IIDALUMNO && m.IDPERIODO == vm.Matricula.IDPERIODO);
            if (existe)
            {
                ModelState.AddModelError(string.Empty, "El alumno ya tiene una matrícula para ese periodo.");
                var reload = await BuildFormVMAsync(vm.Matricula);
                return View(reload);
            }

            // Generar NUMEROMATRICULA y guardar con reintentos ante colisión (recomendar índice único en BD)
            const int maxAttempts = 3;// número máximo de intentos
            for (int attempt = 0; attempt < maxAttempts; attempt++)// intentar hasta maxAttempts veces
            {
                vm.Matricula.NUMEROMATRICULA = await GenerateMatriculaNumberAsync(vm.Matricula.IDPERIODO);

                _context.Matriculas.Add(vm.Matricula);
                try
                {
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException)
                {
                    // posible colisión en NUMEROMATRICULA por índice único -> desanexar y reintentar
                    _context.Entry(vm.Matricula).State = EntityState.Detached;

                    if (attempt == maxAttempts - 1)
                    {
                        ModelState.AddModelError(string.Empty, "No se pudo generar un número de matrícula único. Intenta de nuevo.");
                        var reload = await BuildFormVMAsync(vm.Matricula);
                        return View(reload);
                    }

                    // pequeña espera antes de reintentar
                    await Task.Delay(100 * (attempt + 1));
                }
            }

            // Fallback (no debería llegar aquí)
            ModelState.AddModelError(string.Empty, "Error al crear la matrícula.");
            var finalReload = await BuildFormVMAsync(vm.Matricula);
            return View(finalReload);
        }
        // GET: Matriculas/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var p = await _context.Matriculas.FindAsync(id);
            if (p == null) return NotFound();

            var vm = await BuildFormVMAsync(p);
            return View(vm);

        }

        // POST: Matriculas/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, MatriculaFormViewModel vm)
        {

            if (id != vm.Matricula.IDMATRICULA)
            {
                return NotFound();
            }

            _context.Entry(vm.Matricula).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Matriculas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            var p = await _context.Matriculas
                 .Include(x => x.PERIODO)
                    .Include(x => x.GRADO)
                    .Include(x => x.SECCION)
                     .Include(x => x.ALUMNO)    
                 .AsNoTracking()
                 .FirstOrDefaultAsync(x => x.IDMATRICULA== id);
            if (p == null) return NotFound();
            return View(p);
        }

        // POST: Matriculas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var matricula = await _context.Matriculas.FindAsync(id);
            if (matricula != null)
            {
                _context.Matriculas.Remove(matricula);
            }
            var detalles = await _context.DetalleMatriculas
            .Where(d => d.IDMATRICULA == id)
            .ToListAsync();

            if (detalles.Any())
                _context.DetalleMatriculas.RemoveRange(detalles);

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

        }
        //Acción JSON
        [HttpGet]
        public async Task<IActionResult> Search(string? term, int take = 20)
        {
            var q = _context.Matriculas.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(term))
                q = q.Where(p => EF.Functions.Like(p.IDMATRICULA.ToString(), $"%{term}%"));
                var items = await q.OrderBy(p => p.IDMATRICULA).Take(take)
                .Select(p => new { p.IDMATRICULA,  p.IDSECCION ,p.IIDALUMNO})
                .ToListAsync();
            return Json(items);
        }

        //Filtro Producto
        // GET: /Matricula/LookupMeta
        // Devuelve listas para popular el modal (líneas)
        [HttpGet]
        public async Task<IActionResult> LookupMeta()
        {
            var periodos = await _context.Periodos.AsNoTracking()
                .OrderBy(x => x.NOMBRE)
                .Select(x => new { id = x.IDPERIODO, nombre = x.NOMBRE })
                .ToListAsync();

            var grado = await _context.Grados.AsNoTracking()
               .OrderBy(x => x.NOMBRE)
               .Select(x => new { id = x.IDGRADO, nombre = x.NOMBRE })
               .ToListAsync();

            var seccion = await _context.Secciones.AsNoTracking()
                .OrderBy(x => x.NOMBRE)
                .Select(x => new { id = x.IDSECCION, nombre = x.NOMBRE })
                .ToListAsync();
            var alumno = await _context.Alumnos.AsNoTracking()
                .OrderBy(x => x.NOMBRE)
                .Select(x => new { id = x.IIDALUMNO, nombre = x.NOMBRE })
                .ToListAsync();




            return Json(new { periodos,grado,seccion,alumno });
        }

        // GET: /Producto/Lookup
        // Filtro para el modal: id, lineaId, term (nombre contiene), status (lista), take (límite)
        [HttpGet]
        public async Task<IActionResult> Lookup(int? id, int? lineaId, string? term,
                                                [FromQuery] List<char> status, int take = 50)
        {
            var q = _context.Matriculas.AsNoTracking()
                .Include(p => p.PERIODO)
                .Include(p => p.GRADO)
                .Include(p => p.SECCION)
                 .Include(p => p.ALUMNO)

                .AsQueryable();

            if (id.HasValue) q = q.Where(p => p.IDMATRICULA == id.Value);
            if (lineaId.HasValue) q = q.Where(p => p.IDPERIODO == lineaId.Value);
            if (!string.IsNullOrWhiteSpace(term))
                q = q.Where(p =>
                    EF.Functions.Like(p.ALUMNO.NOMBRE, $"%{term}%") ||
                    EF.Functions.Like(p.ALUMNO.APPATERNO, $"%{term}%") ||
                    EF.Functions.Like(p.ALUMNO.APMATERNO, $"%{term}%") ||
                    p.IIDALUMNO.ToString().Contains(term)
                );
            if (lineaId.HasValue) q = q.Where(p => p.IDGRADO == lineaId.Value);
            if (lineaId.HasValue) q = q.Where(p => p.IDSECCION == lineaId.Value);
            var items = await q.OrderBy(p => p.IDMATRICULA).Take(take)
                .Select(p => new
                {
                    p.IDMATRICULA,
                    Periodo = p.PERIODO.NOMBRE,
                    Grado = p.GRADO.NOMBRE,
                    Seccion = p.SECCION.NOMBRE,
                    Alumno = p.ALUMNO.APPATERNO + " " + p.ALUMNO.APMATERNO + " " + p.ALUMNO.NOMBRE,
                    p.FECHAINICIO,
                    p.FECHAFIN
                })
                .ToListAsync();

            return Json(items);
        }
        private bool MatriculaExists(int id)
        {
            return _context.Matriculas.Any(e => e.IDMATRICULA == id);
        }
    }
}
