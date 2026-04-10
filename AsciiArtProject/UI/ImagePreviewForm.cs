using System;
using System.Drawing;
using System.Windows.Forms;

namespace AsciiArtProject.UI
{
    // Наслідуємося від Form, щоб цей клас став справжнім вікном Windows
    public class ImagePreviewForm : Form
    {
        private PictureBox _pictureBox;
        private Button _btnLoad;
        private Button _btnConfirm;
        
        // Тут ми будемо зберігати шлях, який вибрав користувач
        public string SelectedFilePath { get; private set; }

        public ImagePreviewForm()
        {
            // 1. Налаштовуємо саме вікно
            this.Text = "Ascii Art - Попередній перегляд";
            this.Size = new Size(500, 550);
            this.StartPosition = FormStartPosition.CenterScreen; // Відкрити по центру екрана
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // 2. Створюємо поле для картинки
            _pictureBox = new PictureBox
            {
                Size = new Size(450, 400),
                Location = new Point(15, 15),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.LightGray,
                SizeMode = PictureBoxSizeMode.Zoom // Картинка не буде розтягуватися, а збереже пропорції!
            };

            // 3. Створюємо кнопку "Завантажити фото"
            _btnLoad = new Button
            {
                Text = "Завантажити фото",
                Size = new Size(150, 40),
                Location = new Point(15, 430)
            };
            _btnLoad.Click += BtnLoad_Click; // Що робити при натисканні

            // 4. Створюємо кнопку "Конвертувати"
            _btnConfirm = new Button
            {
                Text = "Конвертувати!",
                Size = new Size(150, 40),
                Location = new Point(315, 430),
                Enabled = false // Вимкнена, поки не завантажать фото
            };
            _btnConfirm.Click += BtnConfirm_Click;

            // 5. Додаємо все це на вікно
            this.Controls.Add(_pictureBox);
            this.Controls.Add(_btnLoad);
            this.Controls.Add(_btnConfirm);
        }

        // Логіка вибору файлу
        private void BtnLoad_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Зображення (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    SelectedFilePath = ofd.FileName;
                    
                    // Завантажуємо картинку у вікно!
                    _pictureBox.Image = Image.FromFile(SelectedFilePath);
                    
                    // Вмикаємо кнопку підтвердження
                    _btnConfirm.Enabled = true; 
                }
            }
        }

        // Логіка підтвердження
        private void BtnConfirm_Click(object sender, EventArgs e)
        {
            // Кажемо системі, що користувач натиснув "ОК" і закриваємо вікно
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}