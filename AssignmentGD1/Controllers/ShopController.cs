using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AssignmentGD1.Data;
using AssignmentGD1.Models;
using System.Threading.Tasks;
using System;

namespace AssignmentGD1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShopController : ControllerBase
    {
        private readonly MinecraftDbContext _context;

        public ShopController(MinecraftDbContext context)
        {
            _context = context;
        }

        // POST: api/Shop/purchase
        /// <summary>
        /// Thực hiện giao dịch mua Item hoặc Vehicle bằng EXP.
        /// </summary>
        /// <param name="request">Chứa PlayerID, ItemID hoặc VehicleID.</param>
        [HttpPost("purchase")]
        public async Task<IActionResult> Purchase([FromBody] PurchaseRequestDto request)
        {
            // 1. KIỂM TRA TÍNH HỢP LỆ CỦA DỮ LIỆU ĐẦU VÀO
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Dùng tên thuộc tính đã sửa trong DTO
            if (!request.IsValid())
            {
                return BadRequest(new { message = "Giao dịch không hợp lệ. Vui lòng chỉ mua một Item HOẶC một Vehicle tại một thời điểm." });
            }

            // 2. TÌM KIẾM NGƯỜI CHƠI
            // Lưu ý: Dùng .Accounts (số nhiều) đúng với tên DbSet trong DbContext
            var account = await _context.Accounts.FindAsync(request.PlayerID);
            if (account == null)
            {
                return NotFound(new { message = $"Người chơi với ID {request.PlayerID} không tồn tại." });
            }

            // 3. XÁC ĐỊNH VẬT PHẨM ĐƯỢC MUA VÀ GIÁ
            int price = 0;
            string purchaseName = "";
            Item purchasedItem = null;
            Vehicle purchasedVehicle = null;

            // Dùng tên thuộc tính đã sửa trong DTO: request.ItemID.HasValue
            if (request.ItemID.HasValue)
            {
                // Mua Item
                purchasedItem = await _context.Items.FindAsync(request.ItemID.Value);
                if (purchasedItem == null)
                {
                    return NotFound(new { message = $"ItemID {request.ItemID.Value} không tồn tại trong cửa hàng." });
                }
                price = purchasedItem.Value;
                purchaseName = purchasedItem.ItemName;
            }
            // Dùng tên thuộc tính đã sửa trong DTO: request.VehicleID.HasValue
            else if (request.VehicleID.HasValue)
            {
                // Mua Vehicle
                purchasedVehicle = await _context.Vehicles.FindAsync(request.VehicleID.Value);
                if (purchasedVehicle == null)
                {
                    return NotFound(new { message = $"VehicleID {request.VehicleID.Value} không tồn tại trong cửa hàng." });
                }
                price = purchasedVehicle.Value;
                purchaseName = purchasedVehicle.VehicleName;
            }
            else
            {
                // Sửa lỗi cảnh báo IDE0059: Unnecessary assignment
                // Đảm bảo logic kiểm tra đã bao quát hết trường hợp
                return BadRequest(new { message = "Giao dịch không hợp lệ. Vui lòng chỉ mua một Item HOẶC một Vehicle tại một thời điểm." });
            }

            // 4. KIỂM TRA EXP
            if (account.EXP < price)
            {
                return BadRequest(new { message = $"Không đủ EXP để mua {purchaseName}. Cần {price} EXP, hiện có {account.EXP} EXP." });
            }

            // 5. THỰC HIỆN GIAO DỊCH (Trừ EXP)
            account.EXP -= price;

            // 6. GHI VÀO LỊCH SỬ GIAO DỊCH
            var transaction = new TransactionHistory
            {
                PlayerID = request.PlayerID,
                PurchasedItemID = purchasedItem?.ItemID,
                PurchasedVehicleID = purchasedVehicle?.VehicleID,
                PricePaid = price,
                TransactionDate = DateTime.UtcNow // Tối ưu hóa: Dùng UtcNow
            };

            // SỬA LỖI CS1061: Đổi từ _context.Transactions sang _context.TransactionHistories
            _context.TransactionHistories.Add(transaction);

            // 7. LƯU THAY ĐỔI VÀO DATABASE
            await _context.SaveChangesAsync();

            // 8. TRẢ VỀ KẾT QUẢ THÀNH CÔNG
            return Ok(new
            {
                message = $"{purchaseName} đã được mua thành công.",
                newEXP = account.EXP,
                transactionTime = transaction.TransactionDate
            });
        }

        // POST: api/Shop/add-item (Y3.7)
        /// <summary>
        /// Thêm một Item mới vào cửa hàng.
        /// </summary>
        /// <param name="newItem">Dữ liệu của Item mới (ItemName, Value, ItemType).</param>
        [HttpPost("add-item")]
        public async Task<IActionResult> AddNewItem([FromBody] Item newItem)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Kiểm tra trùng tên Item
            var existingItem = await _context.Items
                .FirstOrDefaultAsync(i => i.ItemName.ToLower() == newItem.ItemName.ToLower());

            if (existingItem != null)
            {
                return Conflict(new { message = $"Item '{newItem.ItemName}' đã tồn tại trong cửa hàng." });
            }

            // Thiết lập ItemID = 0 để database tự động gán ID mới (identity column)
            newItem.ItemID = 0;

            _context.Items.Add(newItem);
            await _context.SaveChangesAsync();

            // 201 Created
            return CreatedAtAction(nameof(AddNewItem), new { id = newItem.ItemID }, newItem);
        }
    }
}