using System;
using System.Management;
using System.Net;
using System.Net.Sockets;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ScottishGlen
{
    public partial class Form1 : Form
    {
        private AssetHelper assetHelper = new AssetHelper();
        private string systemName, model, manufacturer, systemType, ipAddress;

        public Form1()
        {
            InitializeComponent();
            LoadEmployees();
            GatherSystemInfo();
            LoadAssets();
        }

        private void LoadEmployees()
        {
            try
            {
                List<Employee> employees = EmployeeDatabase.GetAllEmployees();
                cmbEmployee.DataSource = employees;
                cmbEmployee.DisplayMember = "FullName";
                cmbEmployee.ValueMember = "EmployeeID";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load Employees: " + ex.Message);
            }
        }

        private void GatherSystemInfo()
        {
            systemName = Environment.MachineName;
            systemType = GetSystemType();
            (manufacturer, model) = GetManufacturerAndModel();
            ipAddress = GetLocalIPAddress();

            txtSystemName.Text = systemName;
            txtManufacturer.Text = manufacturer;
            txtModel.Text = model;
            txtSystemType.Text = systemType;
            txtIP.Text = ipAddress;
        }

        private void txtNotes_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private string GetSystemType()
        {
            var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_ComputerSystem");
            foreach (ManagementObject mo in searcher.Get())
                return mo["SystemType"].ToString();
            return "";
        }

        private (string, string) GetManufacturerAndModel()
        {
            var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_ComputerSystem");
            foreach (ManagementObject mo in searcher.Get())
                return (mo["Manufacturer"].ToString(), mo["Model"].ToString());
            return ("", "");
        }

        private string GetLocalIPAddress()
        {
            foreach (var ip in Dns.GetHostEntry(Dns.GetHostName()).AddressList)
                if (ip.AddressFamily == AddressFamily.InterNetwork)
                    return ip.ToString();
            return "Unknown";
        }

        private void btnAddAsset_Click(object sender, EventArgs e)
        {
            Asset asset = new Asset
            {
                Name = systemName,
                Model = model,
                Manufacturer = manufacturer,
                Type = systemType,
                IPAddress = ipAddress,
                PurchaseDate = DateTime.Now,
                Notes = txtNotes.Text,
                EmployeeID = Convert.ToInt32(cmbEmployee.SelectedValue)
            };

            if (assetHelper.AddAsset(asset))
                MessageBox.Show("Asset added!");
            else
                MessageBox.Show("Asset did not add.");
        }
        private void LoadAssets()
        {
            try
            {
                var assets = assetHelper.GetAllAssets(); 
                dataGridViewAssets.DataSource = assets;
                HighlightVulnerableAssets();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load: " + ex.Message);
            }
        }
        private void btnDeleteAsset_Click(object sender, EventArgs e)
        {
            if (dataGridViewAssets.SelectedRows.Count > 0)
            {
                int assetID = Convert.ToInt32(dataGridViewAssets.SelectedRows[0].Cells["AssetID"].Value);
                if (assetHelper.DeleteAsset(assetID))
                {
                    MessageBox.Show("Asset deleted!");
                    LoadAssets(); 
                }
                else
                {
                    MessageBox.Show("Failed to delete asset.");
                }
            }
            else
            {
                MessageBox.Show("Select an asset to delete.");
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {

        }

        private void btnRefreshAssets_Click(object sender, EventArgs e)
        {
            LoadAssets();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string search = txtSearch.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(search))
            {
                LoadAssets();
                return;
            }

            var assets = assetHelper.GetAllAssets();

            var filteredAssets = assets.FindAll(a =>
                a.Name.ToLower().Contains(search) ||
                (a.Notes != null && a.Notes.ToLower().Contains(search)) ||
                a.IPAddress.ToLower().Contains(search)
            );

            dataGridViewAssets.DataSource = filteredAssets;
        }
        private void btnCheckVulnerabilities_Click(object sender, EventArgs e)
        {
            // Use already collected system info
            string detectedSystemType = txtSystemType.Text;

            // Simulated vulnerability check
            if (detectedSystemType.ToLower().Contains("x64"))
            {
                MessageBox.Show(
                    "⚠ HIGH SEVERITY VULNERABILITY DETECTED\n\n" +
                    "System Type: x64-based PC\n" +
                    "Severity: Critically High\n" +
                    "Description: Known vulnerability affecting x64 systems.\n" +
                    "Reference: CVE-2025-ABERTAY-FAKE\n\n" +
                    "Action Required: IT department should review this system.",
                    "Vulnerability Found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
            else
            {
                MessageBox.Show(
                    "No high or critical vulnerabilities were found.",
                    "Vulnerability Check",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }
        private void HighlightVulnerableAssets()
        {
            foreach (DataGridViewRow row in dataGridViewAssets.Rows)
            {
                if (row.Cells["Type"].Value != null)
                {
                    string systemType = row.Cells["Type"].Value.ToString().ToLower();

                    if (systemType.Contains("x64"))
                    {
                        // High severity 
                        row.DefaultCellStyle.BackColor = System.Drawing.Color.LightCoral;
                        row.DefaultCellStyle.ForeColor = System.Drawing.Color.White;
                    }
                    else
                    {
                        // Non-vulnerable
                        row.DefaultCellStyle.BackColor = System.Drawing.Color.White;
                        row.DefaultCellStyle.ForeColor = System.Drawing.Color.Black;
                    }
                }
            }
        }


    }
}

//