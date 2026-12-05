namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        int number;
        private void button1_Click(object sender, EventArgs e)
        {
            number = Convert.ToInt32(L1.Text);
            number++;
            L1.Text = number.ToString();
        }

        private void B2_Click(object sender, EventArgs e)
        {
            number = Convert.ToInt32(L1.Text);
            if (number % 5 != 0) { number--; }

            L1.Text = number.ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            number = 0;
            L1.Text = number.ToString();
        }
    }
}
