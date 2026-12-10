namespace DeliveryManagement.DTO.Models;

/// <summary>Khu vực (tỉnh / quận-huyện) kèm tọa độ trung tâm, dùng làm "vị trí của bạn" khi tìm bưu cục.</summary>
public class Area
{
    public int AreaId { get; set; }
    public string Province { get; set; } = string.Empty;
    public string District { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }

    public override string ToString() => District;
}
