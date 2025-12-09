using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AssignmentGD1.Data;
using System.Linq;
using System.Threading.Tasks;

namespace AssignmentGD1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly MinecraftDbContext _context;

        public AccountController(MinecraftDbContext context)
        {
            _context = context;
        }

        // GET: api/Account/{playerId}
        /// <summary>
        /// Lấy thông tin chi tiết của một người chơi (bao gồm Game Mode hiện tại).
        /// </summary>
        /// <param name="playerId">ID của người chơi.</param>
        [HttpGet("{playerId}")]
        public async Task<IActionResult> GetAccountDetails(int playerId)
        {
            // Sử dụng Include để tải GameMode liên quan
            var account = await _context.Accounts
                .Include(a => a.CurrentMode) // Lấy thông tin GameMode liên quan
                .FirstOrDefaultAsync(a => a.PlayerID == playerId);

            if (account == null)
            {
                return NotFound(new { message = "Người chơi không tồn tại." });
            }

            // Trả về DTO (Data Transfer Object) hoặc Object ẩn các trường nhạy cảm (như PasswordHash)
            return Ok(new
            {
                account.PlayerID,
                account.Username,
                account.Email,
                account.EXP,
                account.RegistrationDate, // Đã thêm vào Model Account
                CurrentMode = new
                {
                    account.CurrentMode.GameModeID, // Đã thêm vào Model GameMode
                    account.CurrentMode.ModeName // Đã thêm vào Model GameMode
                }
            });
        }

        // Y3.8: Cập nhật mật khẩu của người chơi
        // PUT: api/Account/{playerId}/update-password
        /// <summary>
        /// Cập nhật mật khẩu (dạng Hash) của người chơi.
        /// </summary>
        /// <param name="playerId">ID của người chơi cần cập nhật.</param>
        /// <param name="newPasswordHash">Chuỗi mật khẩu đã được Hash mới (dạng chuỗi).</param>
        [HttpPut("{playerId}/update-password")]
        public async Task<IActionResult> UpdatePassword(int playerId, [FromBody] string newPasswordHash)
        {
            if (string.IsNullOrWhiteSpace(newPasswordHash))
            {
                return BadRequest(new { message = "Mật khẩu mới không được để trống." });
            }

            var account = await _context.Accounts.FindAsync(playerId);
            if (account == null)
            {
                return NotFound(new { message = $"Người chơi ID {playerId} không tồn tại." });
            }

            // Cập nhật trường PasswordHash
            account.PasswordHash = newPasswordHash;

            // Lưu thay đổi
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = $"Mật khẩu của người chơi '{account.Username}' đã được cập nhật thành công."
            });
        }
    }
}