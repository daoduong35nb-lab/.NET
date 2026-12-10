namespace DeliveryManagement.GUI.Helpers;

/// <summary>Tạo nhanh cột cho DataGridView khi dựng giao diện bằng code.</summary>
internal static class GridColumns
{
    /// <param name="width">0 = cột giãn (Fill), khác 0 = chiều rộng cố định.</param>
    public static DataGridViewTextBoxColumn Text(
        string property, string header, int width = 0, string? format = null, bool alignRight = false, bool center = false)
    {
        var column = new DataGridViewTextBoxColumn
        {
            Name = "col_" + (string.IsNullOrEmpty(property) ? header : property),
            DataPropertyName = property,
            HeaderText = header,
            SortMode = DataGridViewColumnSortMode.NotSortable,
            AutoSizeMode = width == 0 ? DataGridViewAutoSizeColumnMode.Fill : DataGridViewAutoSizeColumnMode.None,
            Width = width == 0 ? 100 : width,
            MinimumWidth = 50
        };

        if (format != null) column.DefaultCellStyle.Format = format;
        if (alignRight) column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        else if (center) column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        return column;
    }
}
