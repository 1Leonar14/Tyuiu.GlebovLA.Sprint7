using Tyuiu.GlebovLA.Sprint7.Project.V15.Lib;

namespace Tyuiu.GlebovLA.Sprint7.Project.V15;

public partial class FormMain_GLA
{
    private List<CategoryTotal> categories = new();
    private void BuildStats()
    {
        string[] keys = { "Count", "Total", "Average", "Minimum", "Maximum" };
        for (int i = 0; i < keys.Length; i++)
        {
            panelTotals_GLA.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
            var labelValue_GLA = new Label {
                Name = "label" + keys[i] + "Metric_GLA", Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(230,245,245), ForeColor = Color.FromArgb(18,64,83),
                TextAlign = ContentAlignment.MiddleCenter, AutoEllipsis = true, Margin = new Padding(4,10,4,10)
            };
            panelTotals_GLA.Controls.Add(labelValue_GLA,i,0);
            values_GLA.Add(labelValue_GLA);
        }
        panelChart_GLA.BackColor = Color.White;
        panelChart_GLA.Paint += DrawChart;
        panelChart_GLA.Resize += (_,_) => panelChart_GLA.Invalidate();
        panelChart_GLA.Scroll += (_,_) => panelChart_GLA.Invalidate();
        toolTipHelp_GLA.SetToolTip(panelChart_GLA,"Суммы по видам договоров с учётом текущих фильтров.");
    }

    private void ShowStats()
    {
        var s = service.GetStatistics(visible);
        string[] metrics = { $"Договоров\n{s.Count}", $"Сумма, ₽\n{s.Total:N2}",
            $"Среднее, ₽\n{s.Average:N2}", $"Минимум, ₽\n{s.Minimum:N2}", $"Максимум, ₽\n{s.Maximum:N2}" };
        for (int i=0; i<metrics.Length; i++)
        {
            values_GLA[i].Text = metrics[i];
            toolTipHelp_GLA.SetToolTip(values_GLA[i],metrics[i]);
        }
        categories = service.GroupByKind(visible);
        panelChart_GLA.AutoScrollMinSize = new Size(0,LogicalToDeviceUnits(86 + 50 * categories.Count));
        panelChart_GLA.Invalidate();
    }

    private void DrawChart(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        int Unit(int n) => LogicalToDeviceUnits(n);
        g.TranslateTransform(0,panelChart_GLA.AutoScrollPosition.Y);
        using var title = new Font(Font,FontStyle.Bold);
        using var bar = new SolidBrush(Color.FromArgb(9,132,133));
        using var track = new SolidBrush(Color.FromArgb(237,243,247));
        using var format = new StringFormat { LineAlignment = StringAlignment.Center,
            FormatFlags = StringFormatFlags.NoWrap, Trimming = StringTrimming.EllipsisCharacter };
        g.DrawString(categories.Count == 0 ? "Нет договоров по заданным условиям" : "Сумма договоров по видам, ₽",
            title,Brushes.DarkSlateGray,Unit(14),Unit(17));
        if (categories.Count == 0) return;
        decimal max = categories.Max(c=>c.Amount);
        int width = panelChart_GLA.ClientSize.Width;
        int left = width / 4, length = Math.Max(1,width-left-Unit(202));
        for (int i=0; i<categories.Count; i++)
        {
            var c = categories[i];
            int y = Unit(52+i*50);
            g.DrawString(c.Name,Font,Brushes.DarkSlateGray,new Rectangle(Unit(14),y,Math.Max(1,left-Unit(24)),Unit(40)),format);
            g.FillRectangle(track,left,y+Unit(10),length,Unit(20));
            if (max > 0) g.FillRectangle(bar,left,y+Unit(10),(float)(length*c.Amount/max),Unit(20));
            g.DrawString(c.Amount.ToString("N2"),Font,Brushes.DarkSlateGray,
                new Rectangle(left+length+Unit(12),y,Unit(186),Unit(40)),format);
        }
    }
}
