using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace Lab06_24_59783_3_i
{
    public partial class Form1 : Form
    {
        private Fleet fleet = new Fleet();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // starting data: 7 vehicles, 5 available
            fleet.Add(new Car("DHA-1001", "Toyota Axio", 3500, 4));
            fleet.Add(new Car("DHA-1002", "Toyota Noah", 5000, 7));
            fleet.Add(new Car("DHA-1003", "Honda Civic", 4500, 4, false));
            fleet.Add(new Car("DHA-1004", "Toyota Hiace", 6500, 12));
            fleet.Add(new Bike("BKE-2001", "Yamaha R15", 1200, 155));
            fleet.Add(new Bike("BKE-2002", "Honda CBR", 1500, 150, false));
            fleet.Add(new Bike("BKE-2003", "Suzuki Gixxer", 1000, 155));

            dgvVehicles.DataSource = vehicleBindingSource;
            RefreshView();

            dgvVehicles.Columns["RegNo"].HeaderText = "Reg No";
            dgvVehicles.Columns["DailyRate"].HeaderText = "Daily rate";
            dgvVehicles.Columns["IsAvailable"].HeaderText = "Available";
            dgvVehicles.Columns["DailyRate"].DefaultCellStyle.Format = "N2";

            rdoCar.Checked = true;
            rdoCar_CheckedChanged(null, EventArgs.Empty);
        }

        // ---------- helpers (no business rules here) ----------

        private Vehicle ReadVehicle()
        {
            if (rdoCar.Checked)
                return new Car(txtRegNo.Text, txtModel.Text, nudRate.Value, (int)nudSeats.Value, chkAvailable.Checked);
            return new Bike(txtRegNo.Text, txtModel.Text, nudRate.Value, (int)nudCC.Value, chkAvailable.Checked);
        }

        private void RefreshView()
        {
            string key = txtSearch.Text.Trim();
            if (key == "")
                vehicleBindingSource.DataSource = fleet.Items;
            else
                vehicleBindingSource.DataSource = new BindingList<Vehicle>(fleet.Search(key));

            lblAvailable.Text = "Available: " + fleet.AvailableCount + " of " + fleet.Items.Count + " vehicles";
        }

        private void ClearForm()
        {
            txtRegNo.Clear();
            txtRegNo.ReadOnly = false;
            txtModel.Clear();
            nudRate.Value = 0;
            nudSeats.Value = 4;
            nudCC.Value = 150;
            chkAvailable.Checked = true;
            rdoCar.Checked = true;
            lblQuote.Text = "";
            txtRegNo.Focus();
        }

        // ---------- events ----------

        private void rdoCar_CheckedChanged(object sender, EventArgs e)
        {
            nudSeats.Enabled = rdoCar.Checked;
            nudCC.Enabled = rdoBike.Checked;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                fleet.Add(ReadVehicle());
                RefreshView();
                ClearForm();
            }
            catch (ArgumentException ex)   // thrown by a property setter
            {
                MessageBox.Show(ex.Message, "Check your input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ex)   // duplicate RegNo (Fleet)
            {
                MessageBox.Show(ex.Message, "Cannot add", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                fleet.Update(ReadVehicle());
                RefreshView();
                ClearForm();
            }
            catch (Exception ex)   // ArgumentException or InvalidOperationException
            {
                MessageBox.Show(ex.Message, "Cannot update", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtRegNo.Text.Trim() == "") return;

            if (MessageBox.Show("Delete vehicle " + txtRegNo.Text + "?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                fleet.Remove(txtRegNo.Text);
                RefreshView();
                ClearForm();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Cannot delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        // DataBoundItem = the Vehicle OBJECT behind the clicked row
        private void dgvVehicles_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            Vehicle v = (Vehicle)dgvVehicles.Rows[e.RowIndex].DataBoundItem;

            txtRegNo.Text = v.RegNo;
            txtRegNo.ReadOnly = true;   // key: do not change it
            txtModel.Text = v.Model;
            nudRate.Value = v.DailyRate;
            chkAvailable.Checked = v.IsAvailable;

            Car car = v as Car;   // 'as' gives null if v is not a Car
            if (car != null)
            {
                rdoCar.Checked = true;
                nudSeats.Value = car.Seats;
            }
            else
            {
                Bike bike = (Bike)v;
                rdoBike.Checked = true;
                nudCC.Value = bike.EngineCC;
            }
            lblQuote.Text = "";
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            RefreshView();
        }

        // POLYMORPHISM: RentFor runs Car's or Bike's version automatically
        private void btnQuote_Click(object sender, EventArgs e)
        {
            Vehicle v = fleet.Find(txtRegNo.Text);
            if (v == null)
            {
                MessageBox.Show("Select a vehicle from the grid first.", "Quote",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                int days = (int)nudDays.Value;
                lblQuote.Text = v.Type + " " + v.RegNo + " for " + days + " day(s): " + v.RentFor(days).ToString("N2") + " Tk";
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Check your input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
