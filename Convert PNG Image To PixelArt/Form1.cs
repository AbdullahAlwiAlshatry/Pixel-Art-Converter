using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows.Forms;
using ImageProcessor;
using ImageProcessor.Imaging;
using System.Collections.Generic;

namespace Convert_PNG_Image_To_PixelArt
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        string filePath = "";
        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            LinearGradientBrush linearGradientBrush = new LinearGradientBrush(new System.Drawing.Point(0, 0), new System.Drawing.Point(800, 800), System.Drawing.Color.FromArgb(90, System.Drawing.Color.White), System.Drawing.Color.FromArgb(90, System.Drawing.Color.White));
            e.Graphics.FillRectangle(linearGradientBrush, new System.Drawing.Rectangle(0, 0, 822, 668));
        }
        private void pictureBox1_Click(object sender, System.EventArgs e)
        {

            OpenFileDialog ofd = new OpenFileDialog();

            // عنوان النافذة
            ofd.Title = "اختر صورة";

            // السماح بصيغ الصور فقط (بدون صور الويب)
            ofd.Filter =
                "Image Files (*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.tiff)|" +
                "*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.tiff";

            ofd.Multiselect = false;
            ofd.CheckFileExists = true;
            ofd.CheckPathExists = true;

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                filePath = ofd.FileName;

                // 🛡️ 1) فحص الامتداد
                string[] allowedExtensions =
                { ".jpg", ".jpeg", ".png", ".bmp", ".gif", ".tiff" };

                string ext = Path.GetExtension(filePath).ToLower();

                if (!allowedExtensions.Contains(ext))
                {
                    MessageBox.Show("امتداد غير مسموح", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 🛡️ 2) فحص أن الملف صورة فعلية
                try
                {
                    using (var img = System.Drawing.Image.FromFile(filePath))
                    {
                        // الصورة سليمة
                        pictureBox1.Image = new Bitmap(img);
                    }
                }
                catch
                {
                    MessageBox.Show("الملف ليس صورة صالحة", "خطأ أمني",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }


        string fullDirPath = null;
        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(filePath)) return;

            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string directoryName = "PixelArt - " + Path.GetRandomFileName();
            fullDirPath = Path.Combine(desktopPath, directoryName);
            Directory.CreateDirectory(fullDirPath);

            string nameFile = Path.GetFileNameWithoutExtension(filePath);
            string ext = Path.GetExtension(filePath);

 

            using (Form frm = new Form()
            {
                FormBorderStyle = FormBorderStyle.Fixed3D,
                ControlBox = false,
                Size = new System.Drawing.Size(250, 80),
                StartPosition = FormStartPosition.CenterScreen
            })
            {
                Label lbl = new Label()
                {
                    Text = "👍",
                    Size = new System.Drawing.Size(80, 80),
                    Location = new System.Drawing.Point(160, -10),
                    Font = new Font("Segoe UI Symbol", 45, FontStyle.Bold)
                };
                Label lbl1 = new Label()
                {
                    Text = "Done!!!",
                    Size = new System.Drawing.Size(170, 100),
                    Location = new System.Drawing.Point(15, 10),
                    Font = new Font("Segoe UI Variable Text", 30, FontStyle.Bold)
                };

                frm.Controls.AddRange(new Control[] { lbl, lbl1 });
                _ = Task.Run(async () =>
                {
                    for (int i = 2; i < 257; i += 5)
                    {
                        var tasks = new List<Task>();

                        for (int j = 0; j < 5 && (i + j) <= 256; j++)
                        {
                            int pixelSize = i + j;
                            string outputPath = Path.Combine(fullDirPath, $"{nameFile}_pixel_{pixelSize}{ext}");
                            tasks.Add(Task.Run(() => createImage(filePath, outputPath, pixelSize)));
                        }
                        
                        await Task.WhenAll(tasks);
                    }
                    frm.Invoke(new Action(() => frm.Close()));
                });
                frm.ShowDialog();
            }
        }

        void createImage(string inputPath, string outputPath, int pixelSize)
        {
            using (var factory = new ImageProcessor.ImageFactory())
            {
                factory.Load(inputPath)
                       .Pixelate(pixelSize)
                       .Save(outputPath);
            }

            pictureBox1.Image = null;
        }


        private void label1_MouseMove(object sender, MouseEventArgs e) { labelGitHub.Image = Properties.Resources.GitHub___after; }
        private void label2_MouseMove(object sender, MouseEventArgs e) { label2.Image = Properties.Resources.Linkedin___after; }
        private void label1_MouseLeave(object sender, EventArgs e) { labelGitHub.Image = Properties.Resources.GitHub; }
        private void label2_MouseLeave(object sender, EventArgs e) { label2.Image = Properties.Resources.Linkedin; }

        private void labelGitHub_Click(object sender, EventArgs e) { Process.Start("https://github.com/AbdullahAlwiAlshatry"); }
        private void label2_Click(object sender, EventArgs e) { Process.Start("https://www.linkedin.com/in/abdullah-al-shatry"); }

        private void pictureBox2_Click(object sender, EventArgs e) { Process.Start("https://github.com/AbdullahAlwiAlshatry/Pixel-Art-Converter-V2"); }
        private void pictureBox2_MouseHover(object sender, EventArgs e) { pictureBox2.Image = Image.FromFile("../../Pictures/Pixel-Art-28-1-2026 - 1.png"); }
        private void pictureBox2_MouseLeave(object sender, EventArgs e) { pictureBox2.Image = Image.FromFile("../../Pictures/Pixel-Art-28-1-2026.png"); }

    }
}













//using SixLabors.ImageSharp;
//using SixLabors.ImageSharp.Processing;
//using SixLabors.ImageSharp.Formats.Png;

//using (SixLabors.ImageSharp.Image image = SixLabors.ImageSharp.Image.Load(filePath))
//{
//    image.Mutate(x => x.Resize(200, 200));
//    image.Save(outputPath, new PngEncoder());
//    pictureBox1.Image = null;
//}