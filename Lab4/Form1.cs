namespace Lab4
{
    public partial class MainWindow : Form
    {
        private PictureBox imageDisplay;
        public MainWindow()
        {
            InitializeComponent();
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
