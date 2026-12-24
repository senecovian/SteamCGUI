using System.ComponentModel;

namespace SteamCGUI.Controls;

[ToolboxItem(true)]
public class ThemedGrid : DataGridView
{
    public ThemedGrid()
    {
        DoubleBuffered = true;
        AutoGenerateColumns = false;
        ReadOnly = true;
        AllowUserToAddRows = false;
        AllowUserToDeleteRows = false;
        AllowUserToResizeRows = false;
        RowHeadersVisible = false;
        EnableHeadersVisualStyles = false;
        SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        BorderStyle = BorderStyle.FixedSingle;
        CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        BackgroundColor = SystemColors.Window;
        GridColor = SystemColors.ControlLight;
        DefaultCellStyle.BackColor = SystemColors.Window;
        DefaultCellStyle.ForeColor = SystemColors.WindowText;
        DefaultCellStyle.SelectionBackColor = SystemColors.Highlight;
        DefaultCellStyle.SelectionForeColor = SystemColors.HighlightText;
        ColumnHeadersDefaultCellStyle.BackColor = SystemColors.Control;
        ColumnHeadersDefaultCellStyle.ForeColor = SystemColors.ControlText;
        ColumnHeadersDefaultCellStyle.SelectionBackColor = SystemColors.Control;
        ColumnHeadersDefaultCellStyle.SelectionForeColor = SystemColors.ControlText;
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public new DataGridViewCellStyle DefaultCellStyle
    {
        get => base.DefaultCellStyle;
        set => base.DefaultCellStyle = value;
    }

    public IReadOnlyList<T> SelectedItems<T>() =>
        [.. SelectedRows.Cast<DataGridViewRow>().OrderBy(row => row.Index).Select(row => row.DataBoundItem).OfType<T>()];
}
