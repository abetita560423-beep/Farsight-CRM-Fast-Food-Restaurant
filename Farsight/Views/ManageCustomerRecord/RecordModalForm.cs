using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using Farsight.Services;

namespace Farsight
{
    public partial class RecordModalForm : Form
    {
        private readonly Dictionary<string, Control> _controls = new Dictionary<string, Control>();
        private readonly Dictionary<string, Label> _fieldLabels = new Dictionary<string, Label>();
        private readonly Dictionary<string, Label> _errorLabels = new Dictionary<string, Label>();
        private readonly Dictionary<TextBox, PlaceholderState> _placeholders = new Dictionary<TextBox, PlaceholderState>();

        private int _currentTop = 16;
        private bool _isSaving = false;

        /// <summary>
        /// Controller-backed submit callback executed on Save. Returns OperationResult with field/form errors if invalid or failed.
        /// </summary>
        public Func<RecordModalForm, Task<OperationResult>> OnSubmitAsync { get; set; }

        private class PlaceholderState
        {
            public string Placeholder;
            public bool IsPassword;
            public bool ShowingPlaceholder;
        }

        public RecordModalForm()
        {
            InitializeComponent();
        }

        public RecordModalForm(string title, string subtitle = "", string saveButtonText = "Save") : this()
        {
            this.Text = title;
            _lblTitle.Text = title;
            _lblSub.Text = string.IsNullOrEmpty(subtitle) ? "Complete the required fields below" : subtitle;
            _btnSave.Text = saveButtonText;

            Theme.ApplySecondaryButton(_btnCancel);
            Theme.ApplyPrimaryButton(_btnSave);

            _footerPanel.Paint += (s, e) =>
            {
                using (var pen = new Pen(Theme.CardBorder, 1))
                {
                    e.Graphics.DrawLine(pen, 0, 0, _footerPanel.Width, 0);
                }
            };
            _btnSave.Click += async (s, e) => await HandleSaveClickAsync();
            _fieldsPanel.SizeChanged += (s, e) => SyncFieldWidths();
            this.Shown += (s, e) =>
            {
                int desiredHeight = _headerPanel.Height + _footerPanel.Height + _currentTop + 26;
                int clampedHeight = Math.Max(300, Math.Min(600, desiredHeight));
                this.ClientSize = new Size(480, clampedHeight);
                SyncFieldWidths();
            };
        }

        private int GetFieldWidth()
        {
            int available = _fieldsPanel != null && _fieldsPanel.ClientSize.Width > 120
                ? _fieldsPanel.ClientSize.Width - 48
                : 432;
            return Math.Max(220, available);
        }

        private void SyncFieldWidths()
        {
            int w = GetFieldWidth();
            if (_lblFormError != null)
            {
                _lblFormError.Left = 24;
                _lblFormError.Width = w;
            }
            foreach (var kv in _controls)
            {
                kv.Value.Left = 24;
                if (!(kv.Value is CheckBox))
                {
                    kv.Value.Width = w;
                }
            }
            foreach (var kv in _fieldLabels)
            {
                kv.Value.Left = 24;
            }
            foreach (var kv in _errorLabels)
            {
                kv.Value.Left = 24;
                kv.Value.MaximumSize = new Size(w, 0);
            }
        }

        private void EnsureErrorLabelLayout(Label errLbl, Control fieldCtrl)
        {
            errLbl.MaximumSize = new Size(fieldCtrl.Width, 0);
            errLbl.AutoSize = true;
        }

        public void AddTextBox(
            string key,
            string labelText,
            string defaultValue = "",
            bool isPassword = false,
            bool isReadOnly = false,
            bool isMultiline = false,
            string placeholder = "")
        {
            var lbl = new Label
            {
                Text = labelText,
                Font = Theme.SmallBoldFont,
                ForeColor = Theme.BodyText,
                AutoSize = true,
                Location = new Point(24, _currentTop)
            };
            _fieldsPanel.Controls.Add(lbl);

            var txt = new TextBox
            {
                Location = new Point(24, _currentTop + 20),
                Width = GetFieldWidth(),
                Font = Theme.BodyFont,
                ReadOnly = isReadOnly,
                Multiline = isMultiline,
                BorderStyle = BorderStyle.FixedSingle
            };

            if (isMultiline)
            {
                txt.Height = 68;
                txt.ScrollBars = ScrollBars.Vertical;
            }
            else
            {
                txt.Height = 28;
            }

            var state = new PlaceholderState
            {
                Placeholder = placeholder ?? string.Empty,
                IsPassword = isPassword,
                ShowingPlaceholder = false
            };

            if (!string.IsNullOrEmpty(defaultValue))
            {
                txt.Text = defaultValue;
                txt.ForeColor = isReadOnly ? Theme.SecondaryText : Theme.BodyText;
                txt.PasswordChar = isPassword ? '●' : '\0';
            }
            else if (!string.IsNullOrEmpty(state.Placeholder))
            {
                state.ShowingPlaceholder = true;
                txt.Text = state.Placeholder;
                txt.ForeColor = Theme.SidebarMutedText;
                txt.PasswordChar = '\0';
            }
            else
            {
                txt.Text = string.Empty;
                txt.ForeColor = isReadOnly ? Theme.SecondaryText : Theme.BodyText;
                txt.PasswordChar = isPassword ? '●' : '\0';
            }

            if (!isReadOnly)
            {
                txt.Enter += (s, e) =>
                {
                    if (state.ShowingPlaceholder)
                    {
                        state.ShowingPlaceholder = false;
                        txt.Text = string.Empty;
                        txt.ForeColor = Theme.BodyText;
                        txt.PasswordChar = state.IsPassword ? '●' : '\0';
                    }
                };
                txt.Leave += (s, e) =>
                {
                    if (string.IsNullOrEmpty(txt.Text) && !string.IsNullOrEmpty(state.Placeholder))
                    {
                        state.ShowingPlaceholder = true;
                        txt.PasswordChar = '\0';
                        txt.Text = state.Placeholder;
                        txt.ForeColor = Theme.SidebarMutedText;
                    }
                };
                txt.TextChanged += (s, e) =>
                {
                    if (!state.ShowingPlaceholder)
                    {
                        ClearFieldError(key);
                    }
                };
            }

            _placeholders[txt] = state;
            _fieldsPanel.Controls.Add(txt);
            _controls[key] = txt;
            _fieldLabels[key] = lbl;

            int fieldBottom = txt.Top + txt.Height;
            var errLbl = new Label
            {
                Text = string.Empty,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Regular),
                ForeColor = Theme.NegativeRed,
                Location = new Point(24, fieldBottom + 3),
                Visible = false
            };
            EnsureErrorLabelLayout(errLbl, txt);
            _fieldsPanel.Controls.Add(errLbl);
            _errorLabels[key] = errLbl;

            _currentTop = fieldBottom + 12;
        }

        public void AddDecimalBox(string key, string labelText, string defaultValue = "", string placeholder = "0.00", bool isReadOnly = false)
        {
            AddTextBox(key, labelText, defaultValue, isPassword: false, isReadOnly: isReadOnly, isMultiline: false, placeholder: placeholder);
        }

        public void AddNumericBox(string key, string labelText, decimal defaultValue = 0, int decimalPlaces = 0, decimal min = 0, decimal max = 1000000)
        {
            var lbl = new Label
            {
                Text = labelText,
                Font = Theme.SmallBoldFont,
                ForeColor = Theme.BodyText,
                AutoSize = true,
                Location = new Point(24, _currentTop)
            };
            _fieldsPanel.Controls.Add(lbl);

            var num = new NumericUpDown
            {
                Location = new Point(24, _currentTop + 20),
                Width = GetFieldWidth(),
                Font = Theme.BodyFont,
                DecimalPlaces = decimalPlaces,
                Minimum = min,
                Maximum = max,
                Value = Math.Max(min, Math.Min(max, defaultValue))
            };

            _fieldsPanel.Controls.Add(num);
            _controls[key] = num;
            _fieldLabels[key] = lbl;

            int fieldBottom = num.Top + num.Height;
            var errLbl = new Label
            {
                Text = string.Empty,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Regular),
                ForeColor = Theme.NegativeRed,
                Location = new Point(24, fieldBottom + 3),
                Visible = false
            };
            EnsureErrorLabelLayout(errLbl, num);
            _fieldsPanel.Controls.Add(errLbl);
            _errorLabels[key] = errLbl;

            _currentTop = fieldBottom + 12;
        }

        public void AddComboBox(string key, string labelText, IEnumerable<object> items, object selectedValue = null, bool allowFreeText = false)
        {
            var lbl = new Label
            {
                Text = labelText,
                Font = Theme.SmallBoldFont,
                ForeColor = Theme.BodyText,
                AutoSize = true,
                Location = new Point(24, _currentTop)
            };
            _fieldsPanel.Controls.Add(lbl);

            var cb = new ComboBox
            {
                Location = new Point(24, _currentTop + 20),
                Width = GetFieldWidth(),
                Font = Theme.BodyFont,
                DropDownStyle = allowFreeText ? ComboBoxStyle.DropDown : ComboBoxStyle.DropDownList
            };

            if (allowFreeText)
            {
                cb.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                cb.AutoCompleteSource = AutoCompleteSource.ListItems;
            }

            if (items != null)
            {
                foreach (var item in items)
                {
                    cb.Items.Add(item);
                }
            }

            if (selectedValue != null)
            {
                cb.SelectedItem = selectedValue;
                if (cb.SelectedIndex == -1 && allowFreeText)
                {
                    cb.Text = selectedValue.ToString();
                }
            }
            else if (cb.Items.Count > 0 && !allowFreeText)
            {
                cb.SelectedIndex = 0;
            }

            cb.TextChanged += (s, e) => ClearFieldError(key);

            _fieldsPanel.Controls.Add(cb);
            _controls[key] = cb;
            _fieldLabels[key] = lbl;

            int fieldBottom = cb.Top + cb.Height;
            var errLbl = new Label
            {
                Text = string.Empty,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Regular),
                ForeColor = Theme.NegativeRed,
                Location = new Point(24, fieldBottom + 3),
                Visible = false
            };
            EnsureErrorLabelLayout(errLbl, cb);
            _fieldsPanel.Controls.Add(errLbl);
            _errorLabels[key] = errLbl;

            _currentTop = fieldBottom + 12;
        }

        public void AddCheckBox(string key, string labelText, string checkText, bool defaultChecked = true)
        {
            var lbl = new Label
            {
                Text = labelText,
                Font = Theme.SmallBoldFont,
                ForeColor = Theme.BodyText,
                AutoSize = true,
                Location = new Point(24, _currentTop)
            };
            _fieldsPanel.Controls.Add(lbl);

            var chk = new CheckBox
            {
                Text = checkText,
                Checked = defaultChecked,
                Font = Theme.BodyFont,
                ForeColor = Theme.BodyText,
                AutoSize = true,
                Location = new Point(24, _currentTop + 20)
            };

            _fieldsPanel.Controls.Add(chk);
            _controls[key] = chk;
            _fieldLabels[key] = lbl;

            int fieldBottom = chk.Top + chk.Height;
            var errLbl = new Label
            {
                Text = string.Empty,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Regular),
                ForeColor = Theme.NegativeRed,
                Location = new Point(24, fieldBottom + 3),
                Visible = false
            };
            EnsureErrorLabelLayout(errLbl, chk);
            _fieldsPanel.Controls.Add(errLbl);
            _errorLabels[key] = errLbl;

            _currentTop = fieldBottom + 12;
        }

        public void ClearErrors()
        {
            _lblFormError.Visible = false;
            _lblFormError.Text = string.Empty;
            foreach (var kv in _errorLabels)
            {
                kv.Value.Visible = false;
                kv.Value.Text = string.Empty;
            }
            ReflowFieldPositions();
        }

        public void ClearFieldError(string key)
        {
            if (_errorLabels.TryGetValue(key, out var lbl) && lbl.Visible)
            {
                lbl.Visible = false;
                lbl.Text = string.Empty;
                ReflowFieldPositions();
            }
        }

        public void ApplyErrors(OperationResult result)
        {
            if (result == null) return;

            if (!string.IsNullOrWhiteSpace(result.FormError))
            {
                _lblFormError.Text = result.FormError;
                _lblFormError.Visible = true;
            }

            if (result.FieldErrors != null)
            {
                foreach (var kv in result.FieldErrors)
                {
                    if (_errorLabels.TryGetValue(kv.Key, out var lbl))
                    {
                        lbl.Text = kv.Value ?? string.Empty;
                        lbl.Visible = !string.IsNullOrEmpty(kv.Value);
                    }
                    else if (!string.IsNullOrEmpty(kv.Value))
                    {
                        _lblFormError.Text = kv.Value;
                        _lblFormError.Visible = true;
                    }
                }
            }

            ReflowFieldPositions();
        }

        private void ReflowFieldPositions()
        {
            int y = 14;
            if (_lblFormError.Visible)
            {
                using (var g = _lblFormError.CreateGraphics())
                {
                    var measured = TextRenderer.MeasureText(
                        g,
                        _lblFormError.Text,
                        _lblFormError.Font,
                        new Size(Math.Max(200, _fieldsPanel.ClientSize.Width - 64), 0),
                        TextFormatFlags.WordBreak);
                    _lblFormError.Height = Math.Max(34, measured.Height + 16);
                }
                _lblFormError.Location = new Point(22, y);
                y += _lblFormError.Height + 12;
            }

            var orderedKeys = new List<string>(_controls.Keys);
            foreach (var key in orderedKeys)
            {
                var ctrl = _controls[key];
                if (_fieldLabels.TryGetValue(key, out var titleLbl))
                {
                    titleLbl.Location = new Point(22, y);
                }
                ctrl.Location = new Point(22, y + 20);
                int bottom = ctrl.Top + ctrl.Height;

                if (_errorLabels.TryGetValue(key, out var errLbl) && errLbl.Visible)
                {
                    errLbl.Location = new Point(22, bottom + 3);
                    bottom = errLbl.Top + errLbl.Height + 4;
                }

                y = bottom + 12;
            }
        }

        private async Task HandleSaveClickAsync()
        {
            if (_isSaving) return;
            ClearErrors();

            if (OnSubmitAsync == null)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
                return;
            }

            _isSaving = true;
            string originalText = _btnSave.Text;
            _btnSave.Enabled = false;
            _btnCancel.Enabled = false;
            _btnSave.Text = "Saving...";

            try
            {
                var result = await OnSubmitAsync(this);
                if (result != null && result.Success)
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    ApplyErrors(result ?? OperationResult.Fail("Save failed."));
                }
            }
            finally
            {
                _isSaving = false;
                if (!this.IsDisposed)
                {
                    _btnSave.Enabled = true;
                    _btnCancel.Enabled = true;
                    _btnSave.Text = originalText;
                }
            }
        }

        public string GetString(string key)
        {
            if (!_controls.ContainsKey(key)) return string.Empty;
            var ctrl = _controls[key];
            if (ctrl is TextBox txt)
            {
                if (_placeholders.TryGetValue(txt, out var st) && st.ShowingPlaceholder)
                {
                    return string.Empty;
                }
                return txt.Text.Trim();
            }
            if (ctrl is ComboBox cb) return cb.Text.Trim();
            if (ctrl is NumericUpDown num) return num.Value.ToString();
            return ctrl.Text.Trim();
        }

        public decimal GetNumericValue(string key, decimal defaultValue = 0)
        {
            if (_controls.TryGetValue(key, out var ctrl) && ctrl is NumericUpDown num)
            {
                return num.Value;
            }
            return defaultValue;
        }

        public bool GetBool(string key, bool defaultValue = false)
        {
            if (_controls.TryGetValue(key, out var ctrl) && ctrl is CheckBox chk)
            {
                return chk.Checked;
            }
            return defaultValue;
        }
    }
}
