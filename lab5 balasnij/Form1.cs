using System;
using System.Reflection.Emit;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace lab5_balasnij
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Отримуємо текст із текстового поля
            string input = textBox1.Text;

            // Використовуємо регулярний вираз для пошуку двох і більше пробілів
            // і замінюємо їх на один пробіл
            string result = Regex.Replace(input, @"\s+", " ");

            // Виводимо результат у label
            label1.Text = "Результат: " + result.Trim();
        }
    }
}