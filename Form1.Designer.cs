namespace Lab06_24_59783_3_i
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            vehicleBindingSource = new System.Windows.Forms.BindingSource(components);
            dgvVehicles = new System.Windows.Forms.DataGridView();
            lblRegNo = new System.Windows.Forms.Label();
            lblModel = new System.Windows.Forms.Label();
            lblRate = new System.Windows.Forms.Label();
            lblType = new System.Windows.Forms.Label();
            lblSeats = new System.Windows.Forms.Label();
            lblCC = new System.Windows.Forms.Label();
            lblDays = new System.Windows.Forms.Label();
            lblSearch = new System.Windows.Forms.Label();
            lblAvailable = new System.Windows.Forms.Label();
            lblQuote = new System.Windows.Forms.Label();
            txtRegNo = new System.Windows.Forms.TextBox();
            txtModel = new System.Windows.Forms.TextBox();
            txtSearch = new System.Windows.Forms.TextBox();
            nudRate = new System.Windows.Forms.NumericUpDown();
            nudSeats = new System.Windows.Forms.NumericUpDown();
            nudCC = new System.Windows.Forms.NumericUpDown();
            nudDays = new System.Windows.Forms.NumericUpDown();
            rdoCar = new System.Windows.Forms.RadioButton();
            rdoBike = new System.Windows.Forms.RadioButton();
            chkAvailable = new System.Windows.Forms.CheckBox();
            btnAdd = new System.Windows.Forms.Button();
            btnUpdate = new System.Windows.Forms.Button();
            btnDelete = new System.Windows.Forms.Button();
            btnClear = new System.Windows.Forms.Button();
            btnQuote = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)vehicleBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvVehicles).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudRate).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudSeats).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCC).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudDays).BeginInit();
            SuspendLayout();

            // labels
            lblRegNo.AutoSize = true; lblRegNo.Location = new System.Drawing.Point(20, 20); lblRegNo.Name = "lblRegNo"; lblRegNo.Text = "Reg No";
            lblModel.AutoSize = true; lblModel.Location = new System.Drawing.Point(20, 55); lblModel.Name = "lblModel"; lblModel.Text = "Model";
            lblRate.AutoSize = true; lblRate.Location = new System.Drawing.Point(20, 90); lblRate.Name = "lblRate"; lblRate.Text = "Daily rate (Tk)";
            lblType.AutoSize = true; lblType.Location = new System.Drawing.Point(20, 125); lblType.Name = "lblType"; lblType.Text = "Type";
            lblSeats.AutoSize = true; lblSeats.Location = new System.Drawing.Point(20, 160); lblSeats.Name = "lblSeats"; lblSeats.Text = "Seats";
            lblCC.AutoSize = true; lblCC.Location = new System.Drawing.Point(20, 195); lblCC.Name = "lblCC"; lblCC.Text = "Engine CC";
            lblDays.AutoSize = true; lblDays.Location = new System.Drawing.Point(20, 335); lblDays.Name = "lblDays"; lblDays.Text = "Rent for (days)";
            lblSearch.AutoSize = true; lblSearch.Location = new System.Drawing.Point(430, 20); lblSearch.Name = "lblSearch"; lblSearch.Text = "Search";
            lblAvailable.AutoSize = true; lblAvailable.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblAvailable.Location = new System.Drawing.Point(430, 490); lblAvailable.Name = "lblAvailable"; lblAvailable.Text = "Available:";
            lblQuote.AutoSize = true; lblQuote.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblQuote.Location = new System.Drawing.Point(20, 375); lblQuote.Name = "lblQuote"; lblQuote.Text = "";

            // text boxes
            txtRegNo.Location = new System.Drawing.Point(130, 17); txtRegNo.Name = "txtRegNo"; txtRegNo.Size = new System.Drawing.Size(250, 27);
            txtModel.Location = new System.Drawing.Point(130, 52); txtModel.Name = "txtModel"; txtModel.Size = new System.Drawing.Size(250, 27);
            txtSearch.Location = new System.Drawing.Point(500, 17); txtSearch.Name = "txtSearch"; txtSearch.Size = new System.Drawing.Size(300, 27);
            txtSearch.TextChanged += txtSearch_TextChanged;

            // numeric up-downs (the CLASSES validate, so the limits here are wide)
            nudRate.DecimalPlaces = 2; nudRate.Maximum = 1000000; nudRate.Location = new System.Drawing.Point(130, 87); nudRate.Name = "nudRate"; nudRate.Size = new System.Drawing.Size(150, 27);
            nudSeats.Maximum = 100; nudSeats.Value = 4; nudSeats.Location = new System.Drawing.Point(130, 157); nudSeats.Name = "nudSeats"; nudSeats.Size = new System.Drawing.Size(150, 27);
            nudCC.Maximum = 10000; nudCC.Increment = 10; nudCC.Value = 150; nudCC.Location = new System.Drawing.Point(130, 192); nudCC.Name = "nudCC"; nudCC.Size = new System.Drawing.Size(150, 27);
            nudDays.Minimum = 1; nudDays.Maximum = 365; nudDays.Value = 1; nudDays.Location = new System.Drawing.Point(130, 332); nudDays.Name = "nudDays"; nudDays.Size = new System.Drawing.Size(80, 27);

            // radio buttons + checkbox
            rdoCar.AutoSize = true; rdoCar.Checked = true; rdoCar.Location = new System.Drawing.Point(130, 123); rdoCar.Name = "rdoCar"; rdoCar.Text = "Car";
            rdoCar.CheckedChanged += rdoCar_CheckedChanged;
            rdoBike.AutoSize = true; rdoBike.Location = new System.Drawing.Point(210, 123); rdoBike.Name = "rdoBike"; rdoBike.Text = "Bike";
            chkAvailable.AutoSize = true; chkAvailable.Checked = true; chkAvailable.CheckState = System.Windows.Forms.CheckState.Checked;
            chkAvailable.Location = new System.Drawing.Point(130, 230); chkAvailable.Name = "chkAvailable"; chkAvailable.Text = "Available";

            // buttons
            btnAdd.Location = new System.Drawing.Point(20, 275); btnAdd.Name = "btnAdd"; btnAdd.Size = new System.Drawing.Size(85, 35); btnAdd.Text = "Add"; btnAdd.Click += btnAdd_Click;
            btnUpdate.Location = new System.Drawing.Point(110, 275); btnUpdate.Name = "btnUpdate"; btnUpdate.Size = new System.Drawing.Size(85, 35); btnUpdate.Text = "Update"; btnUpdate.Click += btnUpdate_Click;
            btnDelete.Location = new System.Drawing.Point(200, 275); btnDelete.Name = "btnDelete"; btnDelete.Size = new System.Drawing.Size(85, 35); btnDelete.Text = "Delete"; btnDelete.Click += btnDelete_Click;
            btnClear.Location = new System.Drawing.Point(290, 275); btnClear.Name = "btnClear"; btnClear.Size = new System.Drawing.Size(85, 35); btnClear.Text = "Clear"; btnClear.Click += btnClear_Click;
            btnQuote.Location = new System.Drawing.Point(230, 328); btnQuote.Name = "btnQuote"; btnQuote.Size = new System.Drawing.Size(100, 35); btnQuote.Text = "Quote"; btnQuote.Click += btnQuote_Click;

            // grid (properties from section 6.3)
            dgvVehicles.Location = new System.Drawing.Point(430, 55); dgvVehicles.Name = "dgvVehicles"; dgvVehicles.Size = new System.Drawing.Size(640, 420);
            dgvVehicles.ReadOnly = true;
            dgvVehicles.AllowUserToAddRows = false;
            dgvVehicles.AllowUserToDeleteRows = false;
            dgvVehicles.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvVehicles.MultiSelect = false;
            dgvVehicles.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvVehicles.RowHeadersVisible = false;
            dgvVehicles.CellClick += dgvVehicles_CellClick;

            // form
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1090, 540);
            Controls.AddRange(new System.Windows.Forms.Control[] {
                lblRegNo, lblModel, lblRate, lblType, lblSeats, lblCC, lblDays, lblSearch, lblAvailable, lblQuote,
                txtRegNo, txtModel, txtSearch, nudRate, nudSeats, nudCC, nudDays,
                rdoCar, rdoBike, chkAvailable, btnAdd, btnUpdate, btnDelete, btnClear, btnQuote, dgvVehicles });
            Name = "Form1";
            Text = "Vehicle Rental Fleet Manager";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Load += Form1_Load;

            ((System.ComponentModel.ISupportInitialize)vehicleBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvVehicles).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudRate).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudSeats).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCC).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudDays).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.BindingSource vehicleBindingSource;
        private System.Windows.Forms.DataGridView dgvVehicles;
        private System.Windows.Forms.Label lblRegNo, lblModel, lblRate, lblType, lblSeats, lblCC, lblDays, lblSearch, lblAvailable, lblQuote;
        private System.Windows.Forms.TextBox txtRegNo, txtModel, txtSearch;
        private System.Windows.Forms.NumericUpDown nudRate, nudSeats, nudCC, nudDays;
        private System.Windows.Forms.RadioButton rdoCar, rdoBike;
        private System.Windows.Forms.CheckBox chkAvailable;
        private System.Windows.Forms.Button btnAdd, btnUpdate, btnDelete, btnClear, btnQuote;
    }
}
