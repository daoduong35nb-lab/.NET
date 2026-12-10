using DeliveryManagement.BLL.Exceptions;
using DeliveryManagement.BLL.Security;
using DeliveryManagement.DAL.Repositories;
using DeliveryManagement.DTO.Models;

namespace DeliveryManagement.BLL.Services;

/// <summary>Tìm bưu cục gần nhất để gửi hàng (khoảng cách đường chim bay, công thức Haversine).</summary>
public class PostOfficeService
{
    private readonly PostOfficeRepository _repository;

    public PostOfficeService(PostOfficeRepository? repository = null)
    {
        _repository = repository ?? new PostOfficeRepository();
    }

    public Task<List<Area>> GetAreasAsync()
    {
        SessionContext.Require(Permission.FindPostOffice);
        return _repository.GetAreasAsync();
    }

    /// <summary>Các bưu cục gần khu vực đã chọn nhất, sắp theo khoảng cách tăng dần.</summary>
    public async Task<List<PostOffice>> FindNearestAsync(int areaId, int top = 8, bool onlyOpenNow = false)
    {
        SessionContext.Require(Permission.FindPostOffice);

        var area = (await _repository.GetAreasAsync()).FirstOrDefault(a => a.AreaId == areaId)
                   ?? throw new BusinessException("Vui lòng chọn khu vực của bạn.");

        return await FindNearestAsync(area.Latitude, area.Longitude, top, onlyOpenNow);
    }

    public async Task<List<PostOffice>> FindNearestAsync(double latitude, double longitude, int top = 8, bool onlyOpenNow = false)
    {
        SessionContext.Require(Permission.FindPostOffice);

        var now = DateTime.Now;
        var offices = await _repository.GetAllAsync();

        foreach (var office in offices)
        {
            office.DistanceKm = Math.Round(DistanceKm(latitude, longitude, office.Latitude, office.Longitude), 2);
            office.IsOpenNow = IsOpenAt(office, now);
        }

        return offices
            .Where(o => !onlyOpenNow || o.IsOpenNow)
            .OrderBy(o => o.DistanceKm)
            .Take(Math.Clamp(top, 1, 30))
            .ToList();
    }

    /// <summary>Khoảng cách đường chim bay giữa hai tọa độ (km) - công thức Haversine.</summary>
    public static double DistanceKm(double lat1, double lon1, double lat2, double lon2)
    {
        const double earthRadiusKm = 6371.0;
        var dLat = ToRadians(lat2 - lat1);
        var dLon = ToRadians(lon2 - lon1);

        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2)
                + Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) * Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

        return earthRadiusKm * 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
    }

    /// <summary>Bưu cục có đang mở cửa tại thời điểm <paramref name="now"/> không (xét cả thứ Bảy / Chủ nhật).</summary>
    public static bool IsOpenAt(PostOffice office, DateTime now)
    {
        var openToday = now.DayOfWeek switch
        {
            DayOfWeek.Sunday => office.OpenOnSunday,
            DayOfWeek.Saturday => office.OpenOnSaturday,
            _ => true
        };

        return openToday && now.TimeOfDay >= office.OpenTime && now.TimeOfDay < office.CloseTime;
    }

    private static double ToRadians(double degrees) => degrees * Math.PI / 180.0;
}
