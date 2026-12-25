namespace Tyuiu.GlebovLA.Sprint7.Project.V15;

internal static class GridStyle
{
    public static void Configure(DataGridView grid, bool editable = false)
    {
        grid.ReadOnly = !editable;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.MultiSelect = false;
        grid.SelectionMode = editable ? DataGridViewSelectionMode.CellSelect : DataGridViewSelectionMode.FullRowSelect;
        grid.RowHeadersVisible = false;
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.None;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.GridColor = Color.FromArgb(223, 230, 237);
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.ColumnHeadersHeight = grid.LogicalToDeviceUnits(36);
        grid.RowTemplate.Height = grid.LogicalToDeviceUnits(32);
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(29, 60, 88);
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(29, 60, 88);
        grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
        grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 249, 252);
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(205, 234, 238);
        grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(18, 63, 80);
        grid.DefaultCellStyle.Padding = new Padding(4, 0, 3, 0);
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
    }

    public static void Add(DataGridView grid, string key, string title, int width, bool sortable = false)
    {
        var column_GLA = new DataGridViewTextBoxColumn
        {
            Name = "column" + key + "_GLA", HeaderText = title, Tag = key,
            MinimumWidth = grid.LogicalToDeviceUnits(width), FillWeight = width,
            SortMode = sortable ? DataGridViewColumnSortMode.Programmatic : DataGridViewColumnSortMode.NotSortable,
            ToolTipText = sortable ? "Сортировать по столбцу «" + title + "»" : title
        };
        if (key is "Salary" or "Amount") column_GLA.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        grid.Columns.Add(column_GLA);
    }

    public static void StaffColumns(DataGridView grid)
    {
        Add(grid,"Number","Номер",82);
        Add(grid,"FullName","ФИО",210);
        Add(grid,"Position","Должность",125);
        Add(grid,"Salary","Оклад, ₽",108);
        Add(grid,"StartWork","С",100);
        Add(grid,"EndWork","По",100);
        Add(grid,"Phone","Телефон",157);
        Add(grid,"Address","Адрес",190);
    }
}
