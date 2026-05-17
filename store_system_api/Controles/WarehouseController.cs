using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using store_system.DataAccess.Repository.IRepository;
using store_system.DTOs.DTO;

namespace store_system_api.Controles
{
    [Route("api/[controller]")]
    [ApiController]
    public class WarehouseController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public WarehouseController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        [HttpGet]
        public IActionResult GetAll()
        {
            var warehouses = _unitOfWork.Warehouses.GetAll();
            if (warehouses == null || warehouses.Count() == 0)
            {
                return NotFound("No warehouses found.");
            }
            var warehousesDTO = _mapper.Map<List<WarehouseDTO>>(warehouses);
            return Ok(warehousesDTO);
        }
        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var warehouse = _unitOfWork.Warehouses.GetFirstOrDefaultAsync(w => w.Id == id);
            if (warehouse == null)
            {
                return NotFound($"Warehouse with ID {id} not found.");
            }
            var warehouseDTO = _mapper.Map<WarehouseDTO>(warehouse);
            return Ok(warehouseDTO);
        }
        [HttpGet("store/Warehouses/{storeId:int}")]
        public async Task<IActionResult> GetByStoreId(int storeId) {
            var warehouses = await _unitOfWork.Warehouses.GetByStoreIdAsync(storeId);
            if (warehouses == null || warehouses.Count==0)
            {
                return NotFound($"No warehouses found for store with ID {storeId}.");
            }
            var warehousesDTO = _mapper.Map<List<WarehouseDTO>>(warehouses);
            return Ok(warehousesDTO);
        }
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var warehouse = await _unitOfWork.Warehouses.GetFirstOrDefaultAsync(w => w.Id == id);
            if (warehouse == null)
            {
                return NotFound($"Warehouse with ID {id} not found.");
            }
            try
            {
                warehouse.IsDeleted = true;
                await _unitOfWork.SaveAsync();
                return Ok($"Warehouse with ID {id} deleted successfully.");
            }
            catch (Exception ex)
            {
                return BadRequest($"Error deleting warehouse: {ex.InnerException?.Message ?? ex.Message}");
            }
        }

        }
}
