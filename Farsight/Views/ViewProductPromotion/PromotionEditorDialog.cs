using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using Farsight.Services;

namespace Farsight
{
    public partial class PromotionEditorDialog : Form
    {
        private readonly PromotionsService _promotionsController;
        private readonly List<MenuProductOption> _menuProducts;
        private readonly PromotionSummaryItem _existing;
        private readonly string _insightSnapshot;

        public PromotionEditorDialog()
        {
            _menuProducts = new List<MenuProductOption>();
            _insightSnapshot = string.Empty;
            InitializeComponent();
        }

        public PromotionEditorDialog(
            PromotionsService PromotionsService,
            List<MenuProductOption> menuProducts,
            PromotionSummaryItem existing,
            List<int> preselectProductIds,
            string insightSnapshot) : this()
        {
            _promotionsController = PromotionsService;
            _menuProducts = menuProducts ?? new List<MenuProductOption>();
            _existing = existing;
            _insightSnapshot = insightSnapshot ?? string.Empty;
            ConfigureRuntimeState(_existing != null, preselectProductIds);
        }

        private void ConfigureRuntimeState(bool isEdit, List<int> preselectProductIds)
        {
            this.Text = isEdit ? "Edit Promotion" : "Create Promotion";
            this.ClientSize = new Size(480, isEdit ? 490 : 585);
            _lblHeaderTitle.Text = isEdit ? "Edit Promotion" : "Create Promotion";
            _btnSave.Text = isEdit ? "Update" : "Create Promo";

            Theme.ApplySecondaryButton(_btnCancel);
            Theme.ApplyPrimaryButton(_btnSave);
            _btnSave.Click += async (s, e) => await SaveAsync();

            _txtName.Text = _existing?.PromoName ?? string.Empty;

            _chkProducts.Items.Clear();
            var preSet = new HashSet<int>(preselectProductIds ?? new List<int>());
            foreach (var prod in _menuProducts)
            {
                int idx = _chkProducts.Items.Add(prod);
                if (preSet.Contains(prod.ProductId))
                {
                    _chkProducts.SetItemChecked(idx, true);
                }
            }

            _txtDiscountVal.Text = _existing != null && _existing.DiscountPercent > 0m
                ? _existing.DiscountPercent.ToString("0.##")
                : "15";

            _dtpStart.Value = _existing != null ? _existing.StartDate : DateTime.Today;
            _dtpEnd.Value = _existing != null ? _existing.EndDate : DateTime.Today.AddDays(30);

            _lblReason.Visible = !isEdit;
            _txtReason.Visible = !isEdit;
        }

        private async Task SaveAsync()
        {
            if (_promotionsController == null) return;
            _btnSave.Enabled = false;
            _lblError.Visible = false;
            try
            {
                var selectedIds = new List<int>();
                foreach (var item in _chkProducts.CheckedItems)
                {
                    if (item is MenuProductOption opt) selectedIds.Add(opt.ProductId);
                }

                OperationResult result;
                if (_existing == null)
                {
                    result = await _promotionsController.CreatePromotionAsync(
                        _txtName.Text,
                        selectedIds,
                        _txtDiscountVal.Text,
                        _dtpStart.Value.Date,
                        _dtpEnd.Value.Date,
                        _txtReason?.Text ?? string.Empty,
                        _insightSnapshot);
                }
                else
                {
                    result = await _promotionsController.UpdatePromotionAsync(
                        _existing.PromotionId,
                        _txtName.Text,
                        selectedIds,
                        _txtDiscountVal.Text,
                        _dtpStart.Value.Date,
                        _dtpEnd.Value.Date);
                }

                if (result.Success)
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    string err = !string.IsNullOrWhiteSpace(result.FormError)
                        ? result.FormError
                        : string.Join(" ", result.FieldErrors.Values);
                    _lblError.Text = err;
                    _lblError.Visible = true;
                }
            }
            finally
            {
                if (!this.IsDisposed) _btnSave.Enabled = true;
            }
        }
    }
}
