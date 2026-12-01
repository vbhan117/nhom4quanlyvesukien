namespace QuanLyVeSuKien.BUS;

internal enum Role : byte { Admin = 1, Organizer, Seller, Accountant }

internal enum Permission
{
    Accounts, Events, Seating, SalesPeriods, Customers, Orders,
    Payments, Tickets, CheckIn, Refunds, TicketReports, Revenue
}

internal sealed record Feature(Permission Permission, string Title, string Input, string Output, Role[] Roles);

internal static class Access
{
    public static readonly Feature[] Features =
    {
        new(Permission.Accounts, "Quản lý tài khoản", "Tên đăng nhập, họ tên, vai trò, mật khẩu và trạng thái.",
            "Danh sách tài khoản đã cập nhật hoặc thông báo khi dữ liệu chưa hợp lệ.", new[] { Role.Admin }),
        new(Permission.Events, "Sự kiện", "Tên, địa điểm, thời gian và trạng thái sự kiện.",
            "Lịch sự kiện và thông tin đã lưu.", new[] { Role.Organizer }),
        new(Permission.Seating, "Khu vực ghế và hạng vé", "Sự kiện, khu vực, mã ghế, hạng vé và giá niêm yết.",
            "Danh sách ghế, hạng vé và giá theo sự kiện.", new[] { Role.Organizer }),
        new(Permission.SalesPeriods, "Đợt bán", "Sự kiện, hạng vé, thời gian mở và đóng bán.",
            "Lịch mở bán và trạng thái đợt bán.", new[] { Role.Organizer }),
        new(Permission.Customers, "Khách hàng", "Tên, số điện thoại hoặc email của khách.",
            "Hồ sơ khách hàng để tra cứu và gắn vào đơn.", new[] { Role.Seller }),
        new(Permission.Orders, "Đặt vé và giữ chỗ", "Khách, sự kiện, ghế, hạng vé hoặc mã đơn cần hủy.",
            "Mã đơn, ghế đang giữ, hạn giữ hoặc xác nhận hủy đơn chưa thanh toán.", new[] { Role.Seller }),
        new(Permission.Payments, "Ghi nhận thanh toán", "Mã đơn, số tiền, phương thức và mã giao dịch nếu có.",
            "Kết quả thanh toán và trạng thái đơn đã cập nhật.", new[] { Role.Seller }),
        new(Permission.Tickets, "Phát hành vé", "Mã đơn đã thanh toán.",
            "Mã vé cho từng ghế và trạng thái phát hành.", new[] { Role.Seller }),
        new(Permission.CheckIn, "Kiểm soát vé", "Mã vé và sự kiện.",
            "Xác nhận check-in hoặc lý do vé bị từ chối.", new[] { Role.Organizer }),
        new(Permission.Refunds, "Hoàn vé", "Mã đơn hoặc vé, lý do hoàn và thông tin giao dịch.",
            "Kết quả hoàn, số tiền hoàn và trạng thái vé đã cập nhật.", new[] { Role.Accountant }),
        new(Permission.TicketReports, "Thống kê vé", "Sự kiện và khoảng thời gian.",
            "Số vé theo trạng thái, tỷ lệ lấp đầy và hạng vé bán chạy.", new[] { Role.Admin, Role.Organizer, Role.Accountant }),
        new(Permission.Revenue, "Thống kê doanh thu", "Sự kiện và khoảng thời gian.",
            "Doanh thu theo sự kiện sau khi tính các khoản hoàn.", new[] { Role.Admin, Role.Accountant })
    };

    public static bool Allows(Role role, Permission permission) =>
        Features.Any(feature => feature.Permission == permission && feature.Roles.Contains(role));

    public static string Name(Role role) => role switch
    {
        Role.Admin => "Admin",
        Role.Organizer => "Nhân viên tổ chức",
        Role.Seller => "Nhân viên bán vé",
        Role.Accountant => "Kế toán",
        _ => throw new ArgumentOutOfRangeException(nameof(role))
    };
}
