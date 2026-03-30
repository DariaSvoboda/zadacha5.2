namespace zadacha5._2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Student student1 = new Student();
            Student student2 = new Student("Мария");
            Student student3 = new Student("Петр", 20);

            label1.Text = student1.PrintInfo();
            label2.Text = student2.PrintInfo();
            label3.Text = student3.PrintInfo();
        }
    }
}
