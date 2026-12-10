using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading.Tasks;
using System.Windows.Forms;
using Farsight.Services;

namespace Farsight
{
    public partial class AdminProductsView : UserControl
    {
        private readonly ProductsService _productsService;
        private List<ProductItem> _allProducts = new List<ProductItem>();
        private List<CategoryOption> _categories = new List<CategoryOption>();
        private List<PromotionItem> _activePromos = new List<PromotionItem>();

        private string _statusFilter = "Active";
        private int? _categoryIdFilter = null;
        private bool _suppressFilterEvents = false;
        private string _sortColumn = "ProductName";
        private bool _sortAscending = true;
        private int _currentPage = 1;
        private int _totalPages = 1;
        private const int PageSize = 8;
        private bool _searchPlaceholderActive = true;
        private bool _searchFocused = false;
        private bool _canAdd = true;
        private bool _canEdit = true;

        private const string SearchPlaceholder = "Search products";

        private static readonly Color ColBlue = Color.FromArgb(37, 99, 235);
        private static readonly Color ColNavy = Color.FromArgb(15, 23, 42);
        private static readonly Color ColBorder = Color.FromArgb(203, 213, 225);
        private static readonly Color ColDivider = Color.FromArgb(241, 245, 249);
        private static readonly Color ColSelectedBg = Color.FromArgb(239, 246, 255);
        private static readonly Color ColPlaceholder = Color.FromArgb(148, 163, 184);
        private static readonly Color ColSlate = Color.FromArgb(71, 85, 105);
        private static readonly Color ColGreenBg = Color.FromArgb(220, 252, 231);
        private static readonly Color ColGreenFg = Color.FromArgb(22, 101, 52);
        private static readonly Color ColGrayBg = Color.FromArgb(226, 232, 240);
        private static readonly Color ColGrayFg = Color.FromArgb(51, 65, 85);
        private static readonly Color ColPromoBg = Color.FromArgb(219, 234, 254);
        private static readonly Color ColPromoFg = Color.FromArgb(29, 78, 216);

        public AdminProductsView()
        {
            InitializeComponent();
        }

        public AdminProductsView(ProductsService productsService) : this()
        {
            _productsService = productsService;
            ConfigureSearchBox();
            ConfigureProductsGrid();
            ConfigurePromosGrid();
            WireEvents();
            UpdateChipStyles();
            UpdateActionButtonsState();
        }

        public void ConfigurePermissions(bool canAdd, bool canEdit, bool canArchive)
        {
            _canAdd = canAdd;
            _canEdit = canEdit;
            _btnAddProduct.Visible = canAdd;
            _btnEditProduct.Visible = canEdit;
            UpdateActionButtonsState();
        }

        private void ConfigureSearchBox()
        {
            _searchBox.Paint += (s, e) =>
            {
                Color c = _searchFocused ? ColBlue : ColBorder;
                using (var pen = new Pen(c, 1))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, _searchBox.Width - 1, _searchBox.Height - 1);
                }
            };

            _txtSearch.Text = SearchPlaceholder;
            _txtSearch.ForeColor = ColPlaceholder;
            _searchPlaceholderActive = true;

            _txtSearch.Enter += (s, e) =>
            {
                _searchFocused = true;
                _searchBox.Invalidate();
                if (_searchPlaceholderActive)
                {
                    _searchPlaceholderActive = false;
                    _txtSearch.Text = string.Empty;
                    _txtSearch.ForeColor = ColNavy;
                }
            };
            _txtSearch.Leave += (s, e) =>
            {
                _searchFocused = false;
                _searchBox.Invalidate();
                if (string.IsNullOrWhiteSpace(_txtSearch.Text))
                {
                    _searchPlaceholderActive = true;
                    _txtSearch.Text = SearchPlaceholder;
                    _txtSearch.ForeColor = ColPlaceholder;
                }
            };
            _txtSearch.TextChanged += (s, e) =>
            {
                if (!_searchPlaceholderActive)
                {
                    _currentPage = 1;
                    ApplyFilterAndBind();
                }
            };
        }

        private void ConfigureProductsGrid()
        {
            StyleFlatGrid(_gridProducts, 40);
            _gridProducts.ScrollBars = ScrollBars.Horizontal;
            _gridProducts.AutoGenerateColumns = false;
            _gridProducts.Columns.Clear();

            var colName = new DataGridViewTextBoxColumn
            {
                Name = "ProductName",
                DataPropertyName = "ProductName",
                HeaderText = "Product",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                MinimumWidth = 200,
                SortMode = DataGridViewColumnSortMode.Programmatic
            };
            var colCategory = new DataGridViewTextBoxColumn
            {
                Name = "CategoryName",
                DataPropertyName = "CategoryName",
                HeaderText = "Category",
                Width = 150,
                MinimumWidth = 120,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                SortMode = DataGridViewColumnSortMode.Programmatic
            };
            var colPrice = new DataGridViewTextBoxColumn
            {
                Name = "UnitPrice",
                DataPropertyName = "UnitPrice",
                HeaderText = "Price",
                Width = 140,
                MinimumWidth = 110,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                SortMode = DataGridViewColumnSortMode.Programmatic
            };
            colPrice.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colPrice.DefaultCellStyle.Format = "₱#,##0.00";
            colPrice.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            colPrice.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;

            var colStatus = new DataGridViewTextBoxColumn
            {
                Name = "Status",
                DataPropertyName = "Status",
                HeaderText = "Status",
                Width = 130,
                MinimumWidth = 110,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                SortMode = DataGridViewColumnSortMode.Programmatic
            };
            colStatus.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colStatus.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

            _gridProducts.Columns.AddRange(new DataGridViewColumn[] { colName, colCategory, colPrice, colStatus });

            _gridProducts.CellPainting += OnProductsGridCellPainting;
            _gridProducts.CellToolTipTextNeeded += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.RowIndex < _gridProducts.Rows.Count)
                {
                    var item = _gridProducts.Rows[e.RowIndex].DataBoundItem as ProductItem;
                    if (item != null && e.ColumnIndex == 0)
                    {
                        e.ToolTipText = item.HasActivePromo
                            ? $"{item.ProductName} (Active Promo: {item.ActivePromo})"
                            : item.ProductName;
                    }
                }
            };
            _gridProducts.ColumnHeaderMouseClick += (s, e) =>
            {
                if (e.ColumnIndex < 0) return;
                string colKey = _gridProducts.Columns[e.ColumnIndex].Name;
                if (string.Equals(_sortColumn, colKey, StringComparison.OrdinalIgnoreCase))
                {
                    _sortAscending = !_sortAscending;
                }
                else
                {
                    _sortColumn = colKey;
                    _sortAscending = true;
                }
                _currentPage = 1;
                ApplyFilterAndBind();
            };
            _gridProducts.SelectionChanged += (s, e) => UpdateActionButtonsState();
            _gridProducts.CellDoubleClick += async (s, e) =>
            {
                if (e.RowIndex >= 0 && _canEdit)
                {
                    await OpenEditDialogAsync();
                }
            };
        }

        private void ConfigurePromosGrid()
        {
            StyleFlatGrid(_gridMenuPromos, 36);
            _gridMenuPromos.AutoGenerateColumns = false;
            _gridMenuPromos.Columns.Clear();

            var colName = new DataGridViewTextBoxColumn
            {
                Name = "PromoName",
                DataPropertyName = "PromoName",
                HeaderText = "Promotion",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 36,
                MinimumWidth = 160
            };
            var colBundle = new DataGridViewTextBoxColumn
            {
                Name = "BundledProducts",
                DataPropertyName = "BundledProducts",
                HeaderText = "Bundle",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 48,
                MinimumWidth = 200
            };
            var colDiscount = new DataGridViewTextBoxColumn
            {
                Name = "DiscountPercent",
                DataPropertyName = "DiscountPercent",
                HeaderText = "Discount",
                Width = 90,
                MinimumWidth = 80,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None
            };
            colDiscount.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colDiscount.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;

            var colStart = new DataGridViewTextBoxColumn
            {
                Name = "StartDate",
                DataPropertyName = "StartDate",
                HeaderText = "Starts",
                Width = 104,
                MinimumWidth = 92,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None
            };
            colStart.DefaultCellStyle.Format = "MMM dd, yyyy";

            var colEnd = new DataGridViewTextBoxColumn
            {
                Name = "EndDate",
                DataPropertyName = "EndDate",
                HeaderText = "Ends",
                Width = 104,
                MinimumWidth = 92,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None
            };
            colEnd.DefaultCellStyle.Format = "MMM dd, yyyy";

            var colStatus = new DataGridViewTextBoxColumn
            {
                Name = "Status",
                DataPropertyName = "Status",
                HeaderText = "Status",
                Width = 100,
                MinimumWidth = 88,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None
            };
            colStatus.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colStatus.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

            _gridMenuPromos.Columns.AddRange(new DataGridViewColumn[]
            {
                colName, colBundle, colDiscount, colStart, colEnd, colStatus
            });

            _gridMenuPromos.CellFormatting += (s, e) =>
            {
                if (e.RowIndex >= 0 && _gridMenuPromos.Columns[e.ColumnIndex].Name == "DiscountPercent")
                {
                    if (e.Value is decimal d)
                    {
                        e.Value = $"{d:0.##}%";
                        e.FormattingApplied = true;
                    }
                }
            };
            _gridMenuPromos.CellToolTipTextNeeded += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
                {
                    object val = _gridMenuPromos.Rows[e.RowIndex].Cells[e.ColumnIndex].FormattedValue;
                    e.ToolTipText = val != null ? val.ToString() : string.Empty;
                }
            };
            _gridMenuPromos.CellPainting += OnPromosGridCellPainting;
        }

        private static void StyleFlatGrid(DataGridView grid, int rowHeight)
        {
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = ColDivider;
            grid.RowHeadersVisible = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.ReadOnly = true;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.RowTemplate.Height = rowHeight;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 36;
            grid.ShowCellToolTips = true;

            grid.ColumnHeadersDefaultCellStyle.BackColor = ColBlue;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = ColBlue;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 0, 10, 0);

            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.ForeColor = ColNavy;
            grid.DefaultCellStyle.SelectionBackColor = ColSelectedBg;
            grid.DefaultCellStyle.SelectionForeColor = ColNavy;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            grid.DefaultCellStyle.Padding = new Padding(10, 0, 10, 0);

            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.White;
            grid.AlternatingRowsDefaultCellStyle.ForeColor = ColNavy;
            grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = ColSelectedBg;
            grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = ColNavy;
        }

        private void WireEvents()
        {
            _pagerPanel.Paint += (s, e) =>
            {
                using (var pen = new Pen(ColDivider, 1))
                {
                    e.Graphics.DrawLine(pen, 0, 0, _pagerPanel.Width, 0);
                }
            };

            _cboCategoryFilter.SelectedIndexChanged += (s, e) =>
            {
                if (_suppressFilterEvents) return;
                var opt = _cboCategoryFilter.SelectedItem as CategoryOption;
                if (opt == null || opt.Id < 0) _categoryIdFilter = null;
                else _categoryIdFilter = opt.Id;
                _currentPage = 1;
                ApplyFilterAndBind();
            };

            _btnChipActive.Click += (s, e) => { _statusFilter = "Active"; _currentPage = 1; UpdateChipStyles(); ApplyFilterAndBind(); };
            _btnChipArchived.Click += (s, e) => { _statusFilter = "Archived"; _currentPage = 1; UpdateChipStyles(); ApplyFilterAndBind(); };
            _btnChipAll.Click += (s, e) => { _statusFilter = "All"; _currentPage = 1; UpdateChipStyles(); ApplyFilterAndBind(); };

            _btnAddProduct.Click += async (s, e) => await OpenAddDialogAsync();
            _btnEditProduct.Click += async (s, e) => await OpenEditDialogAsync();

            _btnPrevPage.Click += (s, e) =>
            {
                if (_currentPage > 1)
                {
                    _currentPage--;
                    ApplyFilterAndBind();
                }
            };
            _btnNextPage.Click += (s, e) =>
            {
                if (_currentPage < _totalPages)
                {
                    _currentPage++;
                    ApplyFilterAndBind();
                }
            };
        }

        private void UpdateChipStyles()
        {
            StyleChip(_btnChipActive, string.Equals(_statusFilter, "Active", StringComparison.OrdinalIgnoreCase));
            StyleChip(_btnChipArchived, string.Equals(_statusFilter, "Archived", StringComparison.OrdinalIgnoreCase));
            StyleChip(_btnChipAll, string.Equals(_statusFilter, "All", StringComparison.OrdinalIgnoreCase));
        }

        private static void StyleChip(Button btn, bool selected)
        {
            if (selected)
            {
                btn.BackColor = ColBlue;
                btn.ForeColor = Color.White;
                btn.FlatAppearance.BorderColor = ColBlue;
            }
            else
            {
                btn.BackColor = Color.White;
                btn.ForeColor = ColSlate;
                btn.FlatAppearance.BorderColor = ColBorder;
            }
        }

        private ProductItem GetSelectedProduct()
        {
            if (_gridProducts.CurrentRow == null) return null;
            return _gridProducts.CurrentRow.DataBoundItem as ProductItem;
        }

        private void UpdateActionButtonsState()
        {
            var selected = GetSelectedProduct();
            _btnEditProduct.Enabled = _canEdit && selected != null;
        }

        public async Task LoadDataAsync()
        {
            if (_productsService == null) return;
            _lblToast.Visible = false;

            var prodRes = await _productsService.GetAllAsync();
            if (prodRes.Success && prodRes.Data != null)
            {
                _allProducts = prodRes.Data;
            }
            else
            {
                ShowToast(prodRes.FormError ?? "Failed to load products.", isError: true);
            }

            _categories = await _productsService.GetCategoriesAsync();
            BindCategoryFilterDropdown();

            ApplyFilterAndBind();

            var promoRes = await _productsService.GetActiveMenuPromotionsAsync();
            if (promoRes.Success && promoRes.Data != null)
            {
                _activePromos = promoRes.Data;
                bool hasPromos = _activePromos.Count > 0;
                _lblMenuPromosEmpty.Visible = !hasPromos;
                _gridMenuPromos.Visible = hasPromos;
                _gridMenuPromos.DataSource = null;
                if (hasPromos)
                {
                    _gridMenuPromos.DataSource = _activePromos;
                    _gridMenuPromos.ClearSelection();
                }
            }
        }

        private void BindCategoryFilterDropdown()
        {
            _suppressFilterEvents = true;
            try
            {
                int prevId = _categoryIdFilter.HasValue ? _categoryIdFilter.Value : -1;
                _cboCategoryFilter.Items.Clear();
                _cboCategoryFilter.Items.Add(new CategoryOption { Id = -1, Name = "All Categories" });
                int selIdx = 0;
                foreach (var cat in _categories)
                {
                    if (cat == null || cat.Id <= 0) continue;
                    int idx = _cboCategoryFilter.Items.Add(cat);
                    if (cat.Id == prevId) selIdx = idx;
                }

                _cboCategoryFilter.SelectedIndex = selIdx;
            }
            finally
            {
                _suppressFilterEvents = false;
            }
        }

        private void ApplyFilterAndBind()
        {
            if (_productsService == null) return;
            string search = _searchPlaceholderActive ? string.Empty : _txtSearch.Text;
            var filtered = _productsService.FilterAndSortProducts(
                _allProducts,
                search,
                _statusFilter,
                _categoryIdFilter,
                _sortColumn,
                _sortAscending);

            int totalPages;
            int clampedPage;
            int startIdx;
            int endIdx;
            var pageItems = _productsService.GetPage(filtered, _currentPage, PageSize, out totalPages, out clampedPage, out startIdx, out endIdx);
            _currentPage = clampedPage;
            _totalPages = totalPages;

            _lblPageSummary.Text = filtered.Count == 0
                ? "Showing 0 of 0 products"
                : $"Showing {startIdx}–{endIdx} of {filtered.Count} products";
            _lblPageInfo.Text = $"Page {_currentPage} of {_totalPages}";
            _btnPrevPage.Enabled = _currentPage > 1;
            _btnNextPage.Enabled = _currentPage < _totalPages;

            _gridProducts.DataSource = null;
            bool hasRows = pageItems.Count > 0;
            _lblEmptyProducts.Visible = !hasRows;
            _gridProducts.Visible = hasRows;
            if (hasRows)
            {
                _gridProducts.DataSource = pageItems;
                UpdateSortGlyphs();
            }
            UpdateActionButtonsState();
        }

        private void UpdateSortGlyphs()
        {
            foreach (DataGridViewColumn col in _gridProducts.Columns)
            {
                if (string.Equals(col.Name, _sortColumn, StringComparison.OrdinalIgnoreCase))
                {
                    col.HeaderCell.SortGlyphDirection = _sortAscending ? SortOrder.Ascending : SortOrder.Descending;
                }
                else
                {
                    col.HeaderCell.SortGlyphDirection = SortOrder.None;
                }
            }
        }

        private async Task OpenAddDialogAsync()
        {
            using (var dlg = new ProductEditorDialog(_productsService, null, _allProducts, _categories))
            {
                if (dlg.ShowDialog(this.FindForm()) == DialogResult.OK)
                {
                    await LoadDataAsync();
                    ShowToast("Menu product added.", isError: false);
                }
            }
        }

        private async Task OpenEditDialogAsync()
        {
            var prod = GetSelectedProduct();
            if (prod == null) return;

            using (var dlg = new ProductEditorDialog(_productsService, prod, _allProducts, _categories))
            {
                if (dlg.ShowDialog(this.FindForm()) == DialogResult.OK)
                {
                    await LoadDataAsync();
                    ShowToast($"Updated '{prod.ProductName}'.", isError: false);
                }
            }
        }

        private void ShowToast(string message, bool isError)
        {
            _lblToast.Text = message ?? string.Empty;
            if (isError)
            {
                _lblToast.BackColor = Color.FromArgb(254, 242, 242);
                _lblToast.ForeColor = Color.FromArgb(185, 28, 28);
            }
            else
            {
                _lblToast.BackColor = Color.FromArgb(236, 253, 245);
                _lblToast.ForeColor = Color.FromArgb(6, 95, 70);
            }
            _lblToast.Visible = !string.IsNullOrWhiteSpace(message);
        }

        private void OnProductsGridCellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var item = _gridProducts.Rows[e.RowIndex].DataBoundItem as ProductItem;
            if (item == null) return;

            string colName = _gridProducts.Columns[e.ColumnIndex].Name;
            if (colName == "Status")
            {
                e.PaintBackground(e.CellBounds, true);
                bool active = item.IsActive;
                DrawChip(e.Graphics, e.CellBounds, active ? "Active" : "Archived",
                    active ? ColGreenBg : ColGrayBg,
                    active ? ColGreenFg : ColGrayFg,
                    centerAlign: true);
                DrawBottomDivider(e.Graphics, e.CellBounds);
                e.Handled = true;
            }
            else if (colName == "ProductName" && item.HasActivePromo)
            {
                e.PaintBackground(e.CellBounds, true);
                string text = item.ProductName ?? string.Empty;
                int chipW = 54;
                int chipGap = 8;
                int maxTextW = Math.Max(40, e.CellBounds.Width - chipW - chipGap - 20);

                var textRect = new Rectangle(e.CellBounds.X + 10, e.CellBounds.Y, maxTextW, e.CellBounds.Height);
                TextRenderer.DrawText(e.Graphics, text, e.CellStyle.Font, textRect, ColNavy,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

                Size measured = TextRenderer.MeasureText(e.Graphics, text, e.CellStyle.Font, new Size(maxTextW, e.CellBounds.Height),
                    TextFormatFlags.Left | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
                int chipX = e.CellBounds.X + 10 + Math.Min(maxTextW, measured.Width) + 4;
                int chipY = e.CellBounds.Y + (e.CellBounds.Height - 20) / 2;
                DrawPillRect(e.Graphics, new Rectangle(chipX, chipY, chipW, 20), "PROMO", ColPromoBg, ColPromoFg);

                DrawBottomDivider(e.Graphics, e.CellBounds);
                e.Handled = true;
            }
        }

        private void OnPromosGridCellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (_gridMenuPromos.Columns[e.ColumnIndex].Name != "Status") return;

            var promo = _gridMenuPromos.Rows[e.RowIndex].DataBoundItem as PromotionItem;
            if (promo == null) return;

            e.PaintBackground(e.CellBounds, true);
            bool active = promo.Active;
            DrawChip(e.Graphics, e.CellBounds, active ? "Active" : "Archived",
                active ? ColGreenBg : ColGrayBg,
                active ? ColGreenFg : ColGrayFg,
                centerAlign: true);
            DrawBottomDivider(e.Graphics, e.CellBounds);
            e.Handled = true;
        }

        private static void DrawChip(Graphics g, Rectangle cellBounds, string text, Color bg, Color fg, bool centerAlign)
        {
            int pillW = 74;
            int pillH = 22;
            int x = centerAlign
                ? cellBounds.X + (cellBounds.Width - pillW) / 2
                : cellBounds.X + 10;
            int y = cellBounds.Y + (cellBounds.Height - pillH) / 2;
            DrawPillRect(g, new Rectangle(x, y, pillW, pillH), text, bg, fg);
        }

        private static void DrawPillRect(Graphics g, Rectangle rect, string text, Color bg, Color fg)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var path = CreateRoundedRect(rect, 10))
            using (var brush = new SolidBrush(bg))
            {
                g.FillPath(brush, path);
            }
            using (var font = new Font("Segoe UI", 8F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, text, font, rect, fg,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            }
        }

        private static void DrawBottomDivider(Graphics g, Rectangle cellBounds)
        {
            using (var pen = new Pen(ColDivider, 1))
            {
                g.DrawLine(pen, cellBounds.Left, cellBounds.Bottom - 1, cellBounds.Right, cellBounds.Bottom - 1);
            }
        }

        private static GraphicsPath CreateRoundedRect(Rectangle r, int radius)
        {
            var path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
