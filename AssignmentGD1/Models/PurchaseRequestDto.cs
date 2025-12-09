using System;
using System.ComponentModel.DataAnnotations;

namespace AssignmentGD1.Models
{
    /// <summary>
    /// DTO chứa dữ liệu yêu cầu mua Item hoặc Vehicle.
    /// Đảm bảo rằng chỉ có ItemID HOẶC VehicleID được gán giá trị.
    /// </summary>
    public class PurchaseRequestDto
    {
        [Required(ErrorMessage = "PlayerID là bắt buộc.")]
        [Range(1, int.MaxValue, ErrorMessage = "PlayerID phải lớn hơn 0.")]
        public int PlayerID { get; set; }

        // Khóa ngoại của Item, có thể NULL nếu mua Vehicle
        public int? ItemID { get; set; }

        // Khóa ngoại của Vehicle, có thể NULL nếu mua Item
        public int? VehicleID { get; set; }

        /// <summary>
        /// Kiểm tra tính hợp lệ của giao dịch: Đảm bảo người dùng chỉ mua Item HOẶC Vehicle, không phải cả hai.
        /// </summary>
        /// <returns>True nếu chỉ một trong hai ItemID hoặc VehicleID có giá trị.</returns>
        public bool IsValid()
        {
            // Toán tử XOR (^) đảm bảo chỉ MỘT trong hai điều kiện là true.
            // Trả về true nếu ItemID có giá trị VÀ VehicleID là null, HOẶC ngược lại.
            return ItemID.HasValue ^ VehicleID.HasValue;
        }
    }
}