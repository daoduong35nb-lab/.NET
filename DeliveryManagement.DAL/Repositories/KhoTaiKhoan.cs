using DeliveryManagement.DTO.Enums;
using DeliveryManagement.DTO.Models;

namespace DeliveryManagement.DAL.Repositories;

/// <summary>Đăng ký tài khoản khách hàng: tạo tài khoản đăng nhập + hồ sơ khách hàng trong MỘT transaction.</summary>
public class AccountRepository : BaseRepository
{
    /// <summary>
    /// Thêm User (vai trò Khách hàng) rồi thêm Customer liên kết với User đó. Lỗi ở bước nào thì hoàn tác cả hai,
    /// không để lại tài khoản không có hồ sơ. Mã khách hàng KHxxxx được sinh trong câu lệnh INSERT (có khóa UPDLOCK).
    /// </summary>
    public Task<(int UserId, int CustomerId, string CustomerCode)> RegisterCustomerAsync(User user, Customer customer) =>
        InTransactionAsync(async (conn, tran) =>
        {
            var userId = Convert.ToInt32(await ScalarTxAsync(conn, tran,
                @"INSERT INTO dbo.Users (Username, PasswordHash, PasswordSalt, FullName, Email, Phone, RoleId, IsActive)
                  OUTPUT INSERTED.UserId
                  VALUES (@Username, @Hash, @Salt, @FullName, @Email, @Phone, @RoleId, 1)",
                P("@Username", user.Username), P("@Hash", user.PasswordHash), P("@Salt", user.PasswordSalt),
                P("@FullName", user.FullName), P("@Email", user.Email), P("@Phone", user.Phone),
                P("@RoleId", (int)UserRole.Customer)));

            var rows = await QueryTxAsync<(int Id, string Code)>(conn, tran,
                @"INSERT INTO dbo.Customers (CustomerCode, FullName, Phone, Email, Address, Note, IsActive, UserId)
                  OUTPUT INSERTED.CustomerId, INSERTED.CustomerCode
                  SELECT N'KH' + RIGHT(N'0000' + CAST(ISNULL(MAX(TRY_CAST(SUBSTRING(CustomerCode, 3, 10) AS INT)), 0) + 1 AS NVARCHAR(10)), 4),
                         @FullName, @Phone, @Email, @Address, NULL, 1, @UserId
                  FROM dbo.Customers WITH (UPDLOCK, HOLDLOCK)",
                r => (r.GetInt("CustomerId"), r.GetStr("CustomerCode")),
                P("@FullName", customer.FullName), P("@Phone", customer.Phone), P("@Email", customer.Email),
                P("@Address", customer.Address), P("@UserId", userId));

            return (userId, rows[0].Id, rows[0].Code);
        });
}
