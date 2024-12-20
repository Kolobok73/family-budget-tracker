namespace ProjectFamilyBudget.Forms
{
    partial class FormDirectoryReport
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
            checkBoxPeople = new CheckBox();
            checkBoxIncome = new CheckBox();
            checkBoxExpense = new CheckBox();
            buttonCreate = new Button();
            SuspendLayout();
            // 
            // checkBoxPeople
            // 
            checkBoxPeople.AutoSize = true;
            checkBoxPeople.Location = new Point(22, 22);
            checkBoxPeople.Name = "checkBoxPeople";
            checkBoxPeople.Size = new Size(57, 19);
            checkBoxPeople.TabIndex = 0;
            checkBoxPeople.Text = "Люди";
            checkBoxPeople.UseVisualStyleBackColor = true;
            // 
            // checkBoxIncome
            // 
            checkBoxIncome.AutoSize = true;
            checkBoxIncome.Location = new Point(22, 64);
            checkBoxIncome.Name = "checkBoxIncome";
            checkBoxIncome.Size = new Size(69, 19);
            checkBoxIncome.TabIndex = 1;
            checkBoxIncome.Text = "Доходы";
            checkBoxIncome.UseVisualStyleBackColor = true;
            // 
            // checkBoxExpense
            // 
            checkBoxExpense.AutoSize = true;
            checkBoxExpense.Location = new Point(22, 111);
            checkBoxExpense.Name = "checkBoxExpense";
            checkBoxExpense.Size = new Size(73, 19);
            checkBoxExpense.TabIndex = 2;
            checkBoxExpense.Text = "Расходы";
            checkBoxExpense.UseVisualStyleBackColor = true;
            // 
            // buttonCreate
            // 
            buttonCreate.Location = new Point(165, 54);
            buttonCreate.Name = "buttonCreate";
            buttonCreate.Size = new Size(134, 37);
            buttonCreate.TabIndex = 3;
            buttonCreate.Text = "Сформировать";
            buttonCreate.UseVisualStyleBackColor = true;
            buttonCreate.Click += buttonCreate_Click;
            // 
            // FormDirectoryReport
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(337, 157);
            Controls.Add(buttonCreate);
            Controls.Add(checkBoxExpense);
            Controls.Add(checkBoxIncome);
            Controls.Add(checkBoxPeople);
            Name = "FormDirectoryReport";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Выгрузка справочников";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox checkBoxPeople;
        private CheckBox checkBoxIncome;
        private CheckBox checkBoxExpense;
        private Button buttonCreate;
    }
}