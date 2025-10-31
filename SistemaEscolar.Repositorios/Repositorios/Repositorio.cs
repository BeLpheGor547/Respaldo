using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaEscolar.Repositorios.Repositorios
{
    public class Repositorio
    {
        public Repositorio(AlumnoRepositorio alumnoRepositorio) 
        {   
            Alumno = alumnoRepositorio;



        }

        public AlumnoRepositorio Alumno { get; }
    }
}
