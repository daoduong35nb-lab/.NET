using DeliveryManagement.DTO.Models;
using Microsoft.Data.SqlClient;

namespace DeliveryManagement.DAL.Repositories;

/// <summary>Bưu cục và khu vực (dùng cho chức năng tìm bưu cục gần nhất).</summary>
public class PostOfficeRepository : BaseRepository
{
    private static PostOffice MapOffice(SqlDataReader r) => new()
    {
        PostOfficeId = r.GetInt("PostOfficeId"),
        Code = r.GetStr("Code"),
        Name = r.GetStr("Name"),
        Address = r.GetStr("Address"),
        Province = r.GetStr("Province"),
        District = r.GetStr("District"),
        Phone = r.GetStrOrNull("Phone"),
        Latitude = r.GetDouble("Latitude"),
        Longitude = r.GetDouble("Longitude"),
        OpenTime = r.GetTime("OpenTime"),
        CloseTime = r.GetTime("CloseTime"),
        OpenOnSaturday = r.GetBool("OpenOnSaturday"),
        OpenOnSunday = r.GetBool("OpenOnSunday"),
        Services = r.GetStrOrNull("Services"),
        IsActive = r.GetBool("IsActive")
    };

    public Task<List<PostOffice>> GetAllAsync(bool activeOnly = true) =>
        QueryAsync<PostOffice>(
            @"SELECT PostOfficeId, Code, Name, Address, Province, District, Phone, Latitude, Longitude,
                     OpenTime, CloseTime, OpenOnSaturday, OpenOnSunday, Services, IsActive
              FROM dbo.PostOffices " + (activeOnly ? "WHERE IsActive = 1 " : "") + "ORDER BY Province, District, Name",
            MapOffice);

    public Task<List<Area>> GetAreasAsync() =>
        QueryAsync<Area>(
            "SELECT AreaId, Province, District, Latitude, Longitude FROM dbo.Areas ORDER BY Province, District",
            r => new Area
            {
                AreaId = r.GetInt("AreaId"),
                Province = r.GetStr("Province"),
                District = r.GetStr("District"),
                Latitude = r.GetDouble("Latitude"),
                Longitude = r.GetDouble("Longitude")
            });
}
