using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SistemaEscolar.Core.Dtos;

namespace SistemaEscolar.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InicioSecionesController : ControllerBase
    {
        [HttpPost]
        public IActionResult Get(InicioSecionDto inicioSecionDto)
        {
            TokenDto tokenDto;
            //Consultar la reglas de negocio para el inicio de sesion
            tokenDto = new TokenDto
            {
                Token = "eyJhbG",
                Expiration = DateTime.Now.AddHours(1)
            };


            return Ok(tokenDto);
        }
    }
}
