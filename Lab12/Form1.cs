namespace OrderPipeline
{
    public partial class Form1 : Form
    {
        // ===== Event Declarations =====

        // Custom EventArgs
        public class ShipEventArgs : EventArgs
        {
            public string Product { get; }
            public bool Express { get; }

            public ShipEventArgs(string p, bool ex)
            {
                Product = p;
                Express = ex;
            }
        }

        // Events for the pipeline
        public event EventHandler<ShipEventArgs> OrderCreated;
        public event EventHandler OrderRejected;
        public event EventHandler<string> OrderConfirmed;
        public event EventHandler<ShipEventArgs> OrderShipped;

        // Tracks whether order was confirmed
        private bool orderConfirmedFlag = false;

        public Form1()
        {
            InitializeComponent();

            // Subscribe event handlers
            OrderCreated += ValidateOrder;
            OrderCreated += DisplayOrderInfo;

            OrderRejected += ShowRejection;

            OrderConfirmed += ShowConfirmation;
        }

        private void btnProcessOrder_Click(object sender, EventArgs e)
        {
            // Create event arguments based on form inputs
            var args = new ShipEventArgs(
                cmbProduct.SelectedItem?.ToString(),
                chkExpress.Checked
            );

            // Raise OrderCreated event
            OrderCreated?.Invoke(this, args);
        }

        private void ValidateOrder(object sender, ShipEventArgs e)
        {
            // Check if quantity is valid
            if (numQuantity.Value <= 0)
            {
                // Invalid → update label + reset flag
                lblStatus.Text = "Order Invalid – Please retry";
                orderConfirmedFlag = false;

                // Raise OrderRejected
                OrderRejected?.Invoke(this, EventArgs.Empty);
            }
            else
            {
                // Valid → update label and raise OrderConfirmed
                lblStatus.Text = "Validated";

                // Raise OrderConfirmed and pass customer name
                OrderConfirmed?.Invoke(this, txtCustomer.Text);

                // Mark that order is confirmed
                orderConfirmedFlag = true;
            }
        }

        private void DisplayOrderInfo(object sender, ShipEventArgs e)
        {
            string message =
                $"Customer: {txtCustomer.Text}\n" +
                $"Product: {e.Product}\n" +
                $"Express: {e.Express}\n" +
                $"Quantity: {numQuantity.Value}";

            MessageBox.Show(message, "Order Summary");
        }

        private void ShowRejection(object sender, EventArgs e)
        {
            lblStatus.Text = "Order Invalid – Please retry";
        }

        private void ShowConfirmation(object sender, string customer)
        {
            lblStatus.Text = $"Order Processed Successfully for {customer}";
        }

        private void btnShipOrder_Click(object sender, EventArgs e)
        {
            // Task requirement: Only ship if previous order confirmed
            if (!orderConfirmedFlag)
            {
                MessageBox.Show("Cannot ship. Please confirm a valid order first.");
                return;
            }

            // Dynamic subscriber management for NotifyCourier
            if (chkExpress.Checked)
            {
                // Add NotifyCourier only when express is checked
                OrderShipped += NotifyCourier;
            }
            else
            {
                // Remove NotifyCourier when express is unchecked
                OrderShipped -= NotifyCourier;
            }

            // Always add ShowDispatch (fixed subscriber)
            OrderShipped += ShowDispatch;

            // Fire OrderShipped event
            var args = new ShipEventArgs(
                cmbProduct.SelectedItem?.ToString(),
                chkExpress.Checked
            );

            OrderShipped?.Invoke(this, args);

            // Remove ShowDispatch after firing (to avoid duplicates next time)
            OrderShipped -= ShowDispatch;
        }

        private void ShowDispatch(object sender, ShipEventArgs e)
        {
            lblStatus.Text = $"Product dispatched: {e.Product}";
        }

        private void NotifyCourier(object sender, ShipEventArgs e)
        {
            if (e.Express)
            {
                MessageBox.Show("Express delivery initiated!");
            }
        }


    }
}