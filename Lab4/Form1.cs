namespace Lab4
{
    public partial class MainWindow : Form
    {
        private PictureBox imageDisplay;
        public MainWindow()
        {
            InitializeComponent();
            imageDisplay = pictureBox1;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void loadimage_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Bitmap files (*.bmp)|*.bmp";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                imageDisplay.Image = new Bitmap(openFileDialog.FileName);
            }
        }
        private void RotateImage(RotateFlipType angle)
        {
            if (imageDisplay.Image != null)
            {
                Bitmap bmp = new Bitmap(imageDisplay.Image);
                bmp.RotateFlip(angle);
                imageDisplay.Image = bmp;
            }
        }
        private void rotateImage90() => RotateImage(RotateFlipType.Rotate90FlipNone);
        private void rotateImage180() => RotateImage(RotateFlipType.Rotate180FlipNone);
        private void rotateImage270() => RotateImage(RotateFlipType.Rotate270FlipNone);
        private void btnRotate_Click(object sender, EventArgs e)
        {
            if (radio90.Checked)
                rotateImage90();
            else if (radio180.Checked)
                rotateImage180();
            else if (radio270.Checked)
                rotateImage270();
        }
        private void InvertColors()
        {
            if (imageDisplay.Image != null)
            {
                Bitmap bmp = new Bitmap(imageDisplay.Image);
                for (int y = 0; y < bmp.Height; y++)
                {
                    for (int x = 0; x < bmp.Width; x++)
                    {
                        Color oldColor = bmp.GetPixel(x, y);
                        // Obliczanie negatywu dla ka¿dego kana³u RGB
                        Color newColor = Color.FromArgb(255 - oldColor.R, 255 - oldColor.G, 255 - oldColor.B);
                        bmp.SetPixel(x, y, newColor);
                    }
                }
                imageDisplay.Image = bmp;
            }
        }
        private void btnInvert_Click(object sender, EventArgs e) => InvertColors();
        private void upsideDown()
        {
            if (imageDisplay.Image != null)
            {
                Bitmap bmp = new Bitmap(imageDisplay.Image);
                // FlipY dokonuje odbicia lustrzanego w pionie (góra-dó³)
                bmp.RotateFlip(RotateFlipType.RotateNoneFlipY);
                imageDisplay.Image = bmp;
            }
        }
        private void btnUpsideDown_Click(object sender, EventArgs e) => upsideDown();
        
        private void onlyGreen()
        {
            if (imageDisplay.Image != null)
            {
                Bitmap bmp = new Bitmap(imageDisplay.Image);
                for (int y = 0; y < bmp.Height; y++)
                {
                    for (int x = 0; x < bmp.Width; x++)
                    {
                        Color pixel = bmp.GetPixel(x, y);

                        if (!(pixel.G > pixel.R && pixel.G > pixel.B))
                        {
                            bmp.SetPixel(x, y, Color.Black);
                        }
                    }
                }
                imageDisplay.Image = bmp;
            }
        }
        private void button1_Click(object sender, EventArgs e) => onlyGreen();
       
    }
}
