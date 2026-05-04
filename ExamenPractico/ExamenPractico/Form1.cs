namespace ExamenPractico
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Add("Consulta general");
            comboBox1.Items.Add("Pediatría");
            comboBox1.Items.Add("Odontología");
            comboBox1.Items.Add("Laboratorio");
            comboBox1.Items.Add("Emergencia");
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int edad = int.Parse(textBox2.Text);
            double costo = 0;
            double descuento = 0;
            double total = 0;

            string consulta = comboBox1.Text;

            if (consulta == "Consulta general")
            {
                costo = 300;
            }

            else if (consulta == "Pediatría")
            {
                costo = 400;
            }

            else if (consulta == "Odontología")
            {
                costo = 500;
            }

            else if (consulta == "Laboratorio")
            {
                costo = 350;
            }

            else if (consulta == "Emergencia")
            {
                costo = 700;
            }


            if (edad < 18)
            {
                descuento = costo * 0.1;
            }

            else if (edad >= 60)
            {
                descuento = costo * 0.15;
            }

            total = costo - descuento;

            textBox4.Text = costo.ToString() + "Lps";
            textBox5.Text = descuento.ToString() + "Lps";
            textBox6.Text = total.ToString() + "Lps";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Add(
                textBox1.Text,
                textBox2.Text,
                comboBox1.Text,
                textBox4.Text,
                textBox5.Text,
                textBox6.Text
                );
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            comboBox1.SelectedItem = null;
            textBox1.Focus();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            DialogResult salir = MessageBox.Show("¿Desea salir del programa?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (salir == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
