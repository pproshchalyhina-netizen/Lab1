namespace Lab1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.labelName = new System.Windows.Forms.Label();
            this.labelSurname = new System.Windows.Forms.Label();
            this.labelYear = new System.Windows.Forms.Label();
            this.labelGroup = new System.Windows.Forms.Label();
            this.labelCourse = new System.Windows.Forms.Label();
            this.textBoxName = new System.Windows.Forms.TextBox();
            this.textBoxSurname = new System.Windows.Forms.TextBox();
            this.textBoxYear = new System.Windows.Forms.TextBox();
            this.textBoxGroup = new System.Windows.Forms.TextBox();
            this.textBoxCourse = new System.Windows.Forms.TextBox();
            this.buttonOK = new System.Windows.Forms.Button();
            this.buttonClose = new System.Windows.Forms.Button();
            this.textBoxOutput = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // Labels
            // 
            this.labelName.Text = "Ім’я:";
            this.labelName.Location = new System.Drawing.Point(30, 30);

            this.labelSurname.Text = "Прізвище:";
            this.labelSurname.Location = new System.Drawing.Point(30, 70);

            this.labelYear.Text = "Рік народження:";
            this.labelYear.Location = new System.Drawing.Point(30, 110);

            this.labelGroup.Text = "Група:";
            this.labelGroup.Location = new System.Drawing.Point(30, 150);

            this.labelCourse.Text = "Курс:";
            this.labelCourse.Location = new System.Drawing.Point(30, 190);

            // TextBoxes
            this.textBoxName.Location = new System.Drawing.Point(150, 30);
            this.textBoxSurname.Location = new System.Drawing.Point(150, 70);
            this.textBoxYear.Location = new System.Drawing.Point(150, 110);
            this.textBoxGroup.Location = new System.Drawing.Point(150, 150);
            this.textBoxCourse.Location = new System.Drawing.Point(150, 190);

            // Buttons
            this.buttonOK.Text = "OK";
            this.buttonOK.Location = new System.Drawing.Point(50, 230);
            this.buttonOK.Click += new System.EventHandler(this.buttonOK_Click);
            this.buttonOK.DialogResult = System.Windows.Forms.DialogResult.OK;

            this.buttonClose.Text = "Close";
            this.buttonClose.Location = new System.Drawing.Point(150, 230);
            this.buttonClose.Click += new System.EventHandler(this.buttonClose_Click);
            this.buttonClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;

            // Output TextBox
            this.textBoxOutput.Location = new System.Drawing.Point(30, 280);
            this.textBoxOutput.Multiline = true;
            this.textBoxOutput.Size = new System.Drawing.Size(300, 120);

            // Form1
            this.ClientSize = new System.Drawing.Size(400, 420);
            this.Controls.Add(this.labelName);
            this.Controls.Add(this.labelSurname);
            this.Controls.Add(this.labelYear);
            this.Controls.Add(this.labelGroup);
            this.Controls.Add(this.labelCourse);
            this.Controls.Add(this.textBoxName);
            this.Controls.Add(this.textBoxSurname);
            this.Controls.Add(this.textBoxYear);
            this.Controls.Add(this.textBoxGroup);
            this.Controls.Add(this.textBoxCourse);
            this.Controls.Add(this.buttonOK);
            this.Controls.Add(this.buttonClose);
            this.Controls.Add(this.textBoxOutput);
            this.Name = "Form1";
            this.Text = "Лаб. 1 – Анкета студента";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label labelName;
        private System.Windows.Forms.Label labelSurname;
        private System.Windows.Forms.Label labelYear;
        private System.Windows.Forms.Label labelGroup;
        private System.Windows.Forms.Label labelCourse;
        private System.Windows.Forms.TextBox textBoxName;
        private System.Windows.Forms.TextBox textBoxSurname;
        private System.Windows.Forms.TextBox textBoxYear;
        private System.Windows.Forms.TextBox textBoxGroup;
        private System.Windows.Forms.TextBox textBoxCourse;
        private System.Windows.Forms.Button buttonOK;
        private System.Windows.Forms.Button buttonClose;
        private System.Windows.Forms.TextBox textBoxOutput;
    }
}


