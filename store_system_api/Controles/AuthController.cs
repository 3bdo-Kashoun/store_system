using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using store_system.DataAccess.Auth;
using store_system.DataAccess.Repository.IRepository;
using store_system.DTOs.DTO;
using store_system.Moldes.Models;

namespace store_system_api.Controles
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAuthService _authService;

        public AuthController(IUnitOfWork unitOfWork, IAuthService authService)
        {
            _unitOfWork = unitOfWork;
            _authService = authService;
        }
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDTO model)
        {
            
            var userExists = await _unitOfWork.Users.GetFirstOrDefaultAsync(u => u.Phone == model.Phone);
            if (userExists != null)
                return BadRequest("هذا الرقم مسجل مسبقاً.");

            
            var user = new User
            {
                Name = model.Name,
                Phone = model.Phone,
                PasswordHash = _authService.HashPassword(model.Password), 
                City = model.City,
                StoreId = model.StoreId,   
                RoleId = model.RoleId,    
                WarehouseId = model.WarehouseId,
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            try
            {
                await _unitOfWork.Users.AddAsync(user);
                await _unitOfWork.SaveAsync();
                return Ok("تم التسجيل بنجاح");
            }
            catch (Exception ex)
            {
               
                return BadRequest($"خطأ في الحفظ: {ex.InnerException?.Message ?? ex.Message}");
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login( LoginRequestDTO loginDto)
        {
            var user = await _unitOfWork.Users.GetUserWithRoleAsync(loginDto.Phone);

            if (user == null || !_authService.VerifyPassword(loginDto.Password, user.PasswordHash))
                return Unauthorized("خطأ في رقم الهاتف أو كلمة المرور");

            var token = _authService.GenerateToken(user);
            return Ok(new { Token = token, User = user.Name });
        }
    }
}
