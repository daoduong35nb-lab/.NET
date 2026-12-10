namespace DeliveryManagement.DTO.Models;

/// <summary>Bưu cục nhận gửi hàng.</summary>
public class PostOffice
{
    public int PostOfficeId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Province { get; set; } = string.Empty;
    public string District { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public TimeSpan OpenTime { get; set; }
    public TimeSpan CloseTime { get; set; }
    public bool OpenOnSaturday { get; set; }
    public bool OpenOnSunday { get; set; }
    public string? Services { get; set; }
    public bool IsActive { get; set; } = true;

    // ---- Do BLL tính khi tìm kiếm ----

    /// <summary>Khoảng cách (km) từ vị trí người dùng, đường chim bay.</summary>
    public double DistanceKm { get; set; }

    /// <summary>Đang mở cửa tại thời điểm tìm kiếm.</summary>
    public bool IsOpenNow { get; set; }

    // ---- Hiển thị ----

    public string FullAddress => $"{Address}, {Province}";

    public string DaysText => OpenOnSunday ? "Cả tuần" : OpenOnSaturday ? "Thứ 2 - Thứ 7" : "Thứ 2 - Thứ 6";

    public string HoursText => $"{OpenTime:hh\\:mm} - {CloseTime:hh\\:mm}  ({DaysText})";

    public string StatusText => IsOpenNow ? "Đang mở cửa" : "Đã đóng cửa";

    public string DistanceText => DistanceKm < 1 ? $"{DistanceKm * 1000:0} m" : $"{DistanceKm:0.0} km";

    public override string ToString() => Name;
}
