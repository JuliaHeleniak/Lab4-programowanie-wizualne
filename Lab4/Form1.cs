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
    }
}
