using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using Farsight.Services;

namespace Farsight
{
    public partial class ProductEditorDialog : Form
    {
        private readonly ProductsService _productsService;
        private readonly ProductItem _existing;
        private readonly List<ProductItem> _allProducts;
        private readonly List<CategoryOption> _categories;

        private readonly Dictionary<TextBox, PlaceholderMeta> _placeholders = new Dictionary<TextBox, PlaceholderMeta>();
        private readonly Dictionary<Panel, bool> _focusBorders = new Dictionary<Panel, bool>();

        private ProductEditorInput _initialSnapshot;
        private bool _statusIsActive = true;
        private bool _isInitializing = true;
        private bool _isSaving = false;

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

        public ProductEditorDialog()
        {
            InitializeComponent();
        }

        public ProductEditorDialog(
            ProductsService productsService,
            ProductItem existing,
            List<ProductItem> allProducts,
            List<CategoryOption> categories = null) : this()
        {
            _productsService = productsService;
            _existing = existing;
            _allProducts = allProducts ?? new List<ProductItem>();
            _categories = categories ?? new List<CategoryOption>();

            WireEventsAndBorders();
            LoadInitialValues();
            ApplyCompactSizing();
        }

        private void ApplyCompactSizing()
        {
            bool isEdit = _existing != null;
            this.ClientSize = new Size(480, isEdit ? 490 : 418);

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

            AttachInputBox(_boxName, _txtName, "e.g. Classic Burger");
            AttachComboBorder(_boxCategory, _cboCategory);
            AttachInputBox(_boxPrice, _txtPrice, "0.00");

            _cboCategory.SelectedIndexChanged += (s, e) => OnInputChanged();
            _txtPrice.KeyPress += OnPriceKeyPress;

            _btnStatusActive.Click += (s, e) => { _statusIsActive = true; UpdateStatusToggleStyles(); OnInputChanged(); };
            _btnStatusArchived.Click += (s, e) => { _statusIsActive = false; UpdateStatusToggleStyles(); OnInputChanged(); };

            _btnSave.Click += async (s, e) => await SaveAsync();
        }

        private void OnPriceKeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;
            if (char.IsDigit(e.KeyChar))
            {
                string current = _placeholders[_txtPrice].Showing ? string.Empty : _txtPrice.Text;
                int dotIdx = current.IndexOf('.');
                if (dotIdx >= 0 && _txtPrice.SelectionStart > dotIdx && _txtPrice.SelectionLength == 0)
                {
                    if (current.Length - dotIdx - 1 >= 2)
                    {
                        e.Handled = true;
                    }
                }
                return;
            }
            if (e.KeyChar == '.')
            {
                string current = _placeholders[_txtPrice].Showing ? string.Empty : _txtPrice.Text;
                if (current.IndexOf('.') >= 0) e.Handled = true;
                return;
            }
            e.Handled = true;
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

        private void AttachComboBorder(Panel box, ComboBox cbo)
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
                this.Text = isEdit ? "Edit Menu Product" : "Add Menu Product";
                _lblTitle.Text = isEdit ? "Edit Menu Product" : "Add Menu Product";
                _lblSubtitle.Text = isEdit
                    ? $"Update details for {_existing.ProductName}"
                    : "Add a new food or beverage item";

                SetTextValue(_txtName, _existing?.ProductName);
                SetTextValue(_txtPrice, _existing != null ? _existing.UnitPrice.ToString("0.00") : string.Empty);

                _cboCategory.Items.Clear();
                int selCatIdx = -1;
                for (int i = 0; i < _categories.Count; i++)
                {
                    var cat = _categories[i];
                    if (cat == null || cat.Id <= 0) continue;
                    int idx = _cboCategory.Items.Add(cat);
                    if (_existing != null && _existing.CategoryId.HasValue && _existing.CategoryId.Value == cat.Id)
                    {
                        selCatIdx = idx;
                    }
                }
                if (_cboCategory.Items.Count > 0)
                {
                    _cboCategory.SelectedIndex = selCatIdx >= 0 ? selCatIdx : 0;
                }

                _statusIsActive = _existing == null || _existing.IsActive;
                _lblStatus.Visible = isEdit;
                _statusFlow.Visible = isEdit;
                UpdateStatusToggleStyles();

                _initialSnapshot = ReadCurrentInput();
            }
            finally
            {
                _isInitializing = false;
            }

            UpdateSaveEnabledAndValidation(showErrors: false);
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

        private ProductEditorInput ReadCurrentInput()
        {
            var catOpt = _cboCategory.SelectedItem as CategoryOption;
            return new ProductEditorInput
            {
                ProductName = GetTextValue(_txtName),
                CategoryId = catOpt != null && catOpt.Id > 0 ? (int?)catOpt.Id : null,
                PriceText = GetTextValue(_txtPrice),
                IsActive = _existing == null || _statusIsActive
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
            if (_productsService == null) return;
            var current = ReadCurrentInput();
            var errors = _productsService.ValidateProductInput(current, _allProducts, _existing?.ProductId);
            bool changed = _existing == null || _productsService.HasChanges(_initialSnapshot, current);

            if (showErrors)
            {
                ApplyFieldErrors(errors);
            }
            else
            {
                _errName.Visible = false;
                _errPrice.Visible = false;
            }

            bool canSave = !_isSaving && errors.Count == 0 && changed;
            _btnSave.Enabled = canSave;
            _btnSave.BackColor = canSave ? ColOrange : ColOrangeDisabled;
        }

        private void ApplyFieldErrors(Dictionary<string, string> errors)
        {
            SetErrorLabel(_errName, errors != null && errors.ContainsKey("name") ? errors["name"] : null);
            SetErrorLabel(_errPrice, errors != null && errors.ContainsKey("price") ? errors["price"] : null);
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
            if (_isSaving || _productsService == null) return;

            var current = ReadCurrentInput();
            var validationErrors = _productsService.ValidateProductInput(current, _allProducts, _existing?.ProductId);
            ApplyFieldErrors(validationErrors);
            if (validationErrors.Count > 0) return;

            _isSaving = true;
            _btnSave.Enabled = false;
            _btnSave.Text = "Saving...";
            _lblFormError.Visible = false;
            try
            {
                var result = await _productsService.SaveProductAsync(_existing?.ProductId, current, _allProducts);
                if (result.Success)
                {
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
    }
}
