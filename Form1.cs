using System;
using System.Text;
using System.Windows.Forms;

namespace MovieTicketCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Event handler for the Calculate Total button
        /// Validates inputs, calculates total cost, and displays receipt
        /// </summary>
        private void btnCalculateTotal_Click(object sender, EventArgs e)
        {
            // Validate inputs and calculate if valid
            if (ValidateAndCalculate())
            {
                // Calculation successful - receipt is already displayed
            }
        }

        /// <summary>
        /// Validates all inputs and performs the calculation if valid
        /// Returns true if validation passes and calculation is performed
        /// </summary>
        private bool ValidateAndCalculate()
        {
            // Validate customer name
            if (string.IsNullOrWhiteSpace(txtCustomerName.Text))
            {
                MessageBox.Show("Please enter the customer's name.",
                    "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCustomerName.Focus();
                return false;
            }

            // Validate movie title
            if (string.IsNullOrWhiteSpace(txtMovieTitle.Text))
            {
                MessageBox.Show("Please enter the movie title.",
                    "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMovieTitle.Focus();
                return false;
            }

            // Validate and parse ticket price
            decimal ticketPrice;
            if (!decimal.TryParse(txtTicketPrice.Text, out ticketPrice))
            {
                MessageBox.Show("Please enter a valid price for the ticket.",
                    "Invalid Price", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTicketPrice.Focus();
                return false;
            }

            // Check if ticket price is positive
            if (ticketPrice <= 0)
            {
                MessageBox.Show("Ticket price must be greater than zero.",
                    "Invalid Price", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTicketPrice.Focus();
                return false;
            }

            // Validate and parse number of tickets
            int numberOfTickets;
            if (!int.TryParse(txtNumberOfTickets.Text, out numberOfTickets))
            {
                MessageBox.Show("Please enter a valid number of tickets.",
                    "Invalid Number", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNumberOfTickets.Focus();
                return false;
            }

            // Check if number of tickets is positive
            if (numberOfTickets <= 0)
            {
                MessageBox.Show("Number of tickets must be greater than zero.",
                    "Invalid Number", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNumberOfTickets.Focus();
                return false;
            }

            // All validations passed - perform calculation
            CalculateAndDisplayReceipt(txtCustomerName.Text, txtMovieTitle.Text, ticketPrice, numberOfTickets);
            return true;
        }

        /// <summary>
        /// Calculates the total cost and displays a formatted receipt
        /// Uses StringBuilder for efficient string building
        /// </summary>
        private void CalculateAndDisplayReceipt(string customerName, string movieTitle, decimal ticketPrice, int numberOfTickets)
        {
            // Calculate the total cost
            decimal totalCost = ticketPrice * numberOfTickets;

            // Build the receipt using StringBuilder
            StringBuilder receipt = new StringBuilder();

            // Add receipt header
            receipt.AppendLine("╔═══════════════════════════════════════════╗");
            receipt.AppendLine("║         MOVIE TICKET RECEIPT              ║");
            receipt.AppendLine("╚═══════════════════════════════════════════╝");
            receipt.AppendLine();

            // Add customer information
            receipt.AppendLine($"Customer Name: {customerName}");
            receipt.AppendLine($"Movie Title:   {movieTitle}");
            receipt.AppendLine();

            // Add line separator
            receipt.AppendLine(new string('-', 45));
            receipt.AppendLine();

            // Add ticket details
            receipt.AppendLine("TICKET DETAILS:");
            receipt.AppendLine($"  Price per Ticket: {ticketPrice.ToString("C")}");
            receipt.AppendLine($"  Number of Tickets: {numberOfTickets}");
            receipt.AppendLine();

            // Add line separator
            receipt.AppendLine(new string('-', 45));
            receipt.AppendLine();

            // Add total cost (formatted as currency)
            receipt.AppendLine($"TOTAL COST: {totalCost.ToString("C")}");
            receipt.AppendLine();

            // Add footer
            receipt.AppendLine(new string('-', 45));
            receipt.AppendLine("Thank you for your purchase!");
            receipt.AppendLine($"Date: {DateTime.Now.ToString("MM/dd/yyyy hh:mm tt")}");

            // Display the receipt in the text box
            txtReceipt.Text = receipt.ToString();
        }
    }
}
