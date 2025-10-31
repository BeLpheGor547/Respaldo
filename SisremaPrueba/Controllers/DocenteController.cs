using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SisremaPrueba.Infrastructure;
using SisremaPrueba.Models;
using SisremaPrueba.Models.ViewModels.Docentes;
using SistemaEmpresarial.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DocenteEntity = SisremaPrueba.Models.Docente;


namespace SisremaPrueba.Controllers
{
    public class DocenteController : Controller
    {
        private readonly AppDbContext _context;

        public DocenteController(AppDbContext context)
        {
            _context = context;
        }
        // ---------- INDEX: FILTRO + PAGINACIÓN ----------
        private async Task<DocenteFilterViewModel> HydrateFilterAsync(DocenteFilterViewModel f)
        {
            
                
            f.ListaSexo = await _context.Genero.AsNoTracking()
               .OrderBy(x => x.NOMBRE)
               .Select(x => new SelectListItem(x.NOMBRE, x.IIDSEXO.ToString(),
                                               f.IIDSEXO == x.IIDSEXO))
               .ToListAsync();


            f.ListaModalidadContrato = await _context.ModalidadContratos.AsNoTracking()
               .OrderBy(x => x.NOMBRE)
               .Select(x => new SelectListItem(x.NOMBRE, x.IDMODALIDADCONTRATO.ToString(),
                                               f.IDMODALIDADCONTRATO == x.IDMODALIDADCONTRATO))
               .ToListAsync();


            f.Modalidad = Enum.GetValues<Modalidad>()
                .Where(v => v != Modalidad.Ninguno)
                .Select(v => new SelectListItem(v.ToString(), ((int)v).ToString(),
                                                f.ModalidadSeleccionados.Contains((int)v)))
                .ToList();
            return f;
        }

        [HttpGet]
        public async Task<IActionResult> Index(
           [Bind(Prefix = "Filtro")] DocenteFilterViewModel filtro,
           string? mode)
        {
            filtro.Page = filtro.Page <= 0 ? 1 : filtro.Page;
            filtro.PageSize = 10;
            await HydrateFilterAsync(filtro);

            IQueryable<DocenteEntity> q = _context.Docentes
                .AsNoTracking()
                .Include(p => p.SEXO)
                .Include(p => p.MODALIDADCONTRATO);
               
            bool aplicarFiltro = mode == "filter" ||
                (!filtro.MostrarTodos && (
                    filtro.IDDOCENTE.HasValue ||
                    !string.IsNullOrWhiteSpace(filtro.NOMBRE) ||
                    !string.IsNullOrWhiteSpace(filtro.APPATERNO) ||
                    !string.IsNullOrWhiteSpace(filtro.APMATERNO) ||
                    filtro.IIDSEXO.HasValue ||
                    !string.IsNullOrWhiteSpace(filtro.DIRECCION) ||
                    !string.IsNullOrWhiteSpace(filtro.TELEFONOCELULAR) ||
                    !string.IsNullOrWhiteSpace(filtro.TELEFONOFIJO) ||
                    !string.IsNullOrWhiteSpace(filtro.EMAIL) ||
                    filtro.FECHACONTRATO.HasValue ||
                    filtro.IDMODALIDADCONTRATO.HasValue ||
                    (filtro.ModalidadSeleccionados?.Any() ?? false)));






            if (aplicarFiltro)
            {
                if (filtro.IDDOCENTE.HasValue) q = q.Where(p => p.IDDOCENTE == filtro.IDDOCENTE.Value);
                if (!string.IsNullOrWhiteSpace(filtro.NOMBRE))
                    q = q.Where(p => EF.Functions.Like(p.NOMBRE, $"%{filtro.NOMBRE}%"));
                if (!string.IsNullOrWhiteSpace(filtro.APPATERNO))
                    q = q.Where(p => EF.Functions.Like(p.APPATERNO, $"%{filtro.APPATERNO}%"));
                if (!string.IsNullOrWhiteSpace(filtro.APMATERNO))
                    q = q.Where(p => EF.Functions.Like(p.APMATERNO, $"%{filtro.APMATERNO}%"));
                if (filtro.IIDSEXO.HasValue) q = q.Where(p => p.IIDSEXO == filtro.IIDSEXO.Value);
                if (!string.IsNullOrWhiteSpace(filtro.DIRECCION))
                    q = q.Where(p => EF.Functions.Like(p.DIRECCION, $"%{filtro.DIRECCION}%"));
                if (!string.IsNullOrWhiteSpace(filtro.TELEFONOCELULAR))
                    q = q.Where(p => EF.Functions.Like(p.TELEFONOCELULAR, $"%{filtro.TELEFONOCELULAR}%"));
                if (!string.IsNullOrWhiteSpace(filtro.TELEFONOFIJO))
                    q = q.Where(p => EF.Functions.Like(p.TELEFONOFIJO, $"%{filtro.TELEFONOFIJO}%"));
                if (!string.IsNullOrWhiteSpace(filtro.EMAIL))
                    q = q.Where(p => EF.Functions.Like(p.EMAIL, $"%{filtro.EMAIL}%"));
                if (filtro.FECHACONTRATO.HasValue)
                    q = q.Where(p => p.FECHACONTRATO.HasValue && p.FECHACONTRATO.Value.Date == filtro.FECHACONTRATO.Value.Date);
                if (filtro.IDMODALIDADCONTRATO.HasValue)
                    q = q.Where(p => p.IDMODALIDADCONTRATO == filtro.IDMODALIDADCONTRATO.Value);

                if ((filtro.ModalidadSeleccionados != null) && (filtro.ModalidadSeleccionados.Any()))
                {
                    var mask = filtro.ModalidadSeleccionados.Aggregate(0, (acc, v) => acc | v);
                    q = q.Where(p => ((int)p.BMODALIDAD & mask) != 0);
                }
               
            }

            q = q.OrderBy(p => p.IDDOCENTE);
            var paged = await PaginatedList<DocenteEntity>.CreateAsync(q, filtro.Page, filtro.PageSize);
            var vm = new DocenteIndexViewModel { Filtro = filtro, Resultados = paged };
            return View(vm);
        }

        // GET: Docente
        /*public async Task<IActionResult> Index()
        {
            var appDbContext = _context.Docentes.Include(d => d.MODALIDADCONTRATO).Include(d => d.SEXO);
            return View(await appDbContext.ToListAsync());
        }*/

        // ---------- CREATE/EDIT con ViewModel ----------
        private async Task<DocenteFormViewModel> BuildFormVMAsync(DocenteEntity? p = null)
        {
            var vm = new DocenteFormViewModel
            {
                Docente = p ?? new DocenteEntity
                {
                    FECHACONTRATO = DateTime.Now,
                   
                },
                ListaSexo = await _context.Genero.AsNoTracking()
                    .OrderBy(x => x.NOMBRE)
                    .Select(x => new SelectListItem(x.NOMBRE, x.IIDSEXO.ToString(),
                               p != null && p.IIDSEXO == x.IIDSEXO))
                    .ToListAsync(),
                ListaModalidadContrato = await _context.ModalidadContratos.AsNoTracking()
                    .OrderBy(x => x.NOMBRE)
                    .Select(x => new SelectListItem(x.NOMBRE, x.IDMODALIDADCONTRATO.ToString(),
                    p != null && p.IDMODALIDADCONTRATO == x.IDMODALIDADCONTRATO))
                    .ToListAsync(),




                Modalidad = Enum.GetValues<Modalidad>()
                    .Where(f => f != Modalidad.Ninguno)
                    .Select(f => new SelectListItem(f.ToString(), ((int)f).ToString(),
                                                    p != null && p.BMODALIDAD.HasFlag(f)))
                    .ToList()
            };

            vm.ModalidadSeleccionados = p == null
                ? Array.Empty<int>()
                : Enum.GetValues<Modalidad>()
                    .Where(f => f != Modalidad.Ninguno && p.BMODALIDAD.HasFlag(f))
                    .Select(f => (int)f).ToArray();

            return vm;
        }


        // GET: Docente/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            var p = await _context.Docentes
              .Include(x => x.SEXO)
              .Include(x => x.MODALIDADCONTRATO)
             
              .AsNoTracking()
              .FirstOrDefaultAsync(x => x.IDDOCENTE== id);
            if (p == null) return NotFound();
            return View(p);
        }

        // GET: Docente/Create
        public async Task<IActionResult> Create()
        {
            var vm = await BuildFormVMAsync();
            return View(vm);
        }

        // POST: Docente/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DocenteFormViewModel vm)

        {
            // Bitmask de habilitados
            vm.Docente.BMODALIDAD = (Modalidad)(vm.ModalidadSeleccionados?.Aggregate(0, (acc, v) => acc | v) ?? 0);

            if (!ModelState.IsValid)
            {
                var reload = await BuildFormVMAsync(vm.Docente);
                reload.ModalidadSeleccionados = vm.ModalidadSeleccionados;
                return View(reload);
            }
            _context.Docentes.Add(vm.Docente);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
      
        // GET: Docente/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            var p = await _context.Docentes.FindAsync(id);
            if (p == null) return NotFound();

            var vm = await BuildFormVMAsync(p);
            return View(vm);

        }

        // POST: Docente/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DocenteFormViewModel vm)

        {
            if (id != vm.Docente.IDDOCENTE) return BadRequest();

            vm.Docente.BMODALIDAD = (Modalidad)(vm.ModalidadSeleccionados?.Aggregate(0, (acc, v) => acc | v) ?? 0);

            if (!ModelState.IsValid)
            {
                var reload = await BuildFormVMAsync(vm.Docente);
                reload.ModalidadSeleccionados = vm.ModalidadSeleccionados;
                return View(reload);

            }

            _context.Entry(vm.Docente).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

        }

        // GET: Docente/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            var p = await _context.Docentes
                .Include(x => x.SEXO)
                .Include(x => x.MODALIDADCONTRATO)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.IDDOCENTE== id);
            if (p == null) return NotFound();
            return View(p);
        }

        // POST: Docente/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var p = await _context.Docentes.FindAsync(id);
            if (p == null) return NotFound();

            _context.Docentes.Remove(p);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        //Acción JSON
        [HttpGet]
        public async Task<IActionResult> Search(string? term, int take = 20)
        {
            var q = _context.Docentes.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(term)) q = q.Where(p => EF.Functions.Like(p.NOMBRE, $"%{term}%"));
            var items = await q.OrderBy(p => p.IDDOCENTE).Take(take)
                .Select(p => new { p.IDDOCENTE, p.NOMBRE })
                .ToListAsync();
            return Json(items);
        }

        //Filtro Producto
        // GET: /Producto/LookupMeta
        // Devuelve listas para popular el modal (líneas y estatus)
        [HttpGet]
        public async Task<IActionResult> LookupMeta()
        {
            var docentes = await _context.Docentes.AsNoTracking()
               .OrderBy(x => x.NOMBRE)
               .Select(x => new { id = x.IDDOCENTE, nombre = x.NOMBRE })
               .ToListAsync();

            var modalidad = await _context.ModalidadContratos.AsNoTracking()
                .OrderBy(x => x.NOMBRE)
                .Select(x => new { id = x.IDMODALIDADCONTRATO, nombre = x.NOMBRE })
                .ToListAsync();

           

            return Json(new {docentes,modalidad });
        }

        // GET: /Producto/Lookup
        // Filtro para el modal: id, lineaId, term (nombre contiene), status (lista), take (límite)
        [HttpGet]
        public async Task<IActionResult> Lookup(int? id, int? lineaId, string? term,
                                                [FromQuery] List<char> status, int take = 50)
        {
            var q = _context.Docentes.AsNoTracking()
                .Include(p => p.SEXO)
                .Include(p => p.MODALIDADCONTRATO)
                .AsQueryable();

            if (id.HasValue) q = q.Where(p => p.IDDOCENTE == id.Value);
            if (lineaId.HasValue) q = q.Where(p => p.IDMODALIDADCONTRATO == lineaId.Value);
            if (!string.IsNullOrWhiteSpace(term))
                q = q.Where(p => EF.Functions.Like(p.NOMBRE, $"%{term}%"));
           

            var items = await q.OrderBy(p => p.IDDOCENTE).Take(take)
                .Select(p => new
                {
                    p.IDDOCENTE,
                    p.NOMBRE,
                    Linea = p.MODALIDADCONTRATO!.NOMBRE,
                    Estatus = p.SEXO!.NOMBRE


                })
                .ToListAsync();

            return Json(items);
        }
        private bool DocenteExists(int id)
        {
            return _context.Docentes.Any(e => e.IDDOCENTE == id);
        }
    }
}
