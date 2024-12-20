namespace ProjectFamilyBudget.Forms
{
    partial class FormExpenses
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
            panel = new Panel();
            buttonEdit = new Button();
            buttonCansel = new Button();
            buttonAdd = new Button();
            dataGridViewData = new DataGridView();
            panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewData).BeginInit();
            SuspendLayout();
            // 
            // panel
            // 
            panel.Controls.Add(buttonEdit);
            panel.Controls.Add(buttonCansel);
            panel.Controls.Add(buttonAdd);
            panel.Dock = DockStyle.Right;
            panel.Location = new Point(709, 0);
            panel.Margin = new Padding(3, 4, 3, 4);
            panel.Name = "panel";
            panel.Size = new Size(205, 600);
            panel.TabIndex = 1;
            // 
            // buttonEdit
            // 
            buttonEdit.BackgroundImage = Properties.Resources.pen;
            buttonEdit.BackgroundImageLayout = ImageLayout.Zoom;
            buttonEdit.Location = new Point(41, 165);
            buttonEdit.Margin = new Padding(3, 4, 3, 4);
            buttonEdit.Name = "buttonEdit";
            buttonEdit.Size = new Size(118, 73);
            buttonEdit.TabIndex = 5;
            buttonEdit.UseVisualStyleBackColor = true;
            buttonEdit.Click += buttonEdit_Click;
            // 
            // buttonCansel
            // 
            buttonCansel.BackgroundImage = Properties.Resources.minus;
            buttonCansel.BackgroundImageLayout = ImageLayout.Zoom;
            buttonCansel.Location = new Point(41, 279);
            buttonCansel.Margin = new Padding(3, 4, 3, 4);
            buttonCansel.Name = "buttonCansel";
            buttonCansel.Size = new Size(118, 75);
            buttonCansel.TabIndex = 3;
            buttonCansel.UseVisualStyleBackColor = true;
            buttonCansel.Click += buttonCansel_Click;
            // 
            // buttonAdd
            // 
            buttonAdd.BackgroundImage = Properties.Resources.plus;
            buttonAdd.BackgroundImageLayout = ImageLayout.Zoom;
            buttonAdd.Location = new Point(41, 43);
            buttonAdd.Margin = new Padding(3, 4, 3, 4);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(118, 75);
            buttonAdd.TabIndex = 1;
            buttonAdd.UseVisualStyleBackColor = true;
            buttonAdd.Click += buttonAdd_Click;
            // 
            // dataGridViewData
            // 
            dataGridViewData.AllowUserToAddRows = false;
            dataGridViewData.AllowUserToDeleteRows = false;
            dataGridViewData.AllowUserToResizeColumns = false;
            dataGridViewData.AllowUserToResizeRows = false;
            dataGridViewData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewData.Dock = DockStyle.Fill;
            dataGridViewData.Location = new Point(0, 0);
            dataGridViewData.Margin = new Padding(3, 4, 3, 4);
            dataGridViewData.MultiSelect = false;
            dataGridViewData.Name = "dataGridViewData";
            dataGridViewData.ReadOnly = true;
            dataGridViewData.RowHeadersVisible = false;
            dataGridViewData.RowHeadersWidth = 51;
            dataGridViewData.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewData.Size = new Size(709, 600);
            dataGridViewData.TabIndex = 3;
            // 
            // FormExpenses
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 600);
            Controls.Add(dataGridViewData);
            Controls.Add(panel);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FormExpenses";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Расходы";
            Load += FormExpenses_Load;
            panel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewData).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel;
        private Button buttonCansel;
        private Button buttonAdd;
        private DataGridView dataGridViewData;
        private Button buttonEdit;
    }
}