namespace Tyuiu.VyazovES.Sprint7
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            menuStripUp = new MenuStrip();
            toolStripMenuItem1 = new ToolStripMenuItem();
            файлToolStripMenuItem = new ToolStripMenuItem();
            открытьToolStripMenuItem = new ToolStripMenuItem();
            сохранитьToolStripMenuItem = new ToolStripMenuItem();
            графикиToolStripMenuItem = new ToolStripMenuItem();
            договорыToolStripMenuItem = new ToolStripMenuItem();
            суммаДоговоровToolStripMenuItem = new ToolStripMenuItem();
            сотрудникиToolStripMenuItem = new ToolStripMenuItem();
            окладыСотрудниковToolStripMenuItem = new ToolStripMenuItem();
            оПрограммеToolStripMenuItem = new ToolStripMenuItem();
            dataGridViewData = new DataGridView();
            textBoxSearch = new TextBox();
            groupBoxData = new GroupBox();
            openFileDialogUp = new OpenFileDialog();
            saveFileDialogUp = new SaveFileDialog();
            groupBoxSearch = new GroupBox();
            buttonSearch = new Button();
            groupBoxMaxMinDogovor = new GroupBox();
            comboBoxMinMaxDogovor = new ComboBox();
            buttonMaxMinDogovor = new Button();
            textBoxMaxMinDogovor = new TextBox();
            groupBoxMaxMinSalary = new GroupBox();
            comboBoxMinMaxSalary = new ComboBox();
            buttonMaxMinSalary = new Button();
            textBoxMaxMinSalary = new TextBox();
            groupBoxChart = new GroupBox();
            chartResult = new System.Windows.Forms.DataVisualization.Charting.Chart();
            pictureBox1 = new PictureBox();
            menuStripUp.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewData).BeginInit();
            groupBoxData.SuspendLayout();
            groupBoxSearch.SuspendLayout();
            groupBoxMaxMinDogovor.SuspendLayout();
            groupBoxMaxMinSalary.SuspendLayout();
            groupBoxChart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartResult).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // menuStripUp
            // 
            menuStripUp.BackColor = SystemColors.ActiveBorder;
            menuStripUp.Items.AddRange(new ToolStripItem[] { toolStripMenuItem1, файлToolStripMenuItem, графикиToolStripMenuItem, оПрограммеToolStripMenuItem });
            menuStripUp.Location = new Point(0, 0);
            menuStripUp.Name = "menuStripUp";
            menuStripUp.Size = new Size(1485, 24);
            menuStripUp.TabIndex = 0;
            menuStripUp.Text = "Файл";
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(12, 20);
            // 
            // файлToolStripMenuItem
            // 
            файлToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { открытьToolStripMenuItem, сохранитьToolStripMenuItem });
            файлToolStripMenuItem.Name = "файлToolStripMenuItem";
            файлToolStripMenuItem.Size = new Size(48, 20);
            файлToolStripMenuItem.Text = "Файл";
            // 
            // открытьToolStripMenuItem
            // 
            открытьToolStripMenuItem.Name = "открытьToolStripMenuItem";
            открытьToolStripMenuItem.Size = new Size(180, 22);
            открытьToolStripMenuItem.Text = "Открыть";
            открытьToolStripMenuItem.Click += открытьToolStripMenuItem_Click;
            // 
            // сохранитьToolStripMenuItem
            // 
            сохранитьToolStripMenuItem.Name = "сохранитьToolStripMenuItem";
            сохранитьToolStripMenuItem.Size = new Size(180, 22);
            сохранитьToolStripMenuItem.Text = "Сохранить";
            сохранитьToolStripMenuItem.Click += сохранитьToolStripMenuItem_Click;
            // 
            // графикиToolStripMenuItem
            // 
            графикиToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { договорыToolStripMenuItem, сотрудникиToolStripMenuItem });
            графикиToolStripMenuItem.Name = "графикиToolStripMenuItem";
            графикиToolStripMenuItem.Size = new Size(67, 20);
            графикиToolStripMenuItem.Text = "Графики";
            // 
            // договорыToolStripMenuItem
            // 
            договорыToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { суммаДоговоровToolStripMenuItem });
            договорыToolStripMenuItem.Name = "договорыToolStripMenuItem";
            договорыToolStripMenuItem.Size = new Size(140, 22);
            договорыToolStripMenuItem.Text = "Договоры";
            // 
            // суммаДоговоровToolStripMenuItem
            // 
            суммаДоговоровToolStripMenuItem.Name = "суммаДоговоровToolStripMenuItem";
            суммаДоговоровToolStripMenuItem.Size = new Size(173, 22);
            суммаДоговоровToolStripMenuItem.Text = "Сумма договоров";
            суммаДоговоровToolStripMenuItem.Click += суммаДоговоровToolStripMenuItem_Click;
            // 
            // сотрудникиToolStripMenuItem
            // 
            сотрудникиToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { окладыСотрудниковToolStripMenuItem });
            сотрудникиToolStripMenuItem.Name = "сотрудникиToolStripMenuItem";
            сотрудникиToolStripMenuItem.Size = new Size(140, 22);
            сотрудникиToolStripMenuItem.Text = "Сотрудники";
            // 
            // окладыСотрудниковToolStripMenuItem
            // 
            окладыСотрудниковToolStripMenuItem.Name = "окладыСотрудниковToolStripMenuItem";
            окладыСотрудниковToolStripMenuItem.Size = new Size(190, 22);
            окладыСотрудниковToolStripMenuItem.Text = "Оклады сотрудников";
            окладыСотрудниковToolStripMenuItem.Click += окладыСотрудниковToolStripMenuItem_Click;
            // 
            // оПрограммеToolStripMenuItem
            // 
            оПрограммеToolStripMenuItem.Name = "оПрограммеToolStripMenuItem";
            оПрограммеToolStripMenuItem.Size = new Size(94, 20);
            оПрограммеToolStripMenuItem.Text = "О программе";
            оПрограммеToolStripMenuItem.Click += оПрограммеToolStripMenuItem_Click;
            // 
            // dataGridViewData
            // 
            dataGridViewData.BackgroundColor = SystemColors.ControlLightLight;
            dataGridViewData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewData.Location = new Point(6, 22);
            dataGridViewData.Name = "dataGridViewData";
            dataGridViewData.Size = new Size(739, 533);
            dataGridViewData.TabIndex = 1;
            // 
            // textBoxSearch
            // 
            textBoxSearch.Location = new Point(6, 22);
            textBoxSearch.Name = "textBoxSearch";
            textBoxSearch.Size = new Size(352, 23);
            textBoxSearch.TabIndex = 2;
            // 
            // groupBoxData
            // 
            groupBoxData.BackColor = SystemColors.Control;
            groupBoxData.Controls.Add(dataGridViewData);
            groupBoxData.Location = new Point(12, 27);
            groupBoxData.Name = "groupBoxData";
            groupBoxData.Size = new Size(751, 561);
            groupBoxData.TabIndex = 3;
            groupBoxData.TabStop = false;
            groupBoxData.Text = "Вывод данных:";
            // 
            // openFileDialogUp
            // 
            openFileDialogUp.FileName = "openFileDialog1";
            // 
            // groupBoxSearch
            // 
            groupBoxSearch.Controls.Add(buttonSearch);
            groupBoxSearch.Controls.Add(textBoxSearch);
            groupBoxSearch.Location = new Point(769, 36);
            groupBoxSearch.Name = "groupBoxSearch";
            groupBoxSearch.Size = new Size(364, 81);
            groupBoxSearch.TabIndex = 4;
            groupBoxSearch.TabStop = false;
            groupBoxSearch.Text = "Поиск любого совпадения по таблице";
            // 
            // buttonSearch
            // 
            buttonSearch.Location = new Point(6, 52);
            buttonSearch.Name = "buttonSearch";
            buttonSearch.Size = new Size(352, 23);
            buttonSearch.TabIndex = 3;
            buttonSearch.Text = "Найти совпадение в файле";
            buttonSearch.UseVisualStyleBackColor = true;
            buttonSearch.Click += buttonSearch_Click;
            // 
            // groupBoxMaxMinDogovor
            // 
            groupBoxMaxMinDogovor.Controls.Add(comboBoxMinMaxDogovor);
            groupBoxMaxMinDogovor.Controls.Add(buttonMaxMinDogovor);
            groupBoxMaxMinDogovor.Controls.Add(textBoxMaxMinDogovor);
            groupBoxMaxMinDogovor.Location = new Point(769, 123);
            groupBoxMaxMinDogovor.Name = "groupBoxMaxMinDogovor";
            groupBoxMaxMinDogovor.Size = new Size(370, 81);
            groupBoxMaxMinDogovor.TabIndex = 5;
            groupBoxMaxMinDogovor.TabStop = false;
            groupBoxMaxMinDogovor.Text = "Найти max/min сумму догвора";
            // 
            // comboBoxMinMaxDogovor
            // 
            comboBoxMinMaxDogovor.FormattingEnabled = true;
            comboBoxMinMaxDogovor.Items.AddRange(new object[] { "Максимальная сумма", "Минимальная сумма" });
            comboBoxMinMaxDogovor.Location = new Point(6, 23);
            comboBoxMinMaxDogovor.Name = "comboBoxMinMaxDogovor";
            comboBoxMinMaxDogovor.Size = new Size(194, 23);
            comboBoxMinMaxDogovor.TabIndex = 6;
            // 
            // buttonMaxMinDogovor
            // 
            buttonMaxMinDogovor.Location = new Point(6, 52);
            buttonMaxMinDogovor.Name = "buttonMaxMinDogovor";
            buttonMaxMinDogovor.Size = new Size(358, 23);
            buttonMaxMinDogovor.TabIndex = 3;
            buttonMaxMinDogovor.Text = "Найти в файле";
            buttonMaxMinDogovor.UseVisualStyleBackColor = true;
            buttonMaxMinDogovor.Click += buttonMaxMinDogovor_Click;
            // 
            // textBoxMaxMinDogovor
            // 
            textBoxMaxMinDogovor.Location = new Point(206, 22);
            textBoxMaxMinDogovor.Name = "textBoxMaxMinDogovor";
            textBoxMaxMinDogovor.Size = new Size(158, 23);
            textBoxMaxMinDogovor.TabIndex = 2;
            // 
            // groupBoxMaxMinSalary
            // 
            groupBoxMaxMinSalary.Controls.Add(comboBoxMinMaxSalary);
            groupBoxMaxMinSalary.Controls.Add(buttonMaxMinSalary);
            groupBoxMaxMinSalary.Controls.Add(textBoxMaxMinSalary);
            groupBoxMaxMinSalary.Location = new Point(1145, 123);
            groupBoxMaxMinSalary.Name = "groupBoxMaxMinSalary";
            groupBoxMaxMinSalary.Size = new Size(326, 81);
            groupBoxMaxMinSalary.TabIndex = 7;
            groupBoxMaxMinSalary.TabStop = false;
            groupBoxMaxMinSalary.Text = "Найти max/min сумму оклада сотрудников";
            // 
            // comboBoxMinMaxSalary
            // 
            comboBoxMinMaxSalary.FormattingEnabled = true;
            comboBoxMinMaxSalary.Items.AddRange(new object[] { "Максимальный оклад", "Минимальный оклад" });
            comboBoxMinMaxSalary.Location = new Point(6, 23);
            comboBoxMinMaxSalary.Name = "comboBoxMinMaxSalary";
            comboBoxMinMaxSalary.Size = new Size(194, 23);
            comboBoxMinMaxSalary.TabIndex = 6;
            // 
            // buttonMaxMinSalary
            // 
            buttonMaxMinSalary.Location = new Point(6, 52);
            buttonMaxMinSalary.Name = "buttonMaxMinSalary";
            buttonMaxMinSalary.Size = new Size(314, 23);
            buttonMaxMinSalary.TabIndex = 3;
            buttonMaxMinSalary.Text = "Найти в файле";
            buttonMaxMinSalary.UseVisualStyleBackColor = true;
            buttonMaxMinSalary.Click += buttonMaxMinSalary_Click;
            // 
            // textBoxMaxMinSalary
            // 
            textBoxMaxMinSalary.Location = new Point(206, 22);
            textBoxMaxMinSalary.Name = "textBoxMaxMinSalary";
            textBoxMaxMinSalary.Size = new Size(114, 23);
            textBoxMaxMinSalary.TabIndex = 2;
            // 
            // groupBoxChart
            // 
            groupBoxChart.Controls.Add(chartResult);
            groupBoxChart.Location = new Point(769, 210);
            groupBoxChart.Name = "groupBoxChart";
            groupBoxChart.Size = new Size(708, 378);
            groupBoxChart.TabIndex = 8;
            groupBoxChart.TabStop = false;
            groupBoxChart.Text = "Графики функций";
            // 
            // chartResult
            // 
            chartArea1.Name = "ChartArea1";
            chartResult.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartResult.Legends.Add(legend1);
            chartResult.Location = new Point(9, 22);
            chartResult.Name = "chartResult";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartResult.Series.Add(series1);
            chartResult.Size = new Size(693, 350);
            chartResult.TabIndex = 0;
            chartResult.Text = "chart1";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(1147, 39);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(326, 78);
            pictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
            pictureBox1.TabIndex = 9;
            pictureBox1.TabStop = false;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1485, 600);
            Controls.Add(pictureBox1);
            Controls.Add(groupBoxChart);
            Controls.Add(groupBoxMaxMinSalary);
            Controls.Add(groupBoxMaxMinDogovor);
            Controls.Add(groupBoxSearch);
            Controls.Add(groupBoxData);
            Controls.Add(menuStripUp);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            MainMenuStrip = menuStripUp;
            MaximizeBox = false;
            Name = "FormMain";
            Text = "Договоры Онлайн";
            Load += FormMain_Load;
            menuStripUp.ResumeLayout(false);
            menuStripUp.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewData).EndInit();
            groupBoxData.ResumeLayout(false);
            groupBoxSearch.ResumeLayout(false);
            groupBoxSearch.PerformLayout();
            groupBoxMaxMinDogovor.ResumeLayout(false);
            groupBoxMaxMinDogovor.PerformLayout();
            groupBoxMaxMinSalary.ResumeLayout(false);
            groupBoxMaxMinSalary.PerformLayout();
            groupBoxChart.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartResult).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStripUp;
        private DataGridView dataGridViewData;
        private TextBox textBoxSearch;
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem файлToolStripMenuItem;
        private GroupBox groupBoxData;
        private ToolStripMenuItem открытьToolStripMenuItem;
        private ToolStripMenuItem сохранитьToolStripMenuItem;
        private OpenFileDialog openFileDialogUp;
        private SaveFileDialog saveFileDialogUp;
        private GroupBox groupBoxSearch;
        private Button buttonSearch;
        private GroupBox groupBoxMaxMinDogovor;
        private Button buttonMaxMinDogovor;
        private TextBox textBoxMaxMinDogovor;
        private ComboBox comboBoxMinMaxDogovor;
        private GroupBox groupBoxMaxMinSalary;
        private ComboBox comboBoxMinMaxSalary;
        private Button buttonMaxMinSalary;
        private TextBox textBoxMaxMinSalary;
        private GroupBox groupBoxChart;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartResult;
        private ToolStripMenuItem графикиToolStripMenuItem;
        private ToolStripMenuItem договорыToolStripMenuItem;
        private ToolStripMenuItem суммаДоговоровToolStripMenuItem;
        private ToolStripMenuItem сотрудникиToolStripMenuItem;
        private ToolStripMenuItem окладыСотрудниковToolStripMenuItem;
        private PictureBox pictureBox1;
        private ToolStripMenuItem оПрограммеToolStripMenuItem;
    }
}
