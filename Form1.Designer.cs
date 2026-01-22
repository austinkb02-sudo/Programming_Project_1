namespace MovieTicketCalculator
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblCustomerName = new System.Windows.Forms.Label();
            this.txtCustomerName = new System.Windows.Forms.TextBox();
            this.lblMovieTitle = new System.Windows.Forms.Label();
            this.txtMovieTitle = new System.Windows.Forms.TextBox();
            this.lblTicketPrice = new System.Windows.Forms.Label();
            this.txtTicketPrice = new System.Windows.Forms.TextBox();
            this.lblNumberOfTickets = new System.Windows.Forms.Label();
            this.txtNumberOfTickets = new System.Windows.Forms.TextBox();
            this.btnCalculateTotal = new System.Windows.Forms.Button();
            this.lblReceipt = new System.Windows.Forms.Label();
            this.txtReceipt = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            //
            // lblCustomerName
            //
            this.lblCustomerName.AutoSize = true;
            this.lblCustomerName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCustomerName.Location = new System.Drawing.Point(30, 30);
            this.lblCustomerName.Name = "lblCustomerName";
            this.lblCustomerName.Size = new System.Drawing.Size(123, 19);
            this.lblCustomerName.TabIndex = 0;
            this.lblCustomerName.Text = "Customer Name:";
            //
            // txtCustomerName
            //
            this.txtCustomerName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtCustomerName.Location = new System.Drawing.Point(200, 27);
            this.txtCustomerName.Name = "txtCustomerName";
            this.txtCustomerName.Size = new System.Drawing.Size(300, 25);
            this.txtCustomerName.TabIndex = 1;
            //
            // lblMovieTitle
            //
            this.lblMovieTitle.AutoSize = true;
            this.lblMovieTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblMovieTitle.Location = new System.Drawing.Point(30, 75);
            this.lblMovieTitle.Name = "lblMovieTitle";
            this.lblMovieTitle.Size = new System.Drawing.Size(89, 19);
            this.lblMovieTitle.TabIndex = 2;
            this.lblMovieTitle.Text = "Movie Title:";
            //
            // txtMovieTitle
            //
            this.txtMovieTitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtMovieTitle.Location = new System.Drawing.Point(200, 72);
            this.txtMovieTitle.Name = "txtMovieTitle";
            this.txtMovieTitle.Size = new System.Drawing.Size(300, 25);
            this.txtMovieTitle.TabIndex = 3;
            //
            // lblTicketPrice
            //
            this.lblTicketPrice.AutoSize = true;
            this.lblTicketPrice.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTicketPrice.Location = new System.Drawing.Point(30, 120);
            this.lblTicketPrice.Name = "lblTicketPrice";
            this.lblTicketPrice.Size = new System.Drawing.Size(146, 19);
            this.lblTicketPrice.TabIndex = 4;
            this.lblTicketPrice.Text = "Price per Ticket ($):";
            //
            // txtTicketPrice
            //
            this.txtTicketPrice.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTicketPrice.Location = new System.Drawing.Point(200, 117);
            this.txtTicketPrice.Name = "txtTicketPrice";
            this.txtTicketPrice.Size = new System.Drawing.Size(150, 25);
            this.txtTicketPrice.TabIndex = 5;
            //
            // lblNumberOfTickets
            //
            this.lblNumberOfTickets.AutoSize = true;
            this.lblNumberOfTickets.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblNumberOfTickets.Location = new System.Drawing.Point(30, 165);
            this.lblNumberOfTickets.Name = "lblNumberOfTickets";
            this.lblNumberOfTickets.Size = new System.Drawing.Size(143, 19);
            this.lblNumberOfTickets.TabIndex = 6;
            this.lblNumberOfTickets.Text = "Number of Tickets:";
            //
            // txtNumberOfTickets
            //
            this.txtNumberOfTickets.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNumberOfTickets.Location = new System.Drawing.Point(200, 162);
            this.txtNumberOfTickets.Name = "txtNumberOfTickets";
            this.txtNumberOfTickets.Size = new System.Drawing.Size(150, 25);
            this.txtNumberOfTickets.TabIndex = 7;
            //
            // btnCalculateTotal
            //
            this.btnCalculateTotal.BackColor = System.Drawing.Color.LightSkyBlue;
            this.btnCalculateTotal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnCalculateTotal.Location = new System.Drawing.Point(30, 220);
            this.btnCalculateTotal.Name = "btnCalculateTotal";
            this.btnCalculateTotal.Size = new System.Drawing.Size(470, 45);
            this.btnCalculateTotal.TabIndex = 8;
            this.btnCalculateTotal.Text = "Calculate Total";
            this.btnCalculateTotal.UseVisualStyleBackColor = false;
            this.btnCalculateTotal.Click += new System.EventHandler(this.btnCalculateTotal_Click);
            //
            // lblReceipt
            //
            this.lblReceipt.AutoSize = true;
            this.lblReceipt.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblReceipt.Location = new System.Drawing.Point(30, 285);
            this.lblReceipt.Name = "lblReceipt";
            this.lblReceipt.Size = new System.Drawing.Size(62, 19);
            this.lblReceipt.TabIndex = 9;
            this.lblReceipt.Text = "Receipt:";
            //
            // txtReceipt
            //
            this.txtReceipt.BackColor = System.Drawing.SystemColors.Window;
            this.txtReceipt.Font = new System.Drawing.Font("Consolas", 10F);
            this.txtReceipt.Location = new System.Drawing.Point(30, 310);
            this.txtReceipt.Multiline = true;
            this.txtReceipt.Name = "txtReceipt";
            this.txtReceipt.ReadOnly = true;
            this.txtReceipt.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtReceipt.Size = new System.Drawing.Size(470, 200);
            this.txtReceipt.TabIndex = 10;
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(534, 541);
            this.Controls.Add(this.txtReceipt);
            this.Controls.Add(this.lblReceipt);
            this.Controls.Add(this.btnCalculateTotal);
            this.Controls.Add(this.txtNumberOfTickets);
            this.Controls.Add(this.lblNumberOfTickets);
            this.Controls.Add(this.txtTicketPrice);
            this.Controls.Add(this.lblTicketPrice);
            this.Controls.Add(this.txtMovieTitle);
            this.Controls.Add(this.lblMovieTitle);
            this.Controls.Add(this.txtCustomerName);
            this.Controls.Add(this.lblCustomerName);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Movie Ticket Calculator";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblCustomerName;
        private System.Windows.Forms.TextBox txtCustomerName;
        private System.Windows.Forms.Label lblMovieTitle;
        private System.Windows.Forms.TextBox txtMovieTitle;
        private System.Windows.Forms.Label lblTicketPrice;
        private System.Windows.Forms.TextBox txtTicketPrice;
        private System.Windows.Forms.Label lblNumberOfTickets;
        private System.Windows.Forms.TextBox txtNumberOfTickets;
        private System.Windows.Forms.Button btnCalculateTotal;
        private System.Windows.Forms.Label lblReceipt;
        private System.Windows.Forms.TextBox txtReceipt;
    }
}
