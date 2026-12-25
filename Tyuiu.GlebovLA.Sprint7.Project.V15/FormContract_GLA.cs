using Tyuiu.GlebovLA.Sprint7.Project.V15.Lib;

namespace Tyuiu.GlebovLA.Sprint7.Project.V15;

public class FormContract_GLA : Form
{
    public Contract? Result { get; private set; }
    private readonly ToolTip toolTipInput_GLA = new();
    private readonly TextBox textBoxCode_GLA = new();
    private readonly TextBox textBoxCompany_GLA = new();
    private readonly ComboBox comboBoxKind_GLA = new();
    private readonly TextBox textBoxAmount_GLA = new();
    private readonly TextBox textBoxStart_GLA = new();
    private readonly TextBox textBoxEnd_GLA = new();
    private readonly TextBox textBoxNotes_GLA = new() { Multiline=true, ScrollBars=ScrollBars.Vertical };
    private readonly DataGridView dataGridViewTeam_GLA = new() { Name="dataGridViewTeam_GLA", Dock=DockStyle.Fill };

    public FormContract_GLA(IReadOnlyList<Contract> all, Contract? previous)
    {
        Name = "FormContract_GLA";
        Text = previous == null ? "Новый договор" : "Изменение договора " + previous.Code;
        StartPosition = FormStartPosition.CenterParent;
        MinimumSize = new Size(760,530);
        ClientSize = new Size(1090,610);
        Font = new Font("Segoe UI",10);
        BackColor = Color.FromArgb(244,248,251);
        var panelEditor_GLA = new TableLayoutPanel { Name="panelEditor_GLA", Dock=DockStyle.Fill,
            ColumnCount=4, RowCount=7, Padding=new Padding(12), AutoScroll=true };
        Controls.Add(panelEditor_GLA);
        foreach (int width in new[]{ 142,50,155,50 })
            panelEditor_GLA.ColumnStyles.Add(new ColumnStyle(width==50 ? SizeType.Percent : SizeType.Absolute,LogicalToDeviceUnits(width)));
        foreach (int height in new[]{ 39,39,39,68,46,0,48 })
            panelEditor_GLA.RowStyles.Add(height==0 ? new RowStyle(SizeType.Percent,100) : new RowStyle(SizeType.Absolute,LogicalToDeviceUnits(height)));

        void Field(Control input,string key,string caption,string hint,int x,int y,int span=1)
        {
            var labelField_GLA = new Label { Name="label"+key+"_GLA",Text=caption,Dock=DockStyle.Fill,
                TextAlign=ContentAlignment.MiddleLeft };
            input.Name = input.GetType().Name switch { "ComboBox"=>"comboBox"+key+"_GLA", _=>"textBox"+key+"_GLA" };
            input.Dock = DockStyle.Fill;
            panelEditor_GLA.Controls.Add(labelField_GLA,x,y);
            panelEditor_GLA.Controls.Add(input,x+1,y);
            panelEditor_GLA.SetColumnSpan(input,span);
            toolTipInput_GLA.SetToolTip(input,hint);
        }
        Field(textBoxCode_GLA,"Code","Шифр","Уникальный шифр договора",0,0);
        Field(textBoxCompany_GLA,"Company","Организация","Наименование контрагента",2,0);
        Field(comboBoxKind_GLA,"Kind","Вид договора","Выберите вид или впишите свой",0,1);
        Field(textBoxAmount_GLA,"Amount","Сумма, ₽","Неотрицательная сумма с точностью до копеек",2,1);
        Field(textBoxStart_GLA,"Start","Начало","Дата в формате ДД.ММ.ГГГГ",0,2);
        Field(textBoxEnd_GLA,"End","Окончание","Дата в формате ДД.ММ.ГГГГ",2,2);
        Field(textBoxNotes_GLA,"Notes","Примечания","Дополнительные сведения о договоре",0,3,3);
        comboBoxKind_GLA.Items.AddRange(all.Select(c=>c.Kind).Concat(new[]{"Поставка","Аренда","Услуги","Подряд"})
            .Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(k=>k).ToArray());
        textBoxCode_GLA.Text = previous?.Code ?? "";
        textBoxCompany_GLA.Text = previous?.Company ?? "";
        comboBoxKind_GLA.Text = previous?.Kind ?? "";
        textBoxAmount_GLA.Text = previous?.Amount.ToString("F2") ?? "";
        textBoxStart_GLA.Text = (previous?.Start ?? DateTime.Today).ToString("dd.MM.yyyy");
        textBoxEnd_GLA.Text = (previous?.End ?? DateTime.Today.AddMonths(1)).ToString("dd.MM.yyyy");
        textBoxNotes_GLA.Text = previous?.Notes ?? "";

        FlowLayoutPanel Line(string key,int row,FlowDirection direction)
        {
            var panelLine_GLA = new FlowLayoutPanel { Name="panel"+key+"_GLA",Dock=DockStyle.Fill,
                FlowDirection=direction,Margin=Padding.Empty };
            panelEditor_GLA.Controls.Add(panelLine_GLA,0,row);
            panelEditor_GLA.SetColumnSpan(panelLine_GLA,4);
            return panelLine_GLA;
        }
        Button ActionButton(Control parent,string key,string caption,string hint,Action action)
        {
            var buttonAction_GLA = new Button { Name="button"+key+"_GLA",Text=caption,AutoSize=true,
                Padding=new Padding(8,2,8,2),UseVisualStyleBackColor=true };
            parent.Controls.Add(buttonAction_GLA);
            toolTipInput_GLA.SetToolTip(buttonAction_GLA,hint);
            buttonAction_GLA.Click += (_,_) => action();
            return buttonAction_GLA;
        }
        var panelTeam_GLA = Line("Team",4,FlowDirection.LeftToRight);
        var grid = dataGridViewTeam_GLA;
        GridStyle.Configure(grid,true);
        GridStyle.StaffColumns(grid);
        grid.EditMode = DataGridViewEditMode.EditOnEnter;
        panelEditor_GLA.Controls.Add(grid,0,5);
        panelEditor_GLA.SetColumnSpan(grid,4);
        toolTipInput_GLA.SetToolTip(grid,"Даты в формате ДД.ММ.ГГГГ. Телефон и адрес можно пропустить.");
        if (previous != null)
            foreach (var a in previous.Staff)
                grid.Rows.Add(a.Number,a.FullName,a.Position,a.Salary.ToString("F2"),a.Start.ToString("dd.MM.yyyy"),
                    a.End.ToString("dd.MM.yyyy"),a.Phone,a.Address);
        ActionButton(panelTeam_GLA,"AddEmployee","+ Сотрудник","Добавить строку с датами договора",() =>
        {
            grid.EndEdit();
            int row = grid.Rows.Add("","","","0",textBoxStart_GLA.Text,textBoxEnd_GLA.Text,"","");
            grid.CurrentCell = grid[0,row];
            grid.Focus();
        });
        ActionButton(panelTeam_GLA,"RemoveEmployee","Убрать сотрудника","Убрать текущую строку из договора",() =>
        {
            grid.EndEdit();
            if (grid.CurrentRow != null) grid.Rows.RemoveAt(grid.CurrentRow.Index);
        });
        panelTeam_GLA.Controls.Add(new Label { Name="labelDateHint_GLA",Text="Даты в формате ДД.ММ.ГГГГ",
            AutoSize=true,Margin=new Padding(12,10,0,0) });
        var panelActions_GLA = Line("Actions",6,FlowDirection.RightToLeft);
        CancelButton = ActionButton(panelActions_GLA,"Cancel","Отмена","Закрыть карточку без изменений",()=>DialogResult=DialogResult.Cancel);
        ActionButton(panelActions_GLA,"Apply","Применить","Проверить данные и внести изменения в реестр",() =>
        {
            try
            {
                grid.EndEdit();
                var staff = new List<Assignment>();
                foreach (DataGridViewRow row in grid.Rows)
                {
                    string Cell(int i) => row.Cells[i].Value?.ToString()?.Trim() ?? "";
                    try
                    {
                        staff.Add(new Assignment(Cell(0),Cell(1),Cell(7),Cell(6),Cell(2),
                            DataService.ParseMoney(Cell(3)),DataService.ParseDate(Cell(4)),DataService.ParseDate(Cell(5))));
                    }
                    catch (FormatException error)
                    {
                        throw new FormatException($"Строка {row.Index+1}. {error.Message}");
                    }
                }
                var candidate = new Contract(textBoxCode_GLA.Text.Trim(),textBoxCompany_GLA.Text.Trim(),
                    comboBoxKind_GLA.Text.Trim(),DataService.ParseDate(textBoxStart_GLA.Text),
                    DataService.ParseDate(textBoxEnd_GLA.Text),DataService.ParseMoney(textBoxAmount_GLA.Text),
                    textBoxNotes_GLA.Text,staff);
                DataService.CheckCode(all,candidate,previous);
                Result = candidate;
                DialogResult = DialogResult.OK;
            }
            catch (FormatException error)
            {
                MessageBox.Show(this,error.Message,"Проверьте данные",MessageBoxButtons.OK,MessageBoxIcon.Warning);
            }
        });
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) toolTipInput_GLA.Dispose();
        base.Dispose(disposing);
    }
}
