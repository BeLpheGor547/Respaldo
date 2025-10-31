using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.CodeAnalysis.Elfie.Serialization;
using Microsoft.EntityFrameworkCore;
using SisremaPrueba.Infrastructure;
using SisremaPrueba.Models;
using SisremaPrueba.Models.ViewModels.Alumno;
using SistemaEmpresarial.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AlumnoEntity = SisremaPrueba.Models.Alumno;

namespace SisremaPrueba.Controllers
{
    public class AlumnoController : Controller
    {
        private readonly AppDbContext _context;

        public AlumnoController(AppDbContext context)
        {
            _context = context;
        }


        // ---------- INDEX: FILTRO + PAGINACIÓN ----------
        private async Task<AlumnoFilterViewModel> HydrateFilterAsync(AlumnoFilterViewModel f)
        {
            f.ListaSexo = await _context.Genero.AsNoTracking()
                .OrderBy(x => x.NOMBRE)
                .Select(x => new SelectListItem(x.NOMBRE, x.IIDSEXO.ToString(),
                                                f.IIDSEXO == x.IIDSEXO))
                .ToListAsync();

            

            f.Habilitados = Enum.GetValues<HABILITADO>()
                .Where(v => v != HABILITADO.Ninguno)
                .Select(v => new SelectListItem(v.ToString(), ((int)v).ToString(),
                                                f.HabilitadosSeleccionados.Contains((int)v)))
                .ToList();
            return f;
        }


        // GET: Alumno
        /*  public async Task<IActionResult> Index()
          {
              var lista = await _context.Alumnos
                  .Include(p=>p.SEXO)
                  .OrderBy(p=>p.IIDALUMNO)
                  .ToListAsync();
              return View(lista);
          }*/

        //Lista con filtro y paginación
        public async Task<IActionResult> Index([Bind(Prefix = "Filtro")] AlumnoFilterViewModel filtro,string? mode)
        {
            filtro.Page = filtro.Page <= 0 ? 1 : filtro.Page;
            filtro.PageSize = 10;
            await HydrateFilterAsync(filtro);

            IQueryable<AlumnoEntity> q = _context.Alumnos
                .AsNoTracking()
                .Include(p => p.SEXO);
                

            bool aplicarFiltro = mode == "filter" ||
                (!filtro.MostrarTodos && (
                    filtro.IIDALUMNO.HasValue ||
                    !string.IsNullOrWhiteSpace(filtro.NOMBRE) ||
                    !string.IsNullOrWhiteSpace(filtro.APPATERNO) ||
                    !string.IsNullOrWhiteSpace(filtro.APMATERNO) || 
                    filtro.FECHANACIMIENTO.HasValue ||  
                    filtro.IIDSEXO.HasValue ||
                   !string.IsNullOrWhiteSpace(filtro.TELEFONO) ||
                     (filtro.HabilitadosSeleccionados?.Any() ?? false)
                     ));

          

            if (aplicarFiltro)
            {
               if (filtro.IIDALUMNO.HasValue) q = q.Where(p => p.IIDALUMNO == filtro.IIDALUMNO.Value);
                if (!string.IsNullOrWhiteSpace(filtro.NOMBRE))
                 q = q.Where(p => EF.Functions.Like(p.NOMBRE, $"%{filtro.NOMBRE}%"));
                if (!string.IsNullOrWhiteSpace(filtro.APPATERNO))
                    q = q.Where(p => EF.Functions.Like(p.APPATERNO, $"%{filtro.APPATERNO}%"));
                if (!string.IsNullOrWhiteSpace(filtro.APMATERNO))
                    q = q.Where(p => EF.Functions.Like(p.APMATERNO, $"%{filtro.APMATERNO}%"));
                DateTime? desde = filtro.FECHANACIMIENTO?.Date;

                if (filtro.IIDSEXO.HasValue) q = q.Where(p => p.IIDSEXO == filtro.IIDSEXO.Value);
                  if ((filtro.HabilitadosSeleccionados != null) && (filtro.HabilitadosSeleccionados.Any()))
                {
                    var mask = filtro.HabilitadosSeleccionados.Aggregate(0, (acc, v) => acc | v);
                    q = q.Where(p => ((int)p.BHABILITADO & mask) != 0);
                }
              
            }

            q = q.OrderBy(p => p.IIDALUMNO);
            var paged = await PaginatedList<AlumnoEntity>.CreateAsync(q, filtro.Page, filtro.PageSize);
            var vm = new AlumnoIndexViewModel { Filtro = filtro, Resultados = paged };
            return View(vm);
        }

        // GET: Alumno/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var alumno = await _context.Alumnos
                .FirstOrDefaultAsync(m => m.IIDALUMNO == id);
            if (alumno == null)
            {
                return NotFound();
            }

            return View(alumno);
        }
        /*  private void CargarListasUI(Alumno? model = null)
          {
              ViewBag.AlumnoSexo = new SelectList(new[] { "MASCULINO M", "FEMENINO F" });
              ViewBag.Habilitado = new SelectList(new[] {
                  new { Text = "Activo", Value = "A" },
                  new { Text = "Inactivo", Value = "I" },
                  new { Text = "Baja", Value = "B" }
              }, "Value", "Text", model?.BHABILITADO.ToString());

          }*/
        // ---------- CREATE/EDIT con ViewModel ----------
        //Forma Asincrona de crear el ViewModel Task
        private async Task<AlumnoFormViewModel> BuildFormVMAsync(Alumno? a = null)
        {
            var vm = new AlumnoFormViewModel
            {
                Alumno = a ?? new Alumno() { FECHANACIMIENTO = DateTime.Today },
                ListaSexo = _context.Genero.AsNoTracking()
                .OrderBy(x => x.NOMBRE)
                .Select(x => new SelectListItem(x.NOMBRE,x.IIDSEXO.ToString(),
                   a != null && a.IIDSEXO == x.IIDSEXO))
                .ToList(),

                Habilitados = Enum.GetValues<HABILITADO>()
                    .Where(f => f != HABILITADO.Ninguno)
                    .Select(f => new SelectListItem(f.ToString(), ((int)f).ToString(),
                      a != null && a.BHABILITADO.HasFlag(f)))
                    .ToList()
            };

            vm.HabilitadosSeleccionados = a == null
                ? Array.Empty<int>()
                : Enum.GetValues<HABILITADO>()
                    .Where(f => f != HABILITADO.Ninguno && a.BHABILITADO.HasFlag(f))
                    .Select(f => (int)f).ToArray();

                   
            return vm;

        }

        // GET: Alumno/Create
        public async Task<IActionResult> Create()
        {
            var vm = await BuildFormVMAsync();

            // CargarListasUI(model);
            return View(vm);
        }

        // POST: Alumno/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AlumnoFormViewModel vm)
        {
            // Bitmask de fletes
            vm.Alumno.BHABILITADO = (HABILITADO)(vm.HabilitadosSeleccionados?.Aggregate(0, (acc, v) => acc | v) ?? 0);

            if (!ModelState.IsValid)
            {
                var reload = await BuildFormVMAsync(vm.Alumno);
                reload.HabilitadosSeleccionados = vm.HabilitadosSeleccionados;
                return View(reload);
            }
           
            _context.Add(vm.Alumno);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Alumno/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            var p = await _context.Alumnos.FindAsync(id);
            if (p == null) return NotFound();

            var vm = await BuildFormVMAsync(p);
            return View(vm);
        }

        // POST: Alumno/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, AlumnoFormViewModel vm)
        {
            vm.Alumno.BHABILITADO = (HABILITADO)(vm.HabilitadosSeleccionados?.Aggregate(0, (acc, v) => acc | v) ?? 0);

            if (id != vm.Alumno.IIDALUMNO) return BadRequest();
            if (!ModelState.IsValid)
            {
                var reload = await BuildFormVMAsync(vm.Alumno);
                reload.HabilitadosSeleccionados = vm.HabilitadosSeleccionados;
                return View(reload);
            }
            _context.Entry(vm.Alumno).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
      
           

// GET: Alumno/Delete/5
public async Task<IActionResult> Delete(int? id)
        {
            var p = await _context.Alumnos
                  .Include(x => x.SEXO)
                  .AsNoTracking()
                  .FirstOrDefaultAsync(x => x.IIDALUMNO== id);
            if (p == null) return NotFound();
            return View(p);
        }

        // POST: Alumno/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var alumno = await _context.Alumnos.FindAsync(id);
            if (alumno != null)
            {
                _context.Alumnos.Remove(alumno);
            }
            var tieneMatriculas = await _context.Matriculas
            .AsNoTracking()
            .AnyAsync(m => m.IIDALUMNO == id);

            if (tieneMatriculas)
            {
                // Mostrar mensaje y volver a la vista Delete
                TempData["ErrorMessage"] = "No se puede eliminar el alumno porque tiene matrículas asociadas.";
                return RedirectToAction(nameof(Delete), new { id });
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        //Acción JSON
        [HttpGet]
        public async Task<IActionResult> Search(string? term, int take = 20)
        {
            var q = _context.Alumnos.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(term)) q = q.Where(p => EF.Functions.Like(p.NOMBRE, $"%{term}%"));

            var items = await q.OrderBy(p => p.IIDALUMNO).Take(take)
                .Select(p => new { p.IIDALUMNO, p.NOMBRE })
                .ToListAsync();
            return Json(items);
        }

        //Filtro Producto
        // GET: /Producto/LookupMeta
        // Devuelve listas para popular el modal (líneas y estatus)
        [HttpGet]
        public async Task<IActionResult> LookupMeta()
        {
            var lineas = await _context.Genero.AsNoTracking()
                .OrderBy(x => x.NOMBRE)
                .Select(x => new { id = x.IIDSEXO, nombre = x.NOMBRE })
                .ToListAsync();

           
                

            return Json(new { lineas});
        }

        // GET: /Producto/Lookup
        // Filtro para el modal: id, lineaId, term (nombre contiene), status (lista), take (límite)
        [HttpGet]
        public async Task<IActionResult> Lookup(int? id, int? genero, string? term,
                                                [FromQuery] List<char> status, int take = 50)
        {
            var q = _context.Alumnos.AsNoTracking()
                .Include(p => p.SEXO)
             
                .AsQueryable();

            if (id.HasValue) q = q.Where(p => p.IIDALUMNO == id.Value);
            if (genero.HasValue) q = q.Where(p => p.IIDSEXO == genero.Value);
            if (!string.IsNullOrWhiteSpace(term))
                q = q.Where(p => EF.Functions.Like(p.NOMBRE, $"%{term}%"));
           

            var items = await q.OrderBy(p => p.IIDALUMNO).Take(take)
                .Select(p => new
                {
                    p.IIDALUMNO,
                    p.NOMBRE,
                    p.APPATERNO,
                    p.APMATERNO,
                    p.FECHANACIMIENTO,
                    Sexo = p.SEXO!.NOMBRE,
                 
                })
                .ToListAsync();

            return Json(items);
        }
        private bool AlumnoExists(int id)
        {
            return _context.Alumnos.Any(e => e.IIDALUMNO == id);
        }


    }
}
