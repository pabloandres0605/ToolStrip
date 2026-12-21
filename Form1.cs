namespace ToolStrip
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void tsbLimpiar_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
        }

        private void tsbRojo_Click(object sender, EventArgs e)
        {
            textBox1.ForeColor = Color.Red;
        }

    }
}
