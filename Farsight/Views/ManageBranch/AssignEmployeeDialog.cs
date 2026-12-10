using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading.Tasks;
using System.Windows.Forms;
using Farsight.Services;

namespace Farsight
{
    public partial class AssignEmployeeDialog : Form
    {
        private readonly BranchesService _branchesService;
        private readonly BranchItem _branch;
        private readonly List<EmployeeItem> _allEmployees;

        private readonly HashSet<int> _selectedUserIds = new HashSet<int>();
        private readonly Dictionary<int, AssignableEmployeeItem> _itemsById = new Dictionary<int, AssignableEmployeeItem>();
        private readonly Dictionary<string, Button> _chipButtons = new Dictionary<string, Button>();

        private string _activeFilter = "All";
        private bool _searchShowingPlaceholder = true;
        private bool _searchFocused = false;
        private bool _isSaving = false;

        public int AssignedCount { get; private set; }
        public string AssignedMessage { get; private set; }

        private static readonly Color ColBlue = Color.FromArgb(37, 99, 235);
        private static readonly Color ColBorder = Color.FromArgb(203, 213, 225);
        private static readonly Color ColDivider = Color.FromArgb(226, 232, 240);
        private static readonly Color ColNavy = Color.FromArgb(15, 23, 42);
        private static readonly Color ColMuted = Color.FromArgb(100, 116, 139);
        private static readonly Color ColPlaceholder = Color.FromArgb(148, 163, 184);
        private static readonly Color ColOrange = Color.FromArgb(194, 65, 12);
        private static readonly Color ColOrangeDisabled = Color.FromArgb(253, 186, 116);
        private static readonly Color ColGreen = Color.FromArgb(22, 163, 74);
        private static readonly Color ColAmber = Color.FromArgb(180, 83, 9);

        public AssignEmployeeDialog()
        {
            InitializeComponent();
        }

        public AssignEmployeeDialog(
            BranchesService branchesService,
            BranchItem branch,
            List<EmployeeItem> allEmployees) : this()
        {
            _branchesService = branchesService;
            _branch = branch;
            _allEmployees = allEmployees ?? new List<EmployeeItem>();

            ApplyScreenSizing();
            WireEvents();
            InitializeHeader();
            RenderEmployeeCards();
            UpdateSelectionSummary();
        }

        private void ApplyScreenSizing()
        {
            Rectangle wa = Screen.FromPoint(Cursor.Position).WorkingArea;
            int targetH = Math.Min(640, (int)(wa.Height * 0.90));
            this.ClientSize = new Size(560, Math.Max(480, targetH));

            this.Shown += (s, e) =>
            {
                Rectangle area = Screen.FromControl(this.Owner ?? this).WorkingArea;
                int x = Math.Max(area.Left, Math.Min(this.Left, area.Right - this.Width));
                int y = Math.Max(area.Top, Math.Min(this.Top, area.Bottom - this.Height));
                this.Location = new Point(x, y);
            };
        }

        private void InitializeHeader()
        {
            string branchName = _branch != null ? _branch.BranchName : "Branch";
            string addr = _branch != null && !string.IsNullOrWhiteSpace(_branch.Location) ? $" - {_branch.Location}" : string.Empty;
            this.Text = "Assign Employees";
            _lblTitle.Text = "Assign Employees";
            _lblSubtitle.Text = $"{branchName}{addr}";
        }

        private void WireEvents()
        {
            _footerPanel.Paint += (s, e) =>
            {
                using (var pen = new Pen(ColDivider, 1))
                {
                    e.Graphics.DrawLine(pen, 0, 0, _footerPanel.Width, 0);
                }
            };
            _topControlsPanel.Paint += (s, e) =>
            {
                using (var pen = new Pen(ColDivider, 1))
                {
                    e.Graphics.DrawLine(pen, 0, _topControlsPanel.Height - 1, _topControlsPanel.Width, _topControlsPanel.Height - 1);
                }
            };
            _boxSearch.Paint += (s, e) =>
            {
                using (var pen = new Pen(_searchFocused ? ColBlue : ColBorder, 1))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, _boxSearch.Width - 1, _boxSearch.Height - 1);
                }
            };

            _txtSearch.Text = "Search employees";
            _txtSearch.ForeColor = ColPlaceholder;
            _txtSearch.Enter += (s, e) =>
            {
                _searchFocused = true;
                _boxSearch.Invalidate();
                if (_searchShowingPlaceholder)
                {
                    _searchShowingPlaceholder = false;
                    _txtSearch.Text = string.Empty;
                    _txtSearch.ForeColor = ColNavy;
                }
            };
            _txtSearch.Leave += (s, e) =>
            {
                _searchFocused = false;
                _boxSearch.Invalidate();
                if (string.IsNullOrEmpty(_txtSearch.Text))
                {
                    _searchShowingPlaceholder = true;
                    _txtSearch.Text = "Search employees";
                    _txtSearch.ForeColor = ColPlaceholder;
                }
            };
            _txtSearch.TextChanged += (s, e) =>
            {
                if (!_searchShowingPlaceholder) RenderEmployeeCards();
            };

            _chipButtons["All"] = _chipAll;
            _chipButtons["Unassigned"] = _chipUnassigned;
            _chipButtons["Managers"] = _chipManagers;
            _chipButtons["Staff"] = _chipStaff;

            foreach (var kv in _chipButtons)
            {
                string key = kv.Key;
                kv.Value.Click += (s, e) =>
                {
                    _activeFilter = key;
                    UpdateChipStyles();
                    RenderEmployeeCards();
                };
            }
            UpdateChipStyles();

            _btnSave.Click += async (s, e) => await SaveAsync();
        }

        private void UpdateChipStyles()
        {
            foreach (var kv in _chipButtons)
            {
                bool active = string.Equals(kv.Key, _activeFilter, StringComparison.OrdinalIgnoreCase);
                kv.Value.BackColor = active ? ColBlue : Color.White;
                kv.Value.ForeColor = active ? Color.White : Color.FromArgb(71, 85, 105);
                kv.Value.FlatAppearance.BorderColor = active ? ColBlue : ColBorder;
            }
        }

        private void RenderEmployeeCards()
        {
            if (_branchesService == null || _branch == null) return;

            string query = _searchShowingPlaceholder ? string.Empty : _txtSearch.Text;
            var items = _branchesService.BuildAssignableEmployees(_allEmployees, _branch.BranchId, query, _activeFilter);

            foreach (var item in items)
            {
                _itemsById[item.UserId] = item;
            }

            _cardsFlow.SuspendLayout();
            try
            {
                _cardsFlow.Controls.Clear();
                if (items.Count == 0)
                {
                    _lblEmptyState.Visible = true;
                    _lblEmptyState.BringToFront();
                    return;
                }

                _lblEmptyState.Visible = false;
                int cardW = Math.Max(360, _listScrollHost.ClientSize.Width - _listScrollHost.Padding.Horizontal - 20);
                foreach (var emp in items)
                {
                    _cardsFlow.Controls.Add(CreateEmployeeCard(emp, cardW));
                }
            }
            finally
            {
                _cardsFlow.ResumeLayout(true);
            }
        }

        private Panel CreateEmployeeCard(AssignableEmployeeItem emp, int width)
        {
            bool isSelected = _selectedUserIds.Contains(emp.UserId);
            bool isManager = string.Equals(emp.Role, "Manager", StringComparison.OrdinalIgnoreCase);

            var card = new Panel
            {
                Width = width,
                Height = 56,
                Margin = new Padding(0, 0, 0, 8),
                BackColor = isSelected ? Color.FromArgb(239, 246, 255) : Color.White,
                Cursor = Cursors.Hand
            };

            card.Paint += (s, e) =>
            {
                Color border = _selectedUserIds.Contains(emp.UserId) ? ColBlue : ColDivider;
                using (var pen = new Pen(border, 1))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
                }
            };

            var chk = new CheckBox
            {
                Checked = isSelected,
                AutoSize = false,
                Size = new Size(18, 18),
                Location = new Point(14, 19),
                BackColor = Color.Transparent
            };

            var avatar = new Panel
            {
                Size = new Size(34, 34),
                Location = new Point(42, 11),
                BackColor = Color.Transparent
            };
            avatar.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var b = new SolidBrush(isManager ? ColBlue : Color.FromArgb(71, 85, 105)))
                {
                    e.Graphics.FillEllipse(b, 0, 0, 33, 33);
                }
                using (var f = new Font("Segoe UI", 8.5f, FontStyle.Bold))
                using (var tb = new SolidBrush(Color.White))
                using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                {
                    e.Graphics.DrawString(emp.Initials, f, tb, new RectangleF(0, 0, 34, 34), sf);
                }
            };

            var lblName = new Label
            {
                Text = emp.FullName,
                UseMnemonic = false,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = ColNavy,
                AutoSize = true,
                Location = new Point(88, 9),
                BackColor = Color.Transparent
            };

            var lblRole = new Label
            {
                Text = emp.Role,
                UseMnemonic = false,
                Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                ForeColor = isManager ? ColBlue : Color.FromArgb(71, 85, 105),
                BackColor = isManager ? Color.FromArgb(219, 234, 254) : Color.FromArgb(241, 245, 249),
                AutoSize = true,
                Padding = new Padding(6, 2, 6, 2),
                Location = new Point(width - 82, 10)
            };

            var lblStatus = new Label
            {
                Text = emp.IsUnassigned
                    ? "Unassigned"
                    : $"Currently at {emp.CurrentBranchName}  ·  Will be moved here",
                UseMnemonic = false,
                Font = new Font("Segoe UI", 8.25f),
                ForeColor = emp.IsUnassigned ? ColGreen : ColAmber,
                AutoSize = true,
                Location = new Point(88, 30),
                BackColor = Color.Transparent
            };

            Action toggleSelection = () =>
            {
                if (_selectedUserIds.Contains(emp.UserId))
                {
                    _selectedUserIds.Remove(emp.UserId);
                }
                else
                {
                    if (isManager)
                    {
                        var managersToClear = new List<int>();
                        foreach (int id in _selectedUserIds)
                        {
                            if (_itemsById.TryGetValue(id, out var existing) &&
                                string.Equals(existing.Role, "Manager", StringComparison.OrdinalIgnoreCase))
                            {
                                managersToClear.Add(id);
                            }
                        }
                        foreach (int id in managersToClear) _selectedUserIds.Remove(id);
                    }
                    _selectedUserIds.Add(emp.UserId);
                }
                UpdateSelectionSummary();
                RenderEmployeeCards();
            };

            chk.Click += (s, e) => toggleSelection();
            card.Click += (s, e) => toggleSelection();
            avatar.Click += (s, e) => toggleSelection();
            lblName.Click += (s, e) => toggleSelection();
            lblStatus.Click += (s, e) => toggleSelection();
            lblRole.Click += (s, e) => toggleSelection();

            card.Controls.Add(chk);
            card.Controls.Add(avatar);
            card.Controls.Add(lblName);
            card.Controls.Add(lblRole);
            card.Controls.Add(lblStatus);
            return card;
        }

        private void UpdateSelectionSummary()
        {
            int count = _selectedUserIds.Count;
            _lblSelectedCount.Text = $"{count} selected";
            bool canSave = !_isSaving && count > 0;
            _btnSave.Enabled = canSave;
            _btnSave.BackColor = canSave ? ColOrange : ColOrangeDisabled;

            bool managerSelected = false;
            foreach (int id in _selectedUserIds)
            {
                if (_itemsById.TryGetValue(id, out var item) &&
                    string.Equals(item.Role, "Manager", StringComparison.OrdinalIgnoreCase))
                {
                    managerSelected = true;
                    break;
                }
            }

            bool branchHasManager = _branch != null &&
                                    !string.IsNullOrWhiteSpace(_branch.ManagerName) &&
                                    !string.Equals(_branch.ManagerName, "Unassigned", StringComparison.OrdinalIgnoreCase);

            bool showNotice = managerSelected && branchHasManager;
            _lblManagerNotice.Visible = showNotice;
            if (showNotice)
            {
                _lblManagerNotice.Text = $"Replaces {_branch.ManagerName}";
            }
            UpdateTopPanelHeight();
        }

        private void UpdateTopPanelHeight()
        {
            int h = 108;
            if (_lblManagerNotice.Visible) h += 34;
            if (_lblFormError.Visible) h += 34;
            _topControlsPanel.Height = h;
        }

        private async Task SaveAsync()
        {
            if (_isSaving || _branchesService == null || _branch == null || _selectedUserIds.Count == 0) return;

            _isSaving = true;
            _btnSave.Enabled = false;
            _btnSave.Text = "Saving...";
            _lblFormError.Visible = false;
            UpdateTopPanelHeight();

            try
            {
                var ids = new List<int>(_selectedUserIds);
                var res = await _branchesService.AssignEmployeesAsync(_branch.BranchId, ids);
                if (res.Success)
                {
                    AssignedCount = res.Data;
                    string word = AssignedCount == 1 ? "employee" : "employees";
                    AssignedMessage = $"{AssignedCount} {word} assigned to {_branch.BranchName}";
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                    return;
                }

                _lblFormError.Text = res.FormError ?? "Could not assign selected employees.";
                _lblFormError.Visible = true;
                UpdateTopPanelHeight();
            }
            finally
            {
                _isSaving = false;
                if (!this.IsDisposed)
                {
                    _btnSave.Text = "Save";
                    UpdateSelectionSummary();
                }
            }
        }
    }
}
