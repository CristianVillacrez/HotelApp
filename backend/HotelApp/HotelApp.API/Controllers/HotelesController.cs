using HotelApp.Aplicacion.DTOs;
using HotelApp.Aplicacion.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HotelApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HotelesController : ControllerBase
    {
        private readonly ICRUDHotelServicio _cRUDHoteleservicio;
        private readonly IQueryHotelServicio _queryHotelServicio;

        public HotelesController(ICRUDHotelServicio cRUDHoteleservicio,
            IQueryHotelServicio queryHotelServicio)
        {
            _cRUDHoteleservicio = cRUDHoteleservicio;
            _queryHotelServicio = queryHotelServicio;
        }

        /// <summary>
        /// Servicio para consultar un hotel por id.
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<HotelDtoResponse>> GetById(int id)
        {
            HotelDtoResponse hotelDtoResponse = await _queryHotelServicio.GetByIdAsync(id);
            return Ok(hotelDtoResponse);
        }

        /// <summary>
        /// Servicio para consultar todos los hoteles.
        /// </summary>
        [HttpGet("all")]
        public async Task<ActionResult<List<HotelDtoResponse>>> GetAll()
        {
            List<HotelDtoResponse> hotelDtoResponses = await _queryHotelServicio.GetAllAsync();
            return Ok(hotelDtoResponses);
        }

        /// <summary>
        /// Servicio para consultar los hoteles filtrados.
        /// </summary>        
        [HttpGet]
        public async Task<ActionResult<List<HotelDtoResponse>>> GetFilter([FromQuery] string? nombre, [FromQuery] string? ciudad,
            [FromQuery] int? minEstrellas, [FromQuery] int? maxEstrellas)
        {
            List<HotelDtoResponse> hotelDtoResponses = await _queryHotelServicio.QueryFilterAsync(nombre, ciudad, minEstrellas, maxEstrellas);
            return Ok(hotelDtoResponses);
        }

        /// <summary>
        /// Servicio para crear un nuevo hotel.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] HotelDto dto)
        {
            await _cRUDHoteleservicio.CreateAsync(dto);
            return Created();
        }

        /// <summary>
        /// Servicio para editar un hotel.
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] HotelDto dto)
        {
            await _cRUDHoteleservicio.UpdateAsync(id, dto);
            return NoContent();
        }

        /// <summary>
        /// Servicio para eliminar un hotel.
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _cRUDHoteleservicio.DeleteAsync(id);
            return NoContent();
        }
    }
}
