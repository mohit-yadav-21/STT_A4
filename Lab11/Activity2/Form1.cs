namespace Lab11
{
    public class ColorEventArgs : EventArgs
    {
        public string ColorName { get; private set; }

        public ColorEventArgs(string colorName)
        {
            ColorName = colorName;
        }
    }

    public partial class Form1 : Form
    {
        public delegate void ColorChangedEventHandler(object sender, ColorEventArgs e);
        public delegate void TextChangedEventHandler(object sender, EventArgs e);

        public event ColorChangedEventHandler ColorChangedEvent;
        public event TextChangedEventHandler TextChangedEvent;

        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;

            ColorChangedEvent += UpdateLabelColor;
            ColorChangedEvent += ShowNotification;

            TextChangedEvent += UpdateLabelText;

            btnChangeColor.Click += btnChangeColor_Click;
            btnChangeText.Click += btnChangeText_Click;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbColors.Items.Clear();
            cmbColors.Items.Add("Red");
            cmbColors.Items.Add("Green");
            cmbColors.Items.Add("Blue");

        }

        private void UpdateLabelColor(object sender, ColorEventArgs e)
        {
            string selectedColor = e.ColorName;

            if (selectedColor == "Red")
                lblDisplay.ForeColor = Color.Red;
            else if (selectedColor == "Green")
                lblDisplay.ForeColor = Color.Green;
            else if (selectedColor == "Blue")
                lblDisplay.ForeColor = Color.Blue;
        }

        private void ShowNotification(object sender, ColorEventArgs e)
        {
            MessageBox.Show($"Selected Color: {e.ColorName}", "Color Changed");
        }

        private void UpdateLabelText(object sender, EventArgs e)
        {
            lblDisplay.Text = DateTime.Now.ToString("F");
        }

        private void btnChangeColor_Click(object sender, EventArgs e)
        {
            string selectedColor = cmbColors.SelectedItem?.ToString() ?? "Red";
            ColorChangedEvent?.Invoke(this, new ColorEventArgs(selectedColor));
        }

        private void btnChangeText_Click(object sender, EventArgs e)
        {
            TextChangedEvent?.Invoke(this, EventArgs.Empty);
        }
    }
}
