using System.Diagnostics.Metrics;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        Queue<patentes> serials = new Queue<patentes>();
        int Counter = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void Addbt_Click(object sender, EventArgs e)
        {
            string Name = this.Nameb.Text;
            int Age = int.Parse(this.Ageb.Text);
            int Weight = int.Parse(this.Weightb.Text);
            string Gender = this.Genderb.Text;
            Counter++;
            patentes Patients = new patentes { SRNo = Counter, Name = Name, Age = Age, Weight = Weight, Gender = Gender };

            this.serials.Enqueue(Patients);
            this.Nameb.Text = "";
            this.Ageb.Text = "";
            this.Weightb.Text = "";
            this.Genderb.Text = "";

            var data = this.serials.Select(x => new { x.SRNo, x.Name, x.Age, x.Weight, x.Gender }).ToList();
            this.Patientslist.DataSource = data;



        }



                      
                        private void Doc1_Click(object sender, EventArgs e)
        {
            Doctor(textBox1);
        }

            private void Doctor(TextBox txt)
            {


                if (serials.Count > 0)
                {

                    patentes patentes = serials.Peek();
                    txt.Text = patentes.Name.ToString();
                    this.Addbt.Text = "Counter is " + patentes.Name;
                    serials.Dequeue();
                    this.Patientslist.DataSource = serials.ToList();
                }
                else
                {
                    this.Addbt.Text = "No more patients in the queue.";
                }
            


        

            }
            private void Doc2_Click(object sender, EventArgs e)
            {
                Doctor(textBox2);
            }

            private void Doc4_Click(object sender, EventArgs e)
            {
                Doctor(textBox3);
            }
    }
}
