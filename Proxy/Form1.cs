namespace Proxy
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            _consultation = new BankConsultationProxy(new ListBoxConsultationLogger(listBox1));

            LoadQuestions();
        }

        private IBankConsultation _consultation;

        private void LoadQuestions()
        {
            var questions = _consultation.GetAvailableQuestions();

            comboBox1.Items.Clear();
            foreach (var q in questions)
                comboBox1.Items.Add(q);

            if (comboBox1.Items.Count > 0)
                comboBox1.SelectedIndex = 0;
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem is not FAQQuestion question)
            {
                MessageBox.Show("Оберіть питання зі списку.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = _consultation.GetAnswer(question);

            textBox1.Text = result.Answer;
            label1.Text = $"Джерело: {result.Source} | Час: {result.CreatedAt:HH:mm:ss}";

        }

        private void button2_Click(object sender, EventArgs e)
        {
            var list = _consultation.GetAvailableQuestions();
            var text = string.Join(Environment.NewLine, list.Select(x => "- " + x));
            MessageBox.Show(text, "Доступні питання", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
