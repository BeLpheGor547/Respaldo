using SistemaEscolar.Core.Dtos;
using SistemaEscolar.Repositorios.Repositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaEscolar.ReglasNegocio.ReglasDeNegocios
{
    public class InicioDeSecionReglaN
    {
        public InicioDeSecionReglaN(Repositorio repositorio)
        {
            _repositorio = repositorio;
        }
        private readonly Repositorio _repositorio;

        public async Task<TokenDto> ObtenerTokenAsync(InicioSecionDto inicioSecionDto)
        {

            // Lógica para validar las credenciales del usuario
            var alumno = await _repositorio.Alumno.ObtenerAlumnosAsync(inicioSecionDto.Matricula);

           
            if (alumno == null)
            {

                return null;

            }
            if (!EsValidaLaContrasena(inicioSecionDto.Contrasena, alumno.Contrasena))
            {
                return null;
            }



        }
        private bool EsValidaLaContrasena(string contrasenaIngresada, string contrasenaAlmacenada)
        {
            // Aquí puedes implementar la lógica para comparar las contraseñas
            // Por ejemplo, si las contraseñas están hasheadas, deberías hashear la ingresada y compararla con la almacenada
            return contrasenaIngresada == contrasenaAlmacenada;
        }   
    }
}
