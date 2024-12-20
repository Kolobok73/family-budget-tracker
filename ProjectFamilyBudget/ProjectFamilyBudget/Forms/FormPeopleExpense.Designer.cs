namespace ProjectFamilyBudget.Forms
{
    partial class FormPeopleExpense
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            comboBoxPeople = new ComboBox();
            label3 = new Label();
            dateTimePicker = new DateTimePicker();
            groupBox = new GroupBox();
            dataGridView = new DataGridView();
            ColumnExpense = new DataGridViewComboBoxColumn();
            ColumnSum = new DataGridViewTextBoxColumn();
            buttonSave = new Button();
            buttonCansel = new Button();
            groupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(36, 21);
            label1.Name = "label1";
            label1.Size = new Size(53, 15);
            label1.TabIndex = 1;
            label1.Text = "Человек";
            // 
            // comboBoxPeople
            // 
            comboBoxPeople.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxPeople.FormattingEnabled = true;
            comboBoxPeople.Location = new Point(140, 18);
            comboBoxPeople.Name = "comboBoxPeople";
            comboBoxPeople.Size = new Size(212, 23);
            comboBoxPeople.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(57, 70);
            label3.Name = "label3";
            label3.Size = new Size(32, 15);
            label3.TabIndex = 8;
            label3.Text = "Дата";
            // 
            // dateTimePicker
            // 
            dateTimePicker.Enabled = false;
            dateTimePicker.Location = new Point(140, 64);
            dateTimePicker.Name = "dateTimePicker";
            dateTimePicker.Size = new Size(212, 23);
            dateTimePicker.TabIndex = 9;
            // 
            // groupBox
            // 
            groupBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBox.Controls.Add(dataGridView);
            groupBox.Location = new Point(12, 105);
            groupBox.Name = "groupBox";
            groupBox.Size = new Size(343, 328);
            groupBox.TabIndex = 10;
            groupBox.TabStop = false;
            groupBox.Text = "Расходы";
            // 
            // dataGridView
            // 
            dataGridView.AllowUserToResizeColumns = false;
            dataGridView.AllowUserToResizeRows = false;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Columns.AddRange(new DataGridViewColumn[] { ColumnExpense, ColumnSum });
            dataGridView.Dock = DockStyle.Fill;
            dataGridView.Location = new Point(3, 19);
            dataGridView.MultiSelect = false;
            dataGridView.Name = "dataGridView";
            dataGridView.RowHeadersVisible = false;
            dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView.Size = new Size(337, 306);
            dataGridView.TabIndex = 0;
            // 
            // ColumnExpense
            // 
            ColumnExpense.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnExpense.HeaderText = "Название";
            ColumnExpense.Name = "ColumnExpense";
            // 
            // ColumnSum
            // 
            ColumnSum.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnSum.HeaderText = "Сумма";
            ColumnSum.Name = "ColumnSum";
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(15, 455);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(101, 34);
            buttonSave.TabIndex = 11;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // buttonCansel
            // 
            buttonCansel.Location = new Point(249, 455);
            buttonCansel.Name = "buttonCansel";
            buttonCansel.Size = new Size(103, 34);
            buttonCansel.TabIndex = 12;
            buttonCansel.Text = "Отмена";
            buttonCansel.UseVisualStyleBackColor = true;
            buttonCansel.Click += buttonCansel_Click;
            // 
            // FormPeopleExpense
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(383, 515);
            Controls.Add(buttonCansel);
            Controls.Add(buttonSave);
            Controls.Add(groupBox);
            Controls.Add(dateTimePicker);
            Controls.Add(label3);
            Controls.Add(comboBoxPeople);
            Controls.Add(label1);
            Name = "FormPeopleExpense";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Добавление расхода";
            groupBox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox comboBoxPeople;
        private Label label3;
        private DateTimePicker dateTimePicker;
        private GroupBox groupBox;
        private DataGridView dataGridView;
        private DataGridViewComboBoxColumn ColumnExpense;
        private DataGridViewTextBoxColumn ColumnSum;
        private Button buttonSave;
        private Button buttonCansel;
    }
}