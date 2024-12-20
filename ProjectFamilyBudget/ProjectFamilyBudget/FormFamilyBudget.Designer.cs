namespace ProjectFamilyBudget
{
    partial class FormFamilyBudget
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
            menuStrip = new MenuStrip();
            справочникиToolStripMenuItem = new ToolStripMenuItem();
            PeopleToolStripMenuItem = new ToolStripMenuItem();
            IncomeToolStripMenuItem = new ToolStripMenuItem();
            ExpenseToolStripMenuItem = new ToolStripMenuItem();
            операцииToolStripMenuItem = new ToolStripMenuItem();
            PeopleIncomeToolStripMenuItem = new ToolStripMenuItem();
            PeopleExpenseToolStripMenuItem = new ToolStripMenuItem();
            отчетыToolStripMenuItem = new ToolStripMenuItem();
            DirectoryReportToolStripMenuItem = new ToolStripMenuItem();
            moneyReportToolStripMenuItem = new ToolStripMenuItem();
            expensePeopleReportToolStripMenuItem = new ToolStripMenuItem();
            menuStrip.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip
            // 
            menuStrip.ImageScalingSize = new Size(20, 20);
            menuStrip.Items.AddRange(new ToolStripItem[] { справочникиToolStripMenuItem, операцииToolStripMenuItem, отчетыToolStripMenuItem });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Padding = new Padding(7, 3, 0, 3);
            menuStrip.Size = new Size(881, 30);
            menuStrip.TabIndex = 0;
            menuStrip.Text = "menuStrip";
            // 
            // справочникиToolStripMenuItem
            // 
            справочникиToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { PeopleToolStripMenuItem, IncomeToolStripMenuItem, ExpenseToolStripMenuItem });
            справочникиToolStripMenuItem.Name = "справочникиToolStripMenuItem";
            справочникиToolStripMenuItem.Size = new Size(117, 24);
            справочникиToolStripMenuItem.Text = "Справочники";
            // 
            // PeopleToolStripMenuItem
            // 
            PeopleToolStripMenuItem.Name = "PeopleToolStripMenuItem";
            PeopleToolStripMenuItem.Size = new Size(139, 26);
            PeopleToolStripMenuItem.Text = "Люди";
            PeopleToolStripMenuItem.Click += PeopleToolStripMenuItem_Click;
            // 
            // IncomeToolStripMenuItem
            // 
            IncomeToolStripMenuItem.Name = "IncomeToolStripMenuItem";
            IncomeToolStripMenuItem.Size = new Size(139, 26);
            IncomeToolStripMenuItem.Text = "Доход";
            IncomeToolStripMenuItem.Click += IncomeToolStripMenuItem_Click;
            // 
            // ExpenseToolStripMenuItem
            // 
            ExpenseToolStripMenuItem.Name = "ExpenseToolStripMenuItem";
            ExpenseToolStripMenuItem.Size = new Size(139, 26);
            ExpenseToolStripMenuItem.Text = "Расход";
            ExpenseToolStripMenuItem.Click += ExpenseToolStripMenuItem_Click;
            // 
            // операцииToolStripMenuItem
            // 
            операцииToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { PeopleIncomeToolStripMenuItem, PeopleExpenseToolStripMenuItem });
            операцииToolStripMenuItem.Name = "операцииToolStripMenuItem";
            операцииToolStripMenuItem.Size = new Size(95, 24);
            операцииToolStripMenuItem.Text = "Операции";
            // 
            // PeopleIncomeToolStripMenuItem
            // 
            PeopleIncomeToolStripMenuItem.Name = "PeopleIncomeToolStripMenuItem";
            PeopleIncomeToolStripMenuItem.Size = new Size(238, 26);
            PeopleIncomeToolStripMenuItem.Text = "Добавление дохода";
            PeopleIncomeToolStripMenuItem.Click += PeopleIncomeToolStripMenuItem_Click;
            // 
            // PeopleExpenseToolStripMenuItem
            // 
            PeopleExpenseToolStripMenuItem.Name = "PeopleExpenseToolStripMenuItem";
            PeopleExpenseToolStripMenuItem.Size = new Size(238, 26);
            PeopleExpenseToolStripMenuItem.Text = "Добавление расхода";
            PeopleExpenseToolStripMenuItem.Click += PeopleExpenseToolStripMenuItem_Click;
            // 
            // отчетыToolStripMenuItem
            // 
            отчетыToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { DirectoryReportToolStripMenuItem, moneyReportToolStripMenuItem, expensePeopleReportToolStripMenuItem });
            отчетыToolStripMenuItem.Name = "отчетыToolStripMenuItem";
            отчетыToolStripMenuItem.Size = new Size(73, 24);
            отчетыToolStripMenuItem.Text = "Отчеты";
            // 
            // DirectoryReportToolStripMenuItem
            // 
            DirectoryReportToolStripMenuItem.Name = "DirectoryReportToolStripMenuItem";
            DirectoryReportToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.W;
            DirectoryReportToolStripMenuItem.Size = new Size(350, 26);
            DirectoryReportToolStripMenuItem.Text = "Документ со справочниками";
            DirectoryReportToolStripMenuItem.Click += DirectoryReportToolStripMenuItem_Click;
            // 
            // moneyReportToolStripMenuItem
            // 
            moneyReportToolStripMenuItem.Name = "moneyReportToolStripMenuItem";
            moneyReportToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.E;
            moneyReportToolStripMenuItem.Size = new Size(350, 26);
            moneyReportToolStripMenuItem.Text = "Движение денег";
            moneyReportToolStripMenuItem.Click += MoneyReportToolStripMenuItem_Click;
            // 
            // expensePeopleReportToolStripMenuItem
            // 
            expensePeopleReportToolStripMenuItem.Name = "expensePeopleReportToolStripMenuItem";
            expensePeopleReportToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.P;
            expensePeopleReportToolStripMenuItem.Size = new Size(350, 26);
            expensePeopleReportToolStripMenuItem.Text = "Траты людей";
            expensePeopleReportToolStripMenuItem.Click += ExpensePeopleReportToolStripMenuItem_Click;
            // 
            // FormFamilyBudget
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources._4671639;
            BackgroundImageLayout = ImageLayout.Zoom;
            ClientSize = new Size(881, 566);
            Controls.Add(menuStrip);
            MainMenuStrip = menuStrip;
            Margin = new Padding(3, 4, 3, 4);
            Name = "FormFamilyBudget";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Семейный бюджет";
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip;
        private ToolStripMenuItem справочникиToolStripMenuItem;
        private ToolStripMenuItem PeopleToolStripMenuItem;
        private ToolStripMenuItem IncomeToolStripMenuItem;
        private ToolStripMenuItem ExpenseToolStripMenuItem;
        private ToolStripMenuItem операцииToolStripMenuItem;
        private ToolStripMenuItem отчетыToolStripMenuItem;
        private ToolStripMenuItem PeopleIncomeToolStripMenuItem;
        private ToolStripMenuItem PeopleExpenseToolStripMenuItem;
        private ToolStripMenuItem DirectoryReportToolStripMenuItem;
        private ToolStripMenuItem moneyReportToolStripMenuItem;
        private ToolStripMenuItem expensePeopleReportToolStripMenuItem;
    }
}
