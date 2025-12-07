using System;
using System.Collections.Generic;
using System.Windows.Forms;
using RestaurantManagementSystem.Data;
using RestaurantManagementSystem.Models;

namespace RestaurantManagementSystem
{
    public partial class TablesControl : UserControl
    {
        private readonly RestaurantTableRepository _repo;

        public TablesControl()
        {
            InitializeComponent();
            _repo = new RestaurantTableRepository();
        }

        // runs when control is loaded (designer wires TablesControl_Load)
        private void TablesControl_Load(object sender, EventArgs e)
        {
            LoadTables();
        }

        // ===== Load all tables into DataGridView =====
        private void LoadTables()
        {
            List<RestaurantTable> tables = _repo.GetAll();
            dgvTables.DataSource = tables;

            // hide Id from user
            if (dgvTables.Columns["Id"] != null)
                dgvTables.Columns["Id"].Visible = false;

            // styling
            dgvTables.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTables.ReadOnly = true;
            dgvTables.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTables.MultiSelect = false;
        }

        // ===== ADD =====
        private void btnAdd_Click(object sender, EventArgs e)
        {
            var table = new RestaurantTable();

            if (!ShowTableDialog(table, isNew: true))
                return;

            _repo.Add(table);
            LoadTables();
        }

        // ===== EDIT =====
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvTables.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a table from the list to edit.",
                    "Edit table", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var table = (RestaurantTable)dgvTables.SelectedRows[0].DataBoundItem;

            if (!ShowTableDialog(table, isNew: false))
                return;

            _repo.Update(table);
            LoadTables();
        }

        // ===== DELETE =====
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvTables.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a table from the list to delete.",
                    "Delete table", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var table = (RestaurantTable)dgvTables.SelectedRows[0].DataBoundItem;

            var result = MessageBox.Show(
                $"Delete table {table.TableNumber}?",
                "Confirm delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                _repo.Delete(table.Id);
                LoadTables();
            }
        }

        // ===== Simple input dialog for add/edit =====
        private bool ShowTableDialog(RestaurantTable table, bool isNew)
        {
            string num = Microsoft.VisualBasic.Interaction.InputBox(
                "Table Number:", "Table", table.TableNumber ?? "");

            if (string.IsNullOrWhiteSpace(num))
                return false;

            // check duplicate number
            if (_repo.TableNumberExists(num.Trim(), isNew ? (int?)null : table.Id))
            {
                MessageBox.Show(
                    "There is already a table with this number.\nPlease choose another table number.",
                    "Duplicate table number",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            string capText = Microsoft.VisualBasic.Interaction.InputBox(
                "Capacity (number of seats):", "Table",
                table.Capacity > 0 ? table.Capacity.ToString() : "4");

            if (!int.TryParse(capText, out int cap) || cap <= 0)
            {
                MessageBox.Show("Capacity must be a positive number.");
                return false;
            }

            string status = Microsoft.VisualBasic.Interaction.InputBox(
                "Status (Free / Occupied / Reserved):", "Table",
                string.IsNullOrEmpty(table.Status) ? "Free" : table.Status);

            if (string.IsNullOrWhiteSpace(status))
                status = "Free";

            table.TableNumber = num.Trim();
            table.Capacity = cap;
            table.Status = status.Trim();

            return true;
        }
    }
}
