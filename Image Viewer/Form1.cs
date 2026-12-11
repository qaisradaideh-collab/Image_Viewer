using Image_Viewer.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Image_Viewer
{
    public partial class Form1 : Form
    {
        private OpenFileDialog ofd = new OpenFileDialog();
        private FileInfo fileInfo;
        private Image currentImage = null; 
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private double GetImageSize(Image image)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                image.Save(ms, image.RawFormat);

                return ms.Length / (1024.0 * 1024.0);
            }
        }
        private void DisplayImage(Image image, string name)
        {
            currentImage = image;

            pictureBox1.Image = currentImage;

            lblRes.Text = $"{image.Width} x {image.Height} px";

            lblSize.Text = $"{GetImageSize(image):F2} MB";

            lblName.Text = name;
        }
        private void btnRedAbstract_Click(object sender, EventArgs e)
        {
            DisplayImage(Resources.dark_red_abstract_5120x2880_27442,"Red Abstract");
        }

        private void btnBlue4k_Click(object sender, EventArgs e)
        {
            DisplayImage(Resources.futuristic_blue_3840x2160_22228, "Blue Abstract");

        }

        private void btnBlue8k_Click(object sender, EventArgs e)
        {
            DisplayImage(Resources.futuristic_blue_7680x4320_22185, "Blue Abstract");


        }

        private void btnPink_Click(object sender, EventArgs e)
        {
            DisplayImage(Resources.pink_light_blue_7680x4320_22187, "Pink Abstract");


        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                currentImage = Image.FromFile(ofd.FileName);

                pictureBox1.Image = currentImage;

                fileInfo = new FileInfo(ofd.FileName);

                double sizeInMB = fileInfo.Length / (1024.0 * 1024.0);

                lblSize.Text = $"{sizeInMB:F2} MB";

                lblRes.Text = $"{currentImage.Width} x {currentImage.Height} px";

                lblName.Text = Path.GetFileName(ofd.FileName);
            }


        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            pictureBox1.Image = null;
            currentImage = null;
            lblSize.Text = "None";
            lblRes.Text = "None";
            lblName.Text = "None";


        }

        private void btnSave_Click(object sender, EventArgs e)
        {

        }
    }
}
