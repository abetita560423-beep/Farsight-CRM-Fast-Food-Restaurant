using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using Farsight.Services;

namespace Farsight
{
    public partial class BranchEditorDialog : Form
    {
        private readonly BranchesService _branchesService;
        private readonly BranchItem _existing;
        private readonly List<BranchItem> _allBranches;
        private readonly List<EmployeeItem> _allEmployees;

        private readonly Dictionary<TextBox, PlaceholderMeta> _placeholders = new Dictionary<TextBox, PlaceholderMeta>();
        private readonly Dictionary<Panel, bool> _focusBorders = new Dictionary<Panel, bool>();

        private BranchEditorInput _initialSnapshot;
        private bool _statusIsActive = true;
        private bool _isInitializing = true;
        private bool _isSaving = false;
        private bool _allowCloseWithoutPrompt = false;

        private static readonly Color ColBlue = Color.FromArgb(37, 99, 235);
        private static readonly Color ColBorder = Color.FromArgb(203, 213, 225);
        private static readonly Color ColDivider = Color.FromArgb(226, 232, 240);
        private static readonly Color ColNavy = Color.FromArgb(15, 23, 42);
        private static readonly Color ColPlaceholder = Color.FromArgb(148, 163, 184);
        private static readonly Color ColOrange = Color.FromArgb(194, 65, 12);
        private static readonly Color ColOrangeDisabled = Color.FromArgb(253, 186, 116);

        private sealed class PlaceholderMeta
        {
            public string Text;
            public bool Showing;
        }

        public BranchEditorDialog()
        {
            InitializeComponent();
        }

        public BranchEditorDialog(
            BranchesService branchesService,
            BranchItem existing,
            List<BranchItem> allBranches,
            List<EmployeeItem> allEmployees) : this()
        {
            _branchesService = branchesService;
            _existing = existing;
            _allBranches = allBranches ?? new List<BranchItem>();
            _allEmployees = allEmployees ?? new List<EmployeeItem>();

            ApplyScreenSizing();
            WireEventsAndBorders();
            LoadInitialValues();
        }

        private void ApplyScreenSizing()
        {
            Rectangle wa = Screen.FromPoint(Cursor.Position).WorkingArea;
            int targetH = Math.Min(700, (int)(wa.Height * 0.90));
            this.ClientSize = new Size(560, Math.Max(520, targetH));

            this.Shown += (s, e) =>
            {
                Rectangle area = Screen.FromControl(this.Owner ?? this).WorkingArea;
                int x = Math.Max(area.Left, Math.Min(this.Left, area.Right - this.Width));
                int y = Math.Max(area.Top, Math.Min(this.Top, area.Bottom - this.Height));
                this.Location = new Point(x, y);

                _txtName.Focus();
                if (!_placeholders[_txtName].Showing)
                {
                    _txtName.SelectionStart = _txtName.Text.Length;
                    _txtName.SelectionLength = 0;
                }
                else
                {
                    _txtName.SelectionStart = 0;
                    _txtName.SelectionLength = 0;
                }
            };
        }

        private void WireEventsAndBorders()
        {
            _footerPanel.Paint += (s, e) =>
            {
                using (var pen = new Pen(ColDivider, 1))
                {
                    e.Graphics.DrawLine(pen, 0, 0, _footerPanel.Width, 0);
                }
            };

            AttachInputBox(_boxName, _txtName, "e.g. Davao Downtown");
            AttachInputBox(_boxAddress, _txtAddress, "e.g. San Pedro St., Poblacion");
            AttachInputBox(_boxCity, _txtCity, "e.g. Davao City");
            AttachInputBox(_boxContact, _txtContact, "e.g. 0917-100-1001");
            AttachInputBox(_boxEmail, _txtEmail, "e.g. downtown@farsight.com");
            AttachComboBoxBorder(_boxManager, _cboManager);

            _btnStatusActive.Click += (s, e) => { _statusIsActive = true; UpdateStatusToggleStyles(); OnInputChanged(); };
            _btnStatusArchived.Click += (s, e) => { _statusIsActive = false; UpdateStatusToggleStyles(); OnInputChanged(); };

            _cboManager.SelectedIndexChanged += (s, e) => OnInputChanged();
            _dtpOpen.ValueChanged += (s, e) => OnInputChanged();
            _dtpClose.ValueChanged += (s, e) => OnInputChanged();

            _btnSave.Click += async (s, e) => await SaveAsync();
            _btnCancel.Click += (s, e) => AttemptCancel();
            this.FormClosing += OnDialogClosing;
        }

        private void AttachInputBox(Panel box, TextBox txt, string placeholder)
        {
            _focusBorders[box] = false;
            var meta = new PlaceholderMeta { Text = placeholder, Showing = false };
            _placeholders[txt] = meta;

            box.Paint += (s, e) =>
            {
                Color c = _focusBorders[box] ? ColBlue : ColBorder;
                using (var pen = new Pen(c, 1))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, box.Width - 1, box.Height - 1);
                }
            };

            txt.Enter += (s, e) =>
            {
                _focusBorders[box] = true;
                box.Invalidate();
                if (meta.Showing)
                {
                    meta.Showing = false;
                    txt.Text = string.Empty;
                    txt.ForeColor = ColNavy;
                }
            };
            txt.Leave += (s, e) =>
            {
                _focusBorders[box] = false;
                box.Invalidate();
                if (string.IsNullOrEmpty(txt.Text))
                {
                    meta.Showing = true;
                    txt.Text = meta.Text;
                    txt.ForeColor = ColPlaceholder;
                }
            };
            txt.TextChanged += (s, e) =>
            {
                if (!meta.Showing) OnInputChanged();
            };
        }

        private void AttachComboBoxBorder(Panel box, ComboBox cbo)
        {
            _focusBorders[box] = false;
            box.Paint += (s, e) =>
            {
                Color c = _focusBorders[box] ? ColBlue : ColBorder;
                using (var pen = new Pen(c, 1))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, box.Width - 1, box.Height - 1);
                }
            };
            cbo.Enter += (s, e) => { _focusBorders[box] = true; box.Invalidate(); };
            cbo.Leave += (s, e) => { _focusBorders[box] = false; box.Invalidate(); };
        }

        private void SetTextValue(TextBox txt, string value)
        {
            var meta = _placeholders[txt];
            string clean = (value ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(clean))
            {
                meta.Showing = true;
                txt.Text = meta.Text;
                txt.ForeColor = ColPlaceholder;
            }
            else
            {
                meta.Showing = false;
                txt.Text = clean;
                txt.ForeColor = ColNavy;
            }
        }

        private string GetTextValue(TextBox txt)
        {
            var meta = _placeholders[txt];
            return meta.Showing ? string.Empty : (txt.Text ?? string.Empty).Trim();
        }

        private void LoadInitialValues()
        {
            _isInitializing = true;
            try
            {
                bool isEdit = _existing != null;
                this.Text = isEdit ? "Edit Branch" : "Add Branch";
                _lblTitle.Text = isEdit ? "Edit Branch" : "Add Branch";
                _lblSubtitle.Text = isEdit
                    ? BuildEditSubtitle(_existing)
                    : "Register a new franchise branch location";

                SetTextValue(_txtName, _existing?.BranchName);
                SetTextValue(_txtAddress, _existing?.Location);
                SetTextValue(_txtCity, _existing?.City);
                SetTextValue(_txtContact, _existing?.ContactNumber);
                SetTextValue(_txtEmail, _existing?.Email);

                _statusIsActive = _existing == null || _existing.Active;
                UpdateStatusToggleStyles();

                var mgrOptions = _branchesService.GetManagerOptions(_allEmployees, _existing?.BranchId);
                _cboManager.Items.Clear();
                foreach (var opt in mgrOptions)
                {
                    _cboManager.Items.Add(opt);
                }

                int selectedMgrIdx = 0;
                if (_existing != null && !string.IsNullOrWhiteSpace(_existing.ManagerName))
                {
                    for (int i = 0; i < mgrOptions.Count; i++)
                    {
                        if (string.Equals(mgrOptions[i].FullName, _existing.ManagerName, StringComparison.OrdinalIgnoreCase))
                        {
                            selectedMgrIdx = i;
                            break;
                        }
                    }
                }
                _cboManager.SelectedIndex = selectedMgrIdx;

                _dtpOpen.Value = BranchesService.ParseTimeOrDefault(_existing?.OpeningTime, 8, 0);
                _dtpClose.Value = BranchesService.ParseTimeOrDefault(_existing?.ClosingTime, 22, 0);

                _initialSnapshot = ReadCurrentInput();
            }
            finally
            {
                _isInitializing = false;
            }

            UpdateSaveEnabledAndValidation(showErrors: false);
        }

        private static string BuildEditSubtitle(BranchItem branch)
        {
            if (branch == null) return "Update branch details";
            string addr = !string.IsNullOrWhiteSpace(branch.Location) ? $" - {branch.Location}" : string.Empty;
            return $"{branch.BranchName}{addr}";
        }

        private void UpdateStatusToggleStyles()
        {
            if (_statusIsActive)
            {
                _btnStatusActive.BackColor = ColBlue;
                _btnStatusActive.ForeColor = Color.White;
                _btnStatusActive.FlatAppearance.BorderColor = ColBlue;
                _btnStatusArchived.BackColor = Color.White;
                _btnStatusArchived.ForeColor = Color.FromArgb(71, 85, 105);
                _btnStatusArchived.FlatAppearance.BorderColor = ColBorder;
            }
            else
            {
                _btnStatusArchived.BackColor = Color.FromArgb(220, 38, 38);
                _btnStatusArchived.ForeColor = Color.White;
                _btnStatusArchived.FlatAppearance.BorderColor = Color.FromArgb(220, 38, 38);
                _btnStatusActive.BackColor = Color.White;
                _btnStatusActive.ForeColor = Color.FromArgb(71, 85, 105);
                _btnStatusActive.FlatAppearance.BorderColor = ColBorder;
            }
        }

        private BranchEditorInput ReadCurrentInput()
        {
            var mgrOpt = _cboManager.SelectedItem as ManagerOption;
            return new BranchEditorInput
            {
                BranchName = GetTextValue(_txtName),
                BranchCode = _existing?.BranchCode ?? string.Empty,
                IsActive = _statusIsActive,
                Location = GetTextValue(_txtAddress),
                City = GetTextValue(_txtCity),
                ContactNumber = GetTextValue(_txtContact),
                Email = GetTextValue(_txtEmail),
                ManagerUserId = mgrOpt != null ? mgrOpt.UserId : 0,
                ManagerName = mgrOpt != null ? mgrOpt.FullName : "Unassigned",
                OpeningTime = _dtpOpen.Value.ToString("HH:mm"),
                ClosingTime = _dtpClose.Value.ToString("HH:mm"),
                OffersDineIn = _existing == null || _existing.OffersDineIn,
                OffersTakeOut = _existing == null || _existing.OffersTakeOut,
                OffersDelivery = _existing != null && _existing.OffersDelivery
            };
        }

        private void OnInputChanged()
        {
            if (_isInitializing) return;
            _lblFormError.Visible = false;
            UpdateSaveEnabledAndValidation(showErrors: true);
        }

        private void UpdateSaveEnabledAndValidation(bool showErrors)
        {
            if (_branchesService == null) return;
            var current = ReadCurrentInput();
            var errors = _branchesService.ValidateBranchInput(current, _allBranches, _existing?.BranchId);
            bool changed = _branchesService.HasChanges(_initialSnapshot, current);

            if (showErrors)
            {
                ApplyFieldErrors(errors);
            }
            else
            {
                _errName.Visible = false;
                _errEmail.Visible = false;
            }

            bool canSave = !_isSaving && errors.Count == 0 && changed;
            _btnSave.Enabled = canSave;
            _btnSave.BackColor = canSave ? ColOrange : ColOrangeDisabled;
        }

        private void ApplyFieldErrors(Dictionary<string, string> errors)
        {
            SetErrorLabel(_errName, errors != null && errors.ContainsKey("name") ? errors["name"] : null);
            SetErrorLabel(_errEmail, errors != null && errors.ContainsKey("email") ? errors["email"] : null);
        }

        private static void SetErrorLabel(Label lbl, string message)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                lbl.Text = string.Empty;
                lbl.Visible = false;
            }
            else
            {
                lbl.Text = message;
                lbl.Visible = true;
            }
        }

        private async Task SaveAsync()
        {
            if (_isSaving || _branchesService == null) return;

            var current = ReadCurrentInput();
            var validationErrors = _branchesService.ValidateBranchInput(current, _allBranches, _existing?.BranchId);
            ApplyFieldErrors(validationErrors);
            if (validationErrors.Count > 0)
            {
                return;
            }

            _isSaving = true;
            _btnSave.Enabled = false;
            _btnSave.Text = "Saving...";
            _lblFormError.Visible = false;
            try
            {
                var result = await _branchesService.SaveBranchAsync(_existing?.BranchId, current, _allBranches);
                if (result.Success)
                {
                    _allowCloseWithoutPrompt = true;
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                    return;
                }

                if (result.FieldErrors != null && result.FieldErrors.Count > 0)
                {
                    ApplyFieldErrors(result.FieldErrors);
                }
                if (!string.IsNullOrWhiteSpace(result.FormError))
                {
                    _lblFormError.Text = result.FormError;
                    _lblFormError.Visible = true;
                }
            }
            finally
            {
                _isSaving = false;
                if (!this.IsDisposed)
                {
                    _btnSave.Text = "Save";
                    UpdateSaveEnabledAndValidation(showErrors: false);
                }
            }
        }

        private void AttemptCancel()
        {
            if (ConfirmDiscardIfDirty())
            {
                _allowCloseWithoutPrompt = true;
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
        }

        private void OnDialogClosing(object sender, FormClosingEventArgs e)
        {
            if (_allowCloseWithoutPrompt || this.DialogResult == DialogResult.OK) return;
            if (!ConfirmDiscardIfDirty())
            {
                e.Cancel = true;
            }
        }

        private bool ConfirmDiscardIfDirty()
        {
            if (_branchesService == null || _initialSnapshot == null) return true;
            var current = ReadCurrentInput();
            if (!_branchesService.HasChanges(_initialSnapshot, current)) return true;

            var choice = MessageBox.Show(
                "You have unsaved changes. Discard them and close?",
                "Unsaved changes",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            return choice == DialogResult.Yes;
        }
    }
}
