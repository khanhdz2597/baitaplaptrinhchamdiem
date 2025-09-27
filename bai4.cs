namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        int f, s, a;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            f = Convert.ToInt32(textBox1.Text);
            s = Convert.ToInt32(textBox2.Text);

            a = f + s;
            textBox3.Text = Convert.ToString(a);

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            f = Convert.ToInt32(textBox1.Text);
            s = Convert.ToInt32(textBox2.Text);

            a = f - s;
            textBox3.Text = Convert.ToString(a);
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            f = Convert.ToInt32(textBox1.Text);
            s = Convert.ToInt32(textBox2.Text);

            a = f * s;
            textBox3.Text = Convert.ToString(a);
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            f = Convert.ToInt32(textBox1.Text);
            s = Convert.ToInt32(textBox2.Text);

            a = f / s;
            textBox3.Text = Convert.ToString(a);
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
