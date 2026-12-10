using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading.Tasks;
using System.Windows.Forms;
using Farsight.Services;

namespace Farsight
{
    public partial class AdminBranchesView : UserControl
    {
        private readonly DashboardService _dashboardController;
        private readonly UsersService _usersController;
        private readonly BranchesService _branchesService = new BranchesService();

        private List<BranchItem> _allBranches = new List<BranchItem>();
        private List<EmployeeItem> _allEmployees = new List<EmployeeItem>();
        private List<BranchListRow> _visibleBranchRows = new List<BranchListRow>();
        private List<BranchTeamRow> _currentTeamRows = new List<BranchTeamRow>();
        private int? _selectedBranchId;
        private bool _suppressSelection = false;
        private bool _searchPlaceholderActive = true;

        private const string SearchPlaceholder = "Search branches";

        public AdminBranchesView()
        {
            InitializeComponent();
        }

        public AdminBranchesView(DashboardService dashboardController, UsersService usersController) : this()
        {
            _dashboardController = dashboardController;
            _usersController = usersController;

            _cboStatusFilter.SelectedIndex = 0;
            Theme.ApplyPrimaryButton(_btnAddBranch);
            Theme.ApplySecondaryButton(_btnRefresh);
            Theme.ApplyBlueButton(_btnEditBranch);
            Theme.ApplyDangerButton(_btnToggleStatus);
            _btnDeleteBranch.Visible = false;
            Theme.ApplyPrimaryButton(_btnAssignEmployee);
            Theme.ApplySecondaryButton(_btnRemoveEmployee);
            _btnRemoveEmployee.ForeColor = Theme.NegativeRed;

            Theme.ApplyGridTheme(_gridBranches);
            Theme.ApplyGridTheme(_gridTeam);
            _gridBranches.ShowCellToolTips = true;
            _gridTeam.ShowCellToolTips = true;
            _gridTeam.RowTemplate.Height = 36;

            WireSearchPlaceholder();

            _cboStatusFilter.SelectedIndexChanged += (s, e) => RenderBranchTable();
            _btnAddBranch.Click += (s, e) => AddBranchModal();
            _btnRefresh.Click += async (s, e) => await LoadDataAsync();

            _gridBranches.SelectionChanged += (s, e) => OnBranchRowSelected();
            _gridBranches.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0) EditSelectedBranchModal();
            };
            _gridBranches.CellToolTipTextNeeded += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
                {
                    var val = _gridBranches.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
                    e.ToolTipText = val != null ? val.ToString() : string.Empty;
                }
            };

            _gridTeam.CellPainting += PaintTeamCell;
            _gridTeam.CellToolTipTextNeeded += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
                {
                    var val = _gridTeam.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
                    e.ToolTipText = val != null ? val.ToString() : string.Empty;
                }
            };

            _btnEditBranch.Click += (s, e) => EditSelectedBranchModal();
            _btnToggleStatus.Click += async (s, e) => await ToggleSelectedBranchStatusAsync();
            _btnDeleteBranch.Click += async (s, e) => await DeleteSelectedBranchAsync();
            _btnAssignEmployee.Click += (s, e) => AssignEmployeeModal();
            _btnRemoveEmployee.Click += async (s, e) => await UnassignSelectedEmployeeAsync();
        }

        private void WireSearchPlaceholder()
        {
            _searchPlaceholderActive = true;
            _txtSearch.Text = SearchPlaceholder;
            _txtSearch.ForeColor = Color.FromArgb(148, 163, 184);

            _txtSearch.Enter += (s, e) =>
            {
                if (_searchPlaceholderActive)
                {
                    _searchPlaceholderActive = false;
                    _txtSearch.Text = string.Empty;
                    _txtSearch.ForeColor = Theme.BodyText;
                }
            };
            _txtSearch.Leave += (s, e) =>
            {
                if (string.IsNullOrEmpty(_txtSearch.Text))
                {
                    _searchPlaceholderActive = true;
                    _txtSearch.Text = SearchPlaceholder;
                    _txtSearch.ForeColor = Color.FromArgb(148, 163, 184);
                }
            };
            _txtSearch.TextChanged += (s, e) =>
            {
                if (!_searchPlaceholderActive) RenderBranchTable();
            };
        }

        private void ShowToast(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                _lblToast.Visible = false;
                return;
            }
            _lblToast.Text = message;
            _lblToast.Visible = true;
        }

        public async Task LoadDataAsync()
        {
            _lblLoading.Visible = true;
            try
            {
                var data = await _dashboardController.GetBranchesOverviewAsync();
                _allBranches = data.Branches ?? new List<BranchItem>();
                _allEmployees = data.Employees ?? new List<EmployeeItem>();

                RenderKpis();
                RenderBranchTable();
            }
            finally
            {
                if (!this.IsDisposed) _lblLoading.Visible = false;
            }
        }

        private void RenderKpis()
        {
            var kpi = _dashboardController.ComputeBranchKpis(_allBranches, _allEmployees);
            _lblKpiActiveVal.Text = kpi.ActiveBranchesValue;
            _lblKpiActiveSub.Text = kpi.ActiveBranchesSub;
            _lblKpiTeamVal.Text = kpi.AssignedTeamValue;
            _lblKpiTeamSub.Text = kpi.AssignedTeamSub;
            _lblKpiTopVal.Text = kpi.TopBranchName;
            _lblKpiTopSub.Text = kpi.TopBranchSub;
        }

        private void RenderBranchTable()
        {
            string statusFilter = _cboStatusFilter.SelectedItem?.ToString() ?? "All";
            string searchQuery = _searchPlaceholderActive ? string.Empty : _txtSearch.Text;
            _visibleBranchRows = _dashboardController.BuildFilteredBranchRows(_allBranches, searchQuery, statusFilter);

            _suppressSelection = true;
            try
            {
                _gridBranches.DataSource = null;
                if (_visibleBranchRows.Count == 0)
                {
                    _lblEmptyBranches.Visible = true;
                    _lblEmptyBranches.BringToFront();
                    _selectedBranchId = null;
                    RenderDetailPane();
                    return;
                }

                _lblEmptyBranches.Visible = false;
                _gridBranches.DataSource = _visibleBranchRows;
                ConfigureBranchGridColumns();

                int targetIdx = 0;
                if (_selectedBranchId.HasValue)
                {
                    for (int i = 0; i < _visibleBranchRows.Count; i++)
                    {
                        if (_visibleBranchRows[i].BranchId == _selectedBranchId.Value)
                        {
                            targetIdx = i;
                            break;
                        }
                    }
                }

                _selectedBranchId = _visibleBranchRows[targetIdx].BranchId;
                _gridBranches.ClearSelection();
                if (targetIdx < _gridBranches.Rows.Count)
                {
                    _gridBranches.Rows[targetIdx].Selected = true;
                }
            }
            finally
            {
                _suppressSelection = false;
            }

            RenderDetailPane();
        }

        private void ConfigureBranchGridColumns()
        {
            if (_gridBranches.Columns["BranchId"] != null) _gridBranches.Columns["BranchId"].Visible = false;
            if (_gridBranches.Columns["Code"] != null) _gridBranches.Columns["Code"].Visible = false;

            if (_gridBranches.Columns["BranchName"] != null)
            {
                _gridBranches.Columns["BranchName"].HeaderText = "Branch";
                _gridBranches.Columns["BranchName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                _gridBranches.Columns["BranchName"].FillWeight = 28;
                _gridBranches.Columns["BranchName"].MinimumWidth = 140;
            }
            if (_gridBranches.Columns["Manager"] != null)
            {
                _gridBranches.Columns["Manager"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                _gridBranches.Columns["Manager"].FillWeight = 24;
                _gridBranches.Columns["Manager"].MinimumWidth = 120;
            }
            if (_gridBranches.Columns["Location"] != null)
            {
                _gridBranches.Columns["Location"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                _gridBranches.Columns["Location"].FillWeight = 24;
                _gridBranches.Columns["Location"].MinimumWidth = 110;
            }
            if (_gridBranches.Columns["Team"] != null)
            {
                _gridBranches.Columns["Team"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                _gridBranches.Columns["Team"].FillWeight = 10;
                _gridBranches.Columns["Team"].MinimumWidth = 54;
            }
            if (_gridBranches.Columns["Status"] != null)
            {
                _gridBranches.Columns["Status"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                _gridBranches.Columns["Status"].FillWeight = 14;
                _gridBranches.Columns["Status"].MinimumWidth = 74;
            }
        }

        private void OnBranchRowSelected()
        {
            if (_suppressSelection) return;
            if (_gridBranches.SelectedRows.Count == 0) return;

            int idx = _gridBranches.SelectedRows[0].Index;
            if (idx >= 0 && idx < _visibleBranchRows.Count)
            {
                _selectedBranchId = _visibleBranchRows[idx].BranchId;
                RenderDetailPane();
            }
        }

        private BranchItem GetSelectedBranch()
        {
            if (!_selectedBranchId.HasValue) return null;
            foreach (var b in _allBranches)
            {
                if (b.BranchId == _selectedBranchId.Value) return b;
            }
            return null;
        }

        private void RenderDetailPane()
        {
            var branch = GetSelectedBranch();
            bool hasSelection = branch != null;

            _btnEditBranch.Enabled = hasSelection;
            _btnToggleStatus.Enabled = hasSelection;
            _btnDeleteBranch.Enabled = hasSelection;
            _btnAssignEmployee.Enabled = hasSelection;
            _btnRemoveEmployee.Enabled = hasSelection;

            if (!hasSelection)
            {
                _lblDetCode.Text = "—";
                _lblDetStatus.Text = "No Selection";
                _lblDetStatus.BackColor = Color.FromArgb(241, 245, 249);
                _lblDetStatus.ForeColor = Theme.MutedText;
                _lblDetName.Text = "Select a branch";
                _lblDetLocation.Text = "Click a branch on the left to view details and assign staff.";
                _lblDetSales.Text = "₱0.00";
                _lblDetOrders.Text = "0";
                _lblDetManager.Text = "Manager: —";
                _lblDetPhone.Text = "Contact: —";
                _gridTeam.DataSource = null;
                _lblEmptyTeam.Visible = true;
                _lblEmptyTeam.BringToFront();
                return;
            }

            _lblDetCode.Text = branch.BranchCode ?? "—";
            _lblDetName.Text = branch.BranchName ?? "Unnamed Branch";
            string locLine = string.IsNullOrWhiteSpace(branch.Location) ? "No address set" : branch.Location;
            if (!string.IsNullOrWhiteSpace(branch.City)) locLine += $", {branch.City}";
            _lblDetLocation.Text = locLine;

            _lblDetSales.Text = $"₱{branch.TodaySales:#,##0.00}";
            _lblDetOrders.Text = branch.TodayOrders.ToString("#,##0");
            _lblDetManager.Text = "Manager: " + (string.IsNullOrWhiteSpace(branch.ManagerName) ? "Unassigned" : branch.ManagerName);
            _lblDetPhone.Text = "Contact: " + (string.IsNullOrWhiteSpace(branch.ContactNumber) ? "—" : branch.ContactNumber);

            if (branch.Active)
            {
                _lblDetStatus.Text = "Active";
                _lblDetStatus.BackColor = Color.FromArgb(220, 252, 231);
                _lblDetStatus.ForeColor = Theme.PositiveGreen;
                _btnToggleStatus.Text = "Archive Branch";
                Theme.ApplyDangerButton(_btnToggleStatus);
            }
            else
            {
                _lblDetStatus.Text = "Archived";
                _lblDetStatus.BackColor = Color.FromArgb(254, 226, 226);
                _lblDetStatus.ForeColor = Theme.NegativeRed;
                _btnToggleStatus.Text = "Restore Branch";
                Theme.ApplySuccessButton(_btnToggleStatus);
            }

            _currentTeamRows = _dashboardController.GetBranchTeamRows(_allEmployees, branch.BranchId);
            _gridTeam.DataSource = null;
            if (_currentTeamRows.Count == 0)
            {
                _lblEmptyTeam.Visible = true;
                _lblEmptyTeam.BringToFront();
                _btnRemoveEmployee.Enabled = false;
            }
            else
            {
                _lblEmptyTeam.Visible = false;
                _gridTeam.DataSource = _currentTeamRows;
                ConfigureTeamGridColumns();
                _btnRemoveEmployee.Enabled = true;
            }
        }

        private void ConfigureTeamGridColumns()
        {
            if (_gridTeam.Columns["UserId"] != null) _gridTeam.Columns["UserId"].Visible = false;

            if (_gridTeam.Columns["FullName"] != null)
            {
                _gridTeam.Columns["FullName"].HeaderText = "Employee";
                _gridTeam.Columns["FullName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                _gridTeam.Columns["FullName"].FillWeight = 56;
                _gridTeam.Columns["FullName"].MinimumWidth = 150;
            }
            if (_gridTeam.Columns["Role"] != null)
            {
                _gridTeam.Columns["Role"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                _gridTeam.Columns["Role"].FillWeight = 24;
                _gridTeam.Columns["Role"].MinimumWidth = 80;
            }
            if (_gridTeam.Columns["Status"] != null)
            {
                _gridTeam.Columns["Status"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                _gridTeam.Columns["Status"].FillWeight = 20;
                _gridTeam.Columns["Status"].MinimumWidth = 68;
            }
        }

        private void PaintTeamCell(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            string colName = _gridTeam.Columns[e.ColumnIndex].Name;
            if (colName != "FullName" && colName != "Role") return;

            var row = e.RowIndex < _currentTeamRows.Count ? _currentTeamRows[e.RowIndex] : null;
            if (row == null) return;

            e.PaintBackground(e.CellBounds, true);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            bool isManager = string.Equals(row.Role, "Manager", StringComparison.OrdinalIgnoreCase);

            if (colName == "FullName")
            {
                int circleSize = 22;
                int cx = e.CellBounds.Left + 8;
                int cy = e.CellBounds.Top + (e.CellBounds.Height - circleSize) / 2;
                using (var avatarBrush = new SolidBrush(isManager ? Color.FromArgb(37, 99, 235) : Color.FromArgb(71, 85, 105)))
                {
                    g.FillEllipse(avatarBrush, cx, cy, circleSize, circleSize);
                }
                string initials = BranchesService.GetInitials(row.FullName);
                using (var initFont = new Font("Segoe UI", 7.25f, FontStyle.Bold))
                using (var whiteBrush = new SolidBrush(Color.White))
                using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                {
                    g.DrawString(initials, initFont, whiteBrush, new RectangleF(cx, cy, circleSize, circleSize), sf);
                }

                var textRect = new Rectangle(cx + circleSize + 8, e.CellBounds.Top, Math.Max(40, e.CellBounds.Width - circleSize - 20), e.CellBounds.Height);
                TextRenderer.DrawText(g, row.FullName ?? string.Empty, e.CellStyle.Font, textRect, Theme.BodyText, TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
                e.Handled = true;
            }
            else if (colName == "Role")
            {
                Color pillBg = isManager ? Color.FromArgb(219, 234, 254) : Color.FromArgb(241, 245, 249);
                Color pillFg = isManager ? Color.FromArgb(37, 99, 235) : Color.FromArgb(71, 85, 105);
                int pillH = 20;
                int pillW = Math.Min(e.CellBounds.Width - 12, 68);
                int px = e.CellBounds.Left + 6;
                int py = e.CellBounds.Top + (e.CellBounds.Height - pillH) / 2;

                using (var bgBrush = new SolidBrush(pillBg))
                {
                    g.FillRectangle(bgBrush, px, py, pillW, pillH);
                }
                using (var roleFont = new Font("Segoe UI", 7.75f, FontStyle.Bold))
                {
                    TextRenderer.DrawText(g, row.Role ?? string.Empty, roleFont, new Rectangle(px, py, pillW, pillH), pillFg, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
                }
                e.Handled = true;
            }
        }

        private void AddBranchModal()
        {
            using (var modal = new BranchEditorDialog(_branchesService, null, _allBranches, _allEmployees))
            {
                if (modal.ShowDialog(this) == DialogResult.OK)
                {
                    ShowToast("Branch created successfully.");
                    _ = LoadDataAsync();
                }
            }
        }

        private void EditSelectedBranchModal()
        {
            var branch = GetSelectedBranch();
            if (branch == null) return;

            using (var modal = new BranchEditorDialog(_branchesService, branch, _allBranches, _allEmployees))
            {
                if (modal.ShowDialog(this) == DialogResult.OK)
                {
                    ShowToast($"Updated '{branch.BranchName}'.");
                    _ = LoadDataAsync();
                }
            }
        }

        private async Task ToggleSelectedBranchStatusAsync()
        {
            var branch = GetSelectedBranch();
            if (branch == null) return;

            string action = branch.Active ? "archive" : "restore";
            if (MessageBox.Show($"Are you sure you want to {action} '{branch.BranchName}'?",
                "Confirm Archive", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            var res = await _dashboardController.ToggleBranchStatusAsync(branch.BranchId);
            if (!res.Success)
            {
                MessageBox.Show(res.FormError ?? "Could not update branch status.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            await LoadDataAsync();
        }

        private async Task DeleteSelectedBranchAsync()
        {
            var branch = GetSelectedBranch();
            if (branch == null) return;

            if (MessageBox.Show($"Delete branch '{branch.BranchName}'?\n\nAssigned employees will be unassigned (their accounts remain active).",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            var res = await _dashboardController.DeleteBranchAsync(branch.BranchId);
            if (!res.Success)
            {
                MessageBox.Show(res.FormError ?? "Could not delete branch.", "Cannot Delete Branch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _selectedBranchId = null;
            await LoadDataAsync();
        }

        private void AssignEmployeeModal()
        {
            var branch = GetSelectedBranch();
            if (branch == null) return;

            using (var modal = new AssignEmployeeDialog(_branchesService, branch, _allEmployees))
            {
                if (modal.ShowDialog(this) == DialogResult.OK)
                {
                    ShowToast(modal.AssignedMessage ?? $"{modal.AssignedCount} employees assigned to {branch.BranchName}");
                    _ = LoadDataAsync();
                }
            }
        }

        private async Task UnassignSelectedEmployeeAsync()
        {
            var branch = GetSelectedBranch();
            if (branch == null || _gridTeam.SelectedRows.Count == 0) return;

            int idx = _gridTeam.SelectedRows[0].Index;
            if (idx < 0 || idx >= _currentTeamRows.Count) return;

            var emp = _currentTeamRows[idx];
            if (MessageBox.Show($"Remove {emp.FullName} ({emp.Role}) from '{branch.BranchName}'?\n\nTheir user account will remain active and become unassigned.",
                "Remove From Branch", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            var res = await _dashboardController.UnassignEmployeeFromBranchAsync(branch.BranchId, emp.UserId);
            if (!res.Success)
            {
                MessageBox.Show(res.FormError ?? "Could not unassign employee.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ShowToast($"Removed {emp.FullName} from {branch.BranchName}.");
            await LoadDataAsync();
        }
    }
}
