using System;
using System.Drawing;
using System.Windows.Forms;

namespace AsciiArtProject.UI
{
    // Inherits from the base Form class to act as a native Windows dialog window
    public class ImagePreviewForm : Form
    {
        private PictureBox _pictureBox;
        private Button _btnLoad;
        private Button _btnConfirm;
        
        // Stores the absolute file path of the image selected by the user
        public string SelectedFilePath { get; private set; }

        public ImagePreviewForm()
        {
            //  Configure the main window properties
            this.Text = "Ascii Art - Image Preview";
            this.Size = new Size(500, 550);
            this.StartPosition = FormStartPosition.CenterScreen; // Center the window on the screen at startup
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            //  Initialize the image display area
            _pictureBox = new PictureBox
            {
                Size = new Size(450, 400),
                Location = new Point(15, 15),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.LightGray,
                SizeMode = PictureBoxSizeMode.Zoom // Ensure the image scales to fit the box while maintaining its original aspect ratio
            };

            //  Initialize the 'Load Image' button
            _btnLoad = new Button
            {
                Text = "Завантажити фото",
                Size = new Size(150, 40),
                Location = new Point(15, 430)
            };
            _btnLoad.Click += BtnLoad_Click; // Attach the click event handler

            //  Initialize the 'Convert' button
            _btnConfirm = new Button
            {
                Text = "Конвертувати!",
                Size = new Size(150, 40),
                Location = new Point(315, 430),
                Enabled = false // Keep the button disabled until an image is successfully loaded
            };
            _btnConfirm.Click += BtnConfirm_Click;

            //  Add all initialized controls to the form's visual collection
            this.Controls.Add(_pictureBox);
            this.Controls.Add(_btnLoad);
            this.Controls.Add(_btnConfirm);
        }

        // Handles the image loading process via a system file dialog
        private void BtnLoad_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                // Restrict file selection to common image formats
                ofd.Filter = "Images (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
                
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    SelectedFilePath = ofd.FileName;
                    
                    // Load and render the selected image into the PictureBox
                    _pictureBox.Image = Image.FromFile(SelectedFilePath);
                    
                    // Enable the confirmation button now that a valid image is loaded
                    _btnConfirm.Enabled = true; 
                }
            }
        }

        // Handles the final confirmation and window teardown
        private void BtnConfirm_Click(object sender, EventArgs e)
        {
            // Signal to the calling process that the selection was successful and close the form
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}