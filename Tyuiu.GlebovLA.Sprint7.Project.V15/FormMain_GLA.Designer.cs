namespace Tyuiu.GlebovLA.Sprint7.Project.V15;

partial class FormMain_GLA
{
    private System.ComponentModel.IContainer components;
    private MenuStrip menuMain_GLA;
    private ToolStrip toolStripActions_GLA;
    private StatusStrip statusStripFile_GLA;
    private ToolStripStatusLabel labelFile_GLA;
    private ToolStripStatusLabel labelCount_GLA;
    private TableLayoutPanel panelFilters_GLA;
    private TextBox textBoxSearch_GLA;
    private ComboBox comboBoxKind_GLA;
    private ComboBox comboBoxStatus_GLA;
    private Button buttonReset_GLA;
    private TabControl tabsWorkspace_GLA;
    private TabPage tabRegister_GLA;
    private TabPage tabStatistics_GLA;
    private SplitContainer splitRegister_GLA;
    private DataGridView dataGridViewContracts_GLA;
    private DataGridView dataGridViewStaff_GLA;
    private Label labelStaff_GLA;
    private TextBox textBoxNotes_GLA;
    private TableLayoutPanel panelTotals_GLA;
    private Panel panelChart_GLA;
    private ToolTip toolTipHelp_GLA;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        menuMain_GLA = new MenuStrip();
        toolStripActions_GLA = new ToolStrip();
        statusStripFile_GLA = new StatusStrip();
        labelFile_GLA = new ToolStripStatusLabel();
        labelCount_GLA = new ToolStripStatusLabel();
        panelFilters_GLA = new TableLayoutPanel();
        textBoxSearch_GLA = new TextBox();
        comboBoxKind_GLA = new ComboBox();
        comboBoxStatus_GLA = new ComboBox();
        buttonReset_GLA = new Button();
        tabsWorkspace_GLA = new TabControl();
        tabRegister_GLA = new TabPage();
        splitRegister_GLA = new SplitContainer();
        dataGridViewContracts_GLA = new DataGridView();
        dataGridViewStaff_GLA = new DataGridView();
        textBoxNotes_GLA = new TextBox();
        labelStaff_GLA = new Label();
        tabStatistics_GLA = new TabPage();
        panelChart_GLA = new Panel();
        panelTotals_GLA = new TableLayoutPanel();
        toolTipHelp_GLA = new ToolTip(components);
        statusStripFile_GLA.SuspendLayout();
        panelFilters_GLA.SuspendLayout();
        tabsWorkspace_GLA.SuspendLayout();
        tabRegister_GLA.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitRegister_GLA).BeginInit();
        splitRegister_GLA.Panel1.SuspendLayout();
        splitRegister_GLA.Panel2.SuspendLayout();
        splitRegister_GLA.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dataGridViewContracts_GLA).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dataGridViewStaff_GLA).BeginInit();
        tabStatistics_GLA.SuspendLayout();
        SuspendLayout();
        // 
        // menuMain_GLA
        // 
        menuMain_GLA.BackColor = Color.White;
        menuMain_GLA.ImageScalingSize = new Size(20, 20);
        menuMain_GLA.Location = new Point(0, 0);
        menuMain_GLA.Name = "menuMain_GLA";
        menuMain_GLA.Size = new Size(1180, 24);
        menuMain_GLA.TabIndex = 3;
        // 
        // toolStripActions_GLA
        // 
        toolStripActions_GLA.BackColor = Color.FromArgb(228, 237, 245);
        toolStripActions_GLA.GripStyle = ToolStripGripStyle.Hidden;
        toolStripActions_GLA.ImageScalingSize = new Size(20, 20);
        toolStripActions_GLA.Location = new Point(0, 24);
        toolStripActions_GLA.Name = "toolStripActions_GLA";
        toolStripActions_GLA.Padding = new Padding(10, 5, 10, 5);
        toolStripActions_GLA.RenderMode = ToolStripRenderMode.System;
        toolStripActions_GLA.Size = new Size(1180, 25);
        toolStripActions_GLA.TabIndex = 2;
        // 
        // statusStripFile_GLA
        // 
        statusStripFile_GLA.BackColor = Color.FromArgb(23, 53, 80);
        statusStripFile_GLA.ForeColor = Color.White;
        statusStripFile_GLA.ImageScalingSize = new Size(20, 20);
        statusStripFile_GLA.Items.AddRange(new ToolStripItem[] { labelFile_GLA, labelCount_GLA });
        statusStripFile_GLA.Location = new Point(0, 738);
        statusStripFile_GLA.Name = "statusStripFile_GLA";
        statusStripFile_GLA.ShowItemToolTips = true;
        statusStripFile_GLA.Size = new Size(1180, 22);
        statusStripFile_GLA.TabIndex = 4;
        // 
        // labelFile_GLA
        // 
        labelFile_GLA.Name = "labelFile_GLA";
        labelFile_GLA.Size = new Size(1165, 16);
        labelFile_GLA.Spring = true;
        labelFile_GLA.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // labelCount_GLA
        // 
        labelCount_GLA.Name = "labelCount_GLA";
        labelCount_GLA.Size = new Size(0, 16);
        // 
        // panelFilters_GLA
        // 
        panelFilters_GLA.ColumnCount = 4;
        panelFilters_GLA.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        panelFilters_GLA.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190F));
        panelFilters_GLA.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F));
        panelFilters_GLA.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 116F));
        panelFilters_GLA.Controls.Add(textBoxSearch_GLA, 0, 0);
        panelFilters_GLA.Controls.Add(comboBoxKind_GLA, 1, 0);
        panelFilters_GLA.Controls.Add(comboBoxStatus_GLA, 2, 0);
        panelFilters_GLA.Controls.Add(buttonReset_GLA, 3, 0);
        panelFilters_GLA.Dock = DockStyle.Top;
        panelFilters_GLA.Location = new Point(0, 49);
        panelFilters_GLA.Name = "panelFilters_GLA";
        panelFilters_GLA.Padding = new Padding(9, 9, 9, 6);
        panelFilters_GLA.RowCount = 1;
        panelFilters_GLA.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
        panelFilters_GLA.Size = new Size(1180, 54);
        panelFilters_GLA.TabIndex = 1;
        // 
        // textBoxSearch_GLA
        // 
        textBoxSearch_GLA.AccessibleName = "Поиск по реестру";
        textBoxSearch_GLA.Dock = DockStyle.Fill;
        textBoxSearch_GLA.Location = new Point(12, 12);
        textBoxSearch_GLA.Name = "textBoxSearch_GLA";
        textBoxSearch_GLA.PlaceholderText = "Поиск по шифру, организации, сотруднику…";
        textBoxSearch_GLA.Size = new Size(670, 30);
        textBoxSearch_GLA.TabIndex = 0;
        // 
        // comboBoxKind_GLA
        // 
        comboBoxKind_GLA.AccessibleName = "Вид договора";
        comboBoxKind_GLA.Dock = DockStyle.Fill;
        comboBoxKind_GLA.DropDownStyle = ComboBoxStyle.DropDownList;
        comboBoxKind_GLA.Location = new Point(688, 12);
        comboBoxKind_GLA.Name = "comboBoxKind_GLA";
        comboBoxKind_GLA.Size = new Size(184, 31);
        comboBoxKind_GLA.TabIndex = 1;
        // 
        // comboBoxStatus_GLA
        // 
        comboBoxStatus_GLA.AccessibleName = "Статус договора";
        comboBoxStatus_GLA.Dock = DockStyle.Fill;
        comboBoxStatus_GLA.DropDownStyle = ComboBoxStyle.DropDownList;
        comboBoxStatus_GLA.Location = new Point(878, 12);
        comboBoxStatus_GLA.Name = "comboBoxStatus_GLA";
        comboBoxStatus_GLA.Size = new Size(174, 31);
        comboBoxStatus_GLA.TabIndex = 2;
        // 
        // buttonReset_GLA
        // 
        buttonReset_GLA.Dock = DockStyle.Fill;
        buttonReset_GLA.Location = new Point(1059, 10);
        buttonReset_GLA.Margin = new Padding(4, 1, 3, 5);
        buttonReset_GLA.Name = "buttonReset_GLA";
        buttonReset_GLA.Size = new Size(109, 33);
        buttonReset_GLA.TabIndex = 3;
        buttonReset_GLA.Text = "Сбросить";
        // 
        // tabsWorkspace_GLA
        // 
        tabsWorkspace_GLA.Controls.Add(tabRegister_GLA);
        tabsWorkspace_GLA.Controls.Add(tabStatistics_GLA);
        tabsWorkspace_GLA.Dock = DockStyle.Fill;
        tabsWorkspace_GLA.Location = new Point(0, 103);
        tabsWorkspace_GLA.Name = "tabsWorkspace_GLA";
        tabsWorkspace_GLA.Padding = new Point(18, 7);
        tabsWorkspace_GLA.SelectedIndex = 0;
        tabsWorkspace_GLA.ShowToolTips = true;
        tabsWorkspace_GLA.Size = new Size(1180, 635);
        tabsWorkspace_GLA.TabIndex = 0;
        // 
        // tabRegister_GLA
        // 
        tabRegister_GLA.BackColor = Color.White;
        tabRegister_GLA.Controls.Add(splitRegister_GLA);
        tabRegister_GLA.Location = new Point(4, 40);
        tabRegister_GLA.Name = "tabRegister_GLA";
        tabRegister_GLA.Padding = new Padding(8);
        tabRegister_GLA.Size = new Size(1172, 591);
        tabRegister_GLA.TabIndex = 0;
        tabRegister_GLA.Text = "Договоры";
        tabRegister_GLA.ToolTipText = "Реестр и сотрудники выбранного договора";
        // 
        // splitRegister_GLA
        // 
        splitRegister_GLA.Dock = DockStyle.Fill;
        splitRegister_GLA.Location = new Point(8, 8);
        splitRegister_GLA.Name = "splitRegister_GLA";
        splitRegister_GLA.Orientation = Orientation.Horizontal;
        // 
        // splitRegister_GLA.Panel1
        // 
        splitRegister_GLA.Panel1.Controls.Add(dataGridViewContracts_GLA);
        // 
        // splitRegister_GLA.Panel2
        // 
        splitRegister_GLA.Panel2.Controls.Add(dataGridViewStaff_GLA);
        splitRegister_GLA.Panel2.Controls.Add(textBoxNotes_GLA);
        splitRegister_GLA.Panel2.Controls.Add(labelStaff_GLA);
        splitRegister_GLA.Size = new Size(1156, 575);
        splitRegister_GLA.SplitterDistance = 351;
        splitRegister_GLA.SplitterWidth = 6;
        splitRegister_GLA.TabIndex = 0;
        // 
        // dataGridViewContracts_GLA
        // 
        dataGridViewContracts_GLA.ColumnHeadersHeight = 29;
        dataGridViewContracts_GLA.Dock = DockStyle.Fill;
        dataGridViewContracts_GLA.Location = new Point(0, 0);
        dataGridViewContracts_GLA.Name = "dataGridViewContracts_GLA";
        dataGridViewContracts_GLA.RowHeadersWidth = 51;
        dataGridViewContracts_GLA.Size = new Size(1156, 351);
        dataGridViewContracts_GLA.TabIndex = 0;
        // 
        // dataGridViewStaff_GLA
        // 
        dataGridViewStaff_GLA.ColumnHeadersHeight = 29;
        dataGridViewStaff_GLA.Dock = DockStyle.Fill;
        dataGridViewStaff_GLA.Location = new Point(0, 34);
        dataGridViewStaff_GLA.Name = "dataGridViewStaff_GLA";
        dataGridViewStaff_GLA.RowHeadersWidth = 51;
        dataGridViewStaff_GLA.Size = new Size(1156, 139);
        dataGridViewStaff_GLA.TabIndex = 0;
        // 
        // textBoxNotes_GLA
        // 
        textBoxNotes_GLA.BackColor = Color.White;
        textBoxNotes_GLA.Dock = DockStyle.Bottom;
        textBoxNotes_GLA.Location = new Point(0, 173);
        textBoxNotes_GLA.Multiline = true;
        textBoxNotes_GLA.Name = "textBoxNotes_GLA";
        textBoxNotes_GLA.ReadOnly = true;
        textBoxNotes_GLA.ScrollBars = ScrollBars.Vertical;
        textBoxNotes_GLA.Size = new Size(1156, 45);
        textBoxNotes_GLA.TabIndex = 1;
        // 
        // labelStaff_GLA
        // 
        labelStaff_GLA.AutoEllipsis = true;
        labelStaff_GLA.Dock = DockStyle.Top;
        labelStaff_GLA.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        labelStaff_GLA.Location = new Point(0, 0);
        labelStaff_GLA.Name = "labelStaff_GLA";
        labelStaff_GLA.Size = new Size(1156, 34);
        labelStaff_GLA.TabIndex = 2;
        labelStaff_GLA.Text = "Сотрудники";
        labelStaff_GLA.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // tabStatistics_GLA
        // 
        tabStatistics_GLA.BackColor = Color.White;
        tabStatistics_GLA.Controls.Add(panelChart_GLA);
        tabStatistics_GLA.Controls.Add(panelTotals_GLA);
        tabStatistics_GLA.Location = new Point(4, 37);
        tabStatistics_GLA.Name = "tabStatistics_GLA";
        tabStatistics_GLA.Padding = new Padding(12);
        tabStatistics_GLA.Size = new Size(1172, 594);
        tabStatistics_GLA.TabIndex = 1;
        tabStatistics_GLA.Text = "Статистика";
        tabStatistics_GLA.ToolTipText = "Показатели по отобранным договорам";
        // 
        // panelChart_GLA
        // 
        panelChart_GLA.AutoScroll = true;
        panelChart_GLA.Dock = DockStyle.Fill;
        panelChart_GLA.Location = new Point(12, 117);
        panelChart_GLA.Name = "panelChart_GLA";
        panelChart_GLA.Size = new Size(1148, 465);
        panelChart_GLA.TabIndex = 0;
        // 
        // panelTotals_GLA
        // 
        panelTotals_GLA.ColumnCount = 5;
        panelTotals_GLA.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
        panelTotals_GLA.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
        panelTotals_GLA.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
        panelTotals_GLA.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
        panelTotals_GLA.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
        panelTotals_GLA.Dock = DockStyle.Top;
        panelTotals_GLA.Location = new Point(12, 12);
        panelTotals_GLA.Name = "panelTotals_GLA";
        panelTotals_GLA.RowCount = 1;
        panelTotals_GLA.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
        panelTotals_GLA.Size = new Size(1148, 105);
        panelTotals_GLA.TabIndex = 1;
        // 
        // FormMain_GLA
        // 
        AutoScaleDimensions = new SizeF(120F, 120F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White;
        ClientSize = new Size(1180, 760);
        Controls.Add(tabsWorkspace_GLA);
        Controls.Add(panelFilters_GLA);
        Controls.Add(toolStripActions_GLA);
        Controls.Add(menuMain_GLA);
        Controls.Add(statusStripFile_GLA);
        Font = new Font("Segoe UI", 10F);
        ForeColor = Color.FromArgb(23, 53, 80);
        MainMenuStrip = menuMain_GLA;
        MinimumSize = new Size(800, 560);
        Name = "FormMain_GLA";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Реестр договоров";
        statusStripFile_GLA.ResumeLayout(false);
        statusStripFile_GLA.PerformLayout();
        panelFilters_GLA.ResumeLayout(false);
        panelFilters_GLA.PerformLayout();
        tabsWorkspace_GLA.ResumeLayout(false);
        tabRegister_GLA.ResumeLayout(false);
        splitRegister_GLA.Panel1.ResumeLayout(false);
        splitRegister_GLA.Panel2.ResumeLayout(false);
        splitRegister_GLA.Panel2.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)splitRegister_GLA).EndInit();
        splitRegister_GLA.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dataGridViewContracts_GLA).EndInit();
        ((System.ComponentModel.ISupportInitialize)dataGridViewStaff_GLA).EndInit();
        tabStatistics_GLA.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }
}
