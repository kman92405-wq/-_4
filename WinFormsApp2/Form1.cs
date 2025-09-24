namespace WinFormsApp2 // Сорокин Владимир Андреевич
{
    public partial class Form1 : Form // класс
    {
        public Form1()
        {
            InitializeComponent();
        }



        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            double x, y, final;
            bool rez1 = double.TryParse(textBox1.Text, out x);
            if (rez1 == false)
            {
                MessageBox.Show($"Неверный формат числа {textBox1.Text}!");
                return;
            }
            bool rez2 = double.TryParse(textBox1.Text, out y);
            if (rez2 == false)
            {
                MessageBox.Show($"Неверный формат числа {textBox2.Text}!");
                return;
            }

            double xInRadians = x * (Math.PI / 180);
            double yInRadians = y * (Math.PI / 180);

            final = 2 * (Math.Sin(xInRadians) + Math.Cos(yInRadians));
            label2.Text = final.ToString();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {
                       
        }
    }
}