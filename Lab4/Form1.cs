using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            // Выбираем первый элемент списка
            if (listBox1.Items.Count > 0)
            listBox1.SelectedIndex = 0;
        }

        private void Calculate()
        {
            // Проверяем, выбран ли элемент в списке
            if (listBox1.SelectedItem == null)
                return;

            // Получаем выбранную функцию
            string selectedFunc = listBox1.SelectedItem.ToString();

            // Пытаемся преобразовать текст из textBox1 в число
            if (!double.TryParse(textBox1.Text, out double argument))
            {
                // Если не число, можно показать сообщение или очистить результат
                textBox3.Text = "Ошибка ввода";
                return;
            }

            double result = 0;
            bool error = false;

            // Вычисляем в зависимости от выбранной функции
            switch (selectedFunc)
            {
                case "sin":
                    result = Math.Sin(argument);
                    break;
                case "cos":
                    result = Math.Cos(argument);
                    break;
                case "tg":
                    // Тангенс = sin / cos. При cos == 0 будет ошибка
                    double cos = Math.Cos(argument);
                    if (Math.Abs(cos) < 1e-10) // учитываем погрешность вычислений
                    {
                        textBox3.Text = "Не определен (cos=0)";
                        return;
                    }
                    result = Math.Sin(argument) / cos;
                    break;
                default:
                    result = 0;
                    break;
            }

            // Выводим результат в textBox3
            textBox3.Text = result.ToString();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            // Ничего не делаем
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            Calculate();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            Calculate();
        }
    }
}
