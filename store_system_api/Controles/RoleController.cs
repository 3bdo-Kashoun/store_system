using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using store_system.DataAccess.Data;
using store_system.Moldes.Models;
using store_system.DTOs.DTO;

namespace store_system_api.Controles
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly AppDbContext _context;
        public RoleController(IMapper mapper,AppDbContext context)
        {
            _mapper=mapper;
            _context=context;
        }
        [HttpGet]
        
        public IActionResult GetAll()
        {
            var Roles = _context.Roles.ToList();
            if (Roles == null || Roles.Count == 0)
            {
                return NotFound("No roles found.");
            }
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var RolesDTO = _mapper.Map<List<RoleDTO>>(Roles);
            return Ok(RolesDTO);
        }
    }
}
