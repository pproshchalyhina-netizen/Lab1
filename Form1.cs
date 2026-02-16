using System;
using System.Windows.Forms;

namespace Lab1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            // Перевірка даних
            string name = textBoxName.Text.Trim();
            string surname = textBoxSurname.Text.Trim();
            string group = textBoxGroup.Text.Trim();
            string course = textBoxCourse.Text.Trim();

            if (!int.TryParse(textBoxYear.Text, out int year) || year < 1900 || year > DateTime.Now.Year)
            {
                MessageBox.Show("Введіть коректний рік народження!");
                return;
            }

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(surname) ||
                string.IsNullOrEmpty(group) || string.IsNullOrEmpty(course))
            {
                MessageBox.Show("Заповніть усі поля!");
                return;
            }

            // Вивід у багаторядкове поле
            textBoxOutput.Text =
                $"Ім’я: {name}\r\n" +
                $"Прізвище: {surname}\r\n" +
                $"Рік народження: {year}\r\n" +
                $"Група: {group}\r\n" +
                $"Курс: {course}";
        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
