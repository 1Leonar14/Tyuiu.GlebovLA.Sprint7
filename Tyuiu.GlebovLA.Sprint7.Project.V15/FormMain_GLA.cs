using Tyuiu.GlebovLA.Sprint7.Project.V15.Lib;

namespace Tyuiu.GlebovLA.Sprint7.Project.V15;

public partial class FormMain_GLA : Form
{
    private readonly DataService service = new();
    private List<Contract> all = new();
    private List<Contract> visible = new();
    private readonly List<ToolStripItem> needsSelection = new();
    private readonly List<Label> values_GLA = new();
    private string? path;
    private string sortBy = "Code";
    private bool descending, dirty, rebuilding;
    private readonly string sample = Path.Combine(AppContext.BaseDirectory, "Data", "Contracts.csv");

    public FormMain_GLA()
    {
        InitializeComponent();
        BuildCommands();
        GridStyle.Configure(dataGridViewContracts_GLA);
        GridStyle.Configure(dataGridViewStaff_GLA);
        GridStyle.StaffColumns(dataGridViewStaff_GLA);
        var grid = dataGridViewContracts_GLA;
        GridStyle.Add(grid,"Code","Шифр",92,true);
        GridStyle.Add(grid,"Company","Организация",210,true);
        GridStyle.Add(grid,"Kind","Вид",115,true);
        GridStyle.Add(grid,"Start","Начало",113,true);
        GridStyle.Add(grid,"End","Окончание",123,true);
        GridStyle.Add(grid,"Amount","Сумма, ₽",137,true);
        GridStyle.Add(grid,"Status","Статус",143,true);
        GridStyle.Add(grid,"Staff","Сотрудники",184,true);
        grid.ColumnHeaderMouseClick += (_, e) =>
        {
            if (e.ColumnIndex < 0) return;
            string column = (string)grid.Columns[e.ColumnIndex].Tag!;
            descending = sortBy == column && !descending;
            sortBy = column;
            RefreshView(Current);
        };
        grid.SelectionChanged += (_, _) => { if (!rebuilding) ShowStaff(); };
        grid.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) Edit(Current); };
        comboBoxStatus_GLA.Items.AddRange(new object[] { "Все статусы", "Действует", "Срок истёк", "Запланирован" });
        comboBoxStatus_GLA.SelectedIndex = 0;
        textBoxSearch_GLA.TextChanged += (_, _) => RefreshView();
        comboBoxKind_GLA.SelectedIndexChanged += (_, _) => RefreshView();
        comboBoxStatus_GLA.SelectedIndexChanged += (_, _) => RefreshView();
        buttonReset_GLA.Click += (_, _) => ResetFilters();
        toolTipHelp_GLA.SetToolTip(textBoxSearch_GLA, "Введите часть шифра, названия, примечания или данных сотрудника (Ctrl+F)");
        toolTipHelp_GLA.SetToolTip(comboBoxStatus_GLA, "Статус по датам начала и окончания на сегодня");
        toolTipHelp_GLA.SetToolTip(comboBoxKind_GLA, "Отбор по виду договора");
        toolTipHelp_GLA.SetToolTip(buttonReset_GLA, "Очистить поиск и фильтры");
        toolTipHelp_GLA.SetToolTip(textBoxNotes_GLA, "Примечание к выбранному договору");
        toolTipHelp_GLA.SetToolTip(panelChart_GLA, "Общая сумма договоров каждого вида по текущему отбору");
        BuildStats();
        FormClosing += (_, e) => { if (!CanLeave()) e.Cancel = true; };
        Shown += (_, _) =>
        {
            splitRegister_GLA.Panel1MinSize = LogicalToDeviceUnits(85);
            splitRegister_GLA.Panel2MinSize = LogicalToDeviceUnits(147);
            if (File.Exists(sample)) LoadFile(sample, true);
            else ResetFilters();
        };
    }

    private Contract? Current => dataGridViewContracts_GLA.CurrentRow?.Tag as Contract;

    private void BuildCommands()
    {
        ToolStripMenuItem Menu(string key, string title)
        {
            var entry_GLA = new ToolStripMenuItem(title) { Name = "menu" + key + "_GLA" };
            menuMain_GLA.Items.Add(entry_GLA);
            return entry_GLA;
        }
        void Command(ToolStripMenuItem parent, string key, string title, Keys shortcut,
            Action action, string? button = null, bool select = false)
        {
            var command_GLA = new ToolStripMenuItem(title)
            {
                Name = "menuItem" + key + "_GLA", ShortcutKeys = shortcut, ToolTipText = title
            };
            command_GLA.Click += (_, _) => action();
            parent.DropDownItems.Add(command_GLA);
            if (select) needsSelection.Add(command_GLA);
            if (button == null) return;
            var button_GLA = new ToolStripButton(button)
            {
                Name = "button" + key + "_GLA", Padding = new Padding(7, 4, 7, 4),
                DisplayStyle = ToolStripItemDisplayStyle.Text, ToolTipText = title + " (" + new KeysConverter().ConvertToString(shortcut) + ")"
            };
            button_GLA.Click += (_, _) => action();
            toolStripActions_GLA.Items.Add(button_GLA);
            if (select) needsSelection.Add(button_GLA);
        }
        var file_GLA = Menu("File", "Файл");
        var edit_GLA = Menu("Edit", "Правка");
        var view_GLA = Menu("View", "Вид");
        var help_GLA = Menu("Help", "Справка");
        Command(file_GLA,"New","Новый реестр",Keys.Control|Keys.N,() => { if (CanLeave()) Replace(new(),null); });
        Command(file_GLA,"Open","Открыть CSV",Keys.Control|Keys.O,OpenFile,"Открыть");
        Command(file_GLA,"Save","Сохранить весь реестр",Keys.Control|Keys.S,() => Save(false),"Сохранить");
        Command(file_GLA,"SaveAs","Сохранить как…",Keys.Control|Keys.Shift|Keys.S,() => Save(true));
        Command(file_GLA,"Example","Открыть учебный пример",Keys.None,() => { if (CanLeave()) LoadFile(sample,true); });
        Command(file_GLA,"Exit","Выход",Keys.Alt|Keys.F4,Close);
        toolStripActions_GLA.Items.Add(new ToolStripSeparator { Name="separatorEdit_GLA" });
        Command(edit_GLA,"Add","Добавить договор",Keys.Control|Keys.D,() => Edit(null),"+ Договор");
        Command(edit_GLA,"Edit","Изменить выбранный договор",Keys.F2,() => Edit(Current),"Изменить",true);
        Command(edit_GLA,"Delete","Удалить выбранный договор",Keys.Control|Keys.Delete,Delete,"Удалить",true);
        Command(edit_GLA,"Search","Найти",Keys.Control|Keys.F,() => { textBoxSearch_GLA.Focus(); textBoxSearch_GLA.SelectAll(); });
        Command(edit_GLA,"Reset","Сбросить фильтры",Keys.Control|Keys.R,() => ResetFilters());
        toolStripActions_GLA.Items.Add(new ToolStripSeparator { Name="separatorReport_GLA" });
        Command(view_GLA,"Register","Показать договоры",Keys.Control|Keys.D1,() => tabsWorkspace_GLA.SelectedIndex=0);
        Command(view_GLA,"Stats","Показать статистику",Keys.Control|Keys.D2,() => tabsWorkspace_GLA.SelectedIndex=1,"Статистика");
        Command(help_GLA,"Guide","Руководство пользователя",Keys.F1,() => HelpWindow(false),"Справка");
        Command(help_GLA,"About","О программе",Keys.None,() => HelpWindow(true));
        tabsWorkspace_GLA.SelectedIndexChanged += (_,_) => ShowStaff();
    }

    private void HelpWindow(bool about)
    {
        using var formHelp_GLA = new FormHelp_GLA(about);
        formHelp_GLA.ShowDialog(this);
    }

    private void ResetFilters(Contract? selected = null)
    {
        rebuilding = true;
        textBoxSearch_GLA.Clear();
        comboBoxStatus_GLA.SelectedIndex = 0;
        comboBoxKind_GLA.Items.Clear();
        comboBoxKind_GLA.Items.Add("Все виды");
        foreach (var kind in all.Select(c => c.Kind).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(x => x))
            comboBoxKind_GLA.Items.Add(kind);
        comboBoxKind_GLA.SelectedIndex = 0;
        rebuilding = false;
        RefreshView(selected);
    }

    private void RefreshView(Contract? selected = null)
    {
        if (rebuilding) return;
        rebuilding = true;
        string? kind = comboBoxKind_GLA.SelectedIndex > 0 ? comboBoxKind_GLA.Text : null;
        string? status = comboBoxStatus_GLA.SelectedIndex > 0 ? comboBoxStatus_GLA.Text : null;
        var filtered = service.SearchData(all, textBoxSearch_GLA.Text, kind, status, DateTime.Today);
        visible = service.SortData(filtered, sortBy, descending, DateTime.Today);
        var grid = dataGridViewContracts_GLA;
        grid.SuspendLayout();
        grid.Rows.Clear();
        int index = 0;
        foreach (var c in visible)
        {
            int row = grid.Rows.Add(c.Code, c.Company, c.Kind, c.Start.ToString("dd.MM.yyyy"),
                c.End.ToString("dd.MM.yyyy"), c.Amount.ToString("N2"), c.Status(DateTime.Today), c.StaffNames);
            grid.Rows[row].Tag = c;
            grid.Rows[row].Cells[6].Style.ForeColor = c.Status(DateTime.Today) switch
            {
                "Действует" => Color.Teal, "Срок истёк" => Color.Sienna, _ => Color.SteelBlue
            };
            if (ReferenceEquals(c, selected)) index = row;
        }
        foreach (DataGridViewColumn col in grid.Columns)
            col.HeaderCell.SortGlyphDirection = (string?)col.Tag != sortBy ? SortOrder.None :
                descending ? SortOrder.Descending : SortOrder.Ascending;
        if (visible.Count > 0) grid.CurrentCell = grid[0, index];
        grid.ResumeLayout();
        rebuilding = false;
        ShowStaff();
        ShowStats();
        UpdateTitle();
    }

    private void UpdateTitle()
    {
        string title = path == null ? "Новый реестр" : Path.GetFileName(path);
        Text = (dirty ? "* " : "") + title + " — Договорная деятельность";
        labelFile_GLA.Text = (dirty ? "Есть изменения   •   " : "") + title;
        labelFile_GLA.ToolTipText = path ?? "Файл ещё не сохранён";
        labelCount_GLA.Text = $"Показано {visible.Count} из {all.Count}    •    Сумма {visible.Sum(c=>c.Amount):N2} ₽   ";
    }

    private void ShowStaff()
    {
        var item = Current;
        foreach (var command in needsSelection) command.Enabled = item != null && tabsWorkspace_GLA.SelectedIndex == 0;
        dataGridViewStaff_GLA.Rows.Clear();
        labelStaff_GLA.Text = item == null ? (all.Count == 0 ? "Добавьте договор или откройте CSV" : "Совпадений нет. Измените поиск или фильтры.")
            : $"Сотрудники по договору {item.Code}   ·   {item.Staff.Count}";
        textBoxNotes_GLA.Text = item == null ? "" : "Примечание — " + (item.Notes.Length == 0 ? "нет" : item.Notes);
        if (item == null) return;
        foreach (var a in item.Staff)
            dataGridViewStaff_GLA.Rows.Add(a.Number, a.FullName, a.Position, a.Salary.ToString("N2"),
                a.Start.ToString("dd.MM.yyyy"), a.End.ToString("dd.MM.yyyy"), a.Phone, a.Address);
        dataGridViewStaff_GLA.ClearSelection();
    }

    private void Edit(Contract? previous)
    {
        using var formContract_GLA = new FormContract_GLA(all,previous);
        if (formContract_GLA.ShowDialog(this)!=DialogResult.OK || formContract_GLA.Result == null) return;
        Contract item = formContract_GLA.Result;
        if (previous == null) all.Add(item);
        else all[all.IndexOf(previous)] = item;
        dirty = true;
        tabsWorkspace_GLA.SelectedIndex = 0;
        ResetFilters(item);
    }

    private void Delete()
    {
        if (Current is not Contract item) return;
        if (MessageBox.Show(this,$"Удалить договор {item.Code} и его назначения сотрудников?",
            "Удаление договора",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes) return;
        all.Remove(item);
        dirty = true;
        ResetFilters();
    }

    private bool CanLeave()
    {
        if (!dirty) return true;
        var choice = MessageBox.Show(this,"Сохранить изменения в реестре?","Несохранённые изменения",
            MessageBoxButtons.YesNoCancel,MessageBoxIcon.Question);
        return choice == DialogResult.No || choice == DialogResult.Yes && Save(false);
    }

    private void Replace(List<Contract> data,string? newPath)
    {
        all = data;
        path = newPath;
        dirty = false;
        tabsWorkspace_GLA.SelectedIndex = 0;
        ResetFilters();
    }

    private void OpenFile()
    {
        using var openFileDialog_GLA = new OpenFileDialog { Title="Открыть реестр договоров",Filter="Реестр CSV|*.csv",RestoreDirectory=true };
        if (openFileDialog_GLA.ShowDialog(this)==DialogResult.OK && CanLeave())
            LoadFile(openFileDialog_GLA.FileName, false);
    }

    private void LoadFile(string file, bool example)
    {
        try
        {
            var data = service.LoadData(file);
            Replace(data,example ? null : file);
            if (example) labelFile_GLA.Text = "Учебный пример   •   Сохраните копию для работы";
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or FormatException)
        {
            MessageBox.Show(this,e.Message,"Не удалось открыть реестр",MessageBoxButtons.OK,MessageBoxIcon.Warning);
            RefreshView();
        }
    }

    private bool Save(bool saveAs)
    {
        string? target = path;
        if (saveAs || target == null)
        {
            using var saveFileDialog_GLA = new SaveFileDialog {Title="Сохранить весь реестр",Filter="Реестр CSV|*.csv",
                FileName=path == null ? "Договоры.csv" : Path.GetFileName(path),DefaultExt="csv",RestoreDirectory=true};
            if (saveFileDialog_GLA.ShowDialog(this)!=DialogResult.OK) return false;
            target = saveFileDialog_GLA.FileName;
        }
        try
        {
            service.SaveData(target,all);
            path = target;
            dirty = false;
            UpdateTitle();
            return true;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or FormatException)
        {
            MessageBox.Show(this,e.Message,"Не удалось сохранить реестр",MessageBoxButtons.OK,MessageBoxIcon.Warning);
            return false;
        }
    }
}
