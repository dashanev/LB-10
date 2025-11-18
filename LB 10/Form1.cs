using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LB_10
{
    public partial class Form1 : Form
    {
        private Queue<int> integerQueue = new Queue<int>();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnAddElement_Click(object sender, EventArgs e)
        {
            // Спрощена логіка: зчитуємо значення з текстового поля textBoxInput
            if (int.TryParse(textBoxInput.Text, out int element))
            {
                // Додаємо елемент до черги
                integerQueue.Enqueue(element);

                // Оновлюємо відображення в ListBox
                UpdateQueueDisplay();

                // Очищуємо поле введення для наступного числа
                textBoxInput.Clear();
            }
            else
            {
                // Повідомлення про помилку, якщо введене значення не є цілим числом
                MessageBox.Show("Некоректне введення. Введіть ціле число.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void UpdateQueueDisplay()
        {
            listBoxQueue.Items.Clear(); // Очищаємо список
                                        // Відображаємо елементи у порядку їх додавання (Enqueue)
            foreach (int item in integerQueue)
            {
                listBoxQueue.Items.Add(item);
            }
        }

        private void btnRemoveElement_Click(object sender, EventArgs e)
        {
            // Перевіряємо, чи черга не порожня
            if (integerQueue.Count > 0)
            {
                // Видаляємо перший (найстаріший) елемент (Dequeue)
                int removedElement = integerQueue.Dequeue();

                MessageBox.Show($"Видалено елемент: {removedElement}", "Видалення", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Оновлюємо відображення
                UpdateQueueDisplay();
            }
            else
            {
                MessageBox.Show("Черга порожня. Нічого видаляти.", "Попередження", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            // **Коментар:** Ініціалізація змінної для зберігання суми.
            long sum = 0; // Використовуємо long про всяк випадок

            // **Коментар:** Проходимо по всіх елементах черги.
            // Важливо: цикл 'foreach' не видаляє елементи, а лише перебирає їх,
            // що зберігає цілісність черги для подальших операцій.
            foreach (int element in integerQueue)
            {
                // **Коментар:** Перевірка умови: елемент повинен бути більшим за 5.
                if (element > 5)
                {
                    // **Коментар:** Додаємо елемент до загальної суми.
                    sum += element;
                }
            }

            // **Коментар:** Виведення результату користувачеві.
            // Припускаючи, що ви використовуєте textBoxResult для відображення
            textBoxResult.Text = sum.ToString();

            // Також можна вивести у MessageBox:
            MessageBox.Show($"Сума елементів, більших за 5: {sum}", "Результат обчислення", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
