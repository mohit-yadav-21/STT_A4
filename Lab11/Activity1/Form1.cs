namespace Lab11
{
    public partial class Form1 : Form
    {

        public delegate void ColorChangedEventHandler(object sender, EventArgs e);
        public delegate void TextChangedEventHandler(object sender, EventArgs e);

        public event ColorChangedEventHandler ColorChangedEvent;
        public event TextChangedEventHandler TextChangedEvent;

        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
            ColorChangedEvent += UpdateLabelColor;
            TextChangedEvent += UpdateLabelText;
        }

        private void UpdateLabelColor(object sender, EventArgs e)
        {
            string selectedColor = cmbColors.SelectedItem?.ToString();

            if (selectedColor == "Red")
                lblDisplay.ForeColor = Color.Red;
            else if (selectedColor == "Green")
                lblDisplay.ForeColor = Color.Green;
            else if (selectedColor == "Blue")
                lblDisplay.ForeColor = Color.Blue;
        }

        private void UpdateLabelText(object sender, EventArgs e)
        {
            lblDisplay.Text = DateTime.Now.ToString("F");
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbColors.Items.Clear();
            cmbColors.Items.Add("Red");
            cmbColors.Items.Add("Green");
            cmbColors.Items.Add("Blue");
        }

        private void btnChangeColor_Click(object sender, EventArgs e)
        {
            ColorChangedEvent?.Invoke(this, EventArgs.Empty);
        }

        private void btnChangeText_Click(object sender, EventArgs e)
        {
            TextChangedEvent?.Invoke(this, EventArgs.Empty);
        }

    }
}
