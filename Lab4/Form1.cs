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
    }
}
