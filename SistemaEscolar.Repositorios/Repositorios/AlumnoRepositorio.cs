using Microsoft.EntityFrameworkCore;
using SistemaEscolar.Core.Repositorios.Entidades;
using SistemaEscolar.Repositorios.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaEscolar.Repositorios.Repositorios
{
    public  class AlumnoRepositorio
    {
        public AlumnoRepositorio(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;   

        }

        private readonly AppDbContext _appDbContext;
        public async Task<Alumno> ObtenerAlumnosAsync(string matricula)
        {
            Alumno alumno;
            alumno = await _appDbContext.Alumnos.Where(x =>x.MATRICULA == matricula).FirstOrDefaultAsync();
            return alumno;  

        }
    }
}
