using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using Farsight.Services;

namespace Farsight
{
    public partial class Form1 : Form
    {
        private readonly LoginService _loginController;
        private readonly UsersService _usersController;
        private readonly TenantsService _tenantsController;
        private readonly ProductsService _productsController;
        private readonly CustomersService _customersController;
        private readonly OrdersService _ordersController;
        private readonly FeedbackService _feedbackController;
        private readonly EmployeesService _employeesController;
        private readonly DashboardService _dashboardController;
        private readonly ReportsService _reportsController;
        private readonly RetentionService _retentionController;
        private readonly PromotionsService _promotionsController;
        private readonly LoyaltyService _loyaltyController = new LoyaltyService();

        // Navigation tracking
        private readonly Dictionary<string, Button> _navButtons = new Dictionary<string, Button>();
        private string _activeScreenKey;

        // Role Views - Admin
        private AdminDashboardView _adminDashboardView;
        private AdminBranchesView _adminBranchesView;
        private AdminEmployeesView _adminEmployeesView;
        private AdminProductPerfView _adminProductPerfView;
        private AdminBranchPerfView _adminBranchPerfView;
        private AdminPromotionsView _adminPromotionsView;
        private AdminReportsView _adminReportsView;
        private RetentionPromotionsView _retentionPromotionsView;

        // Role Views - Manager & Staff Home
        private ManagerDashboardView _managerDashboardView;
        private StaffHomeView _staffHomeView;

        // Shared Restyled CRUD Screens
        private Control _screenTenants;
        private Control _screenUsers;
        private AdminProductsView _adminProductsView;
        private Control _screenCustomers;
        private Control _screenOrders;
        private Control _screenFeedback;

        // Grids
        private DataGridView _gridCompanies;
        private DataGridView _gridUsers;
        private DataGridView _gridCustomers;
        private DataGridView _gridOrders;
        private DataGridView _gridFeedback;
        private DataGridView _gridMyRequests;
        private Panel _myRequestsCard;
        private Label _lblMyRequestsEmpty;
        private Label _lblFeedbackToast;

        // Action Buttons for Role Guards
        private Button _btnAddCompany;
        private Button _btnAddUser;
        private Button _btnAddCustomer;
        private Button _btnEditCustomer;
        private Button _btnDeleteCustomer;
        private Button _btnNewOrder;
        private Button _btnToggleOrderStatus;
        private Button _btnDeleteOrder;
        private Button _btnAddFeedback;
        private Button _btnUpdateFeedback;
        private Button _btnDeleteFeedback;
        private Button _btnRequestLoyaltyPoints;
        private Button _btnCancelMyRequest;
        private Label _lblManageUsersTitle;

        public Form1()
        {
            InitializeComponent();
        }

        public Form1(
            LoginService LoginService,
            UsersService UsersService,
            TenantsService TenantsService,
            ProductsService ProductsService,
            CustomersService CustomersService,
            OrdersService OrdersService,
            FeedbackService FeedbackService,
            EmployeesService EmployeesService,
            DashboardService DashboardService,
            ReportsService ReportsService,
            RetentionService RetentionService,
            PromotionsService PromotionsService) : this()
        {
            _loginController = LoginService;
            _usersController = UsersService;
            _tenantsController = TenantsService;
            _productsController = ProductsService;
            _customersController = CustomersService;
            _ordersController = OrdersService;
            _feedbackController = FeedbackService;
            _employeesController = EmployeesService;
            _dashboardController = DashboardService;
            _reportsController = ReportsService;
            _retentionController = RetentionService;
            _promotionsController = PromotionsService;

            WireShellStylingAndEvents();
            BuildAllScreens();
            ApplyRoleConfiguration();
            this.Shown += async (s, e) => await LoadActiveScreenAsync();
        }

        private void WireShellStylingAndEvents()
        {
            _brandPanel.Paint += (s, e) =>
            {
                using (var pen = new Pen(Theme.SidebarDivider, 1))
                {
                    e.Graphics.DrawLine(pen, 0, _brandPanel.Height - 1, _brandPanel.Width, _brandPanel.Height - 1);
                }
            };
            _sideFooter.Paint += (s, e) =>
            {
                using (var pen = new Pen(Theme.SidebarDivider, 1))
                {
                    e.Graphics.DrawLine(pen, 12, 0, _sideFooter.Width - 12, 0);
                }
            };
            _headerPanel.Paint += (s, e) =>
            {
                using (var pen = new Pen(Theme.CardBorder, 1))
                {
                    e.Graphics.DrawLine(pen, 0, _headerPanel.Height - 1, _headerPanel.Width, _headerPanel.Height - 1);
                }
            };
            _lblPageTitle.UseMnemonic = false;
            _lblPageSubtitle.UseMnemonic = false;
            StyleSidebarUserCard();
            _btnLogout.Click += (s, e) => SwitchActor();
        }

        private void StyleSidebarUserCard()
        {
            ApplyRoundedRegion(_userCard, 12);
            ApplyRoundedRegion(_lblAvatar, _lblAvatar.Width);
            ApplyRoundedRegion(_lblRoleBadge, 8);
            ApplyRoundedRegion(_btnLogout, 8);
        }

        private static void ApplyRoundedRegion(Control control, int radius)
        {
            int d = Math.Max(2, Math.Min(radius, Math.Min(control.Width, control.Height)));
            using (var path = new System.Drawing.Drawing2D.GraphicsPath())
            {
                path.AddArc(0, 0, d, d, 180, 90);
                path.AddArc(control.Width - d, 0, d, d, 270, 90);
                path.AddArc(control.Width - d, control.Height - d, d, d, 0, 90);
                path.AddArc(0, control.Height - d, d, d, 90, 90);
                path.CloseFigure();
                control.Region = new Region(path);
            }
        }

        private static string GetInitials(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName)) return "U";
            var parts = fullName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 1) return parts[0].Substring(0, 1).ToUpperInvariant();
            return (parts[0].Substring(0, 1) + parts[parts.Length - 1].Substring(0, 1)).ToUpperInvariant();
        }

        private void BuildAllScreens()
        {
            _adminDashboardView = new AdminDashboardView(_dashboardController, async (lowest, side, drink) =>
            {
                SelectScreen("Manage Promotion", "Manage Promotion", "Customers, Promotions, Rewards & Activity");
                await _retentionPromotionsView.OpenFromExternalPromoSuggestionAsync(lowest, side, drink);
            });
            _adminBranchesView = new AdminBranchesView(_dashboardController, _usersController);
            _adminEmployeesView = new AdminEmployeesView(_employeesController);
            _adminProductPerfView = new AdminProductPerfView(_reportsController);
            _adminBranchPerfView = new AdminBranchPerfView(_reportsController);
            _adminPromotionsView = new AdminPromotionsView(_promotionsController);
            _adminReportsView = new AdminReportsView(_reportsController);
            _retentionPromotionsView = new RetentionPromotionsView(_retentionController, _promotionsController, _loyaltyController);

            _managerDashboardView = new ManagerDashboardView(_dashboardController, ShowOrderItemsDialog);
            _staffHomeView = new StaffHomeView(_dashboardController, CreateOrderDialogAsync);

            _screenTenants = BuildTenantsScreen();
            _screenUsers = BuildUsersScreen();
            _adminProductsView = new AdminProductsView(_productsController);
            _screenCustomers = BuildCustomersScreen();
            _screenOrders = BuildOrdersScreen();
            _screenFeedback = BuildFeedbackScreen();
        }

        private Control BuildTenantsScreen()
        {
            var card1 = new RoundedCardPanel { Dock = DockStyle.Fill, Padding = new Padding(20, 14, 20, 16) };
            var bar1 = new Panel { Dock = DockStyle.Top, Height = 46, BackColor = Theme.CardWhite };
            var lblComp = new Label { Text = "Registered Tenant Companies", Font = Theme.CardTitleFont, ForeColor = Theme.BodyText, AutoSize = true, Location = new Point(0, 9) };
            _btnAddCompany = new Button { Text = "Register Company", Size = new Size(150, 34), Location = new Point(250, 5) };
            Theme.ApplyPrimaryButton(_btnAddCompany);
            _btnAddCompany.Click += async (s, e) => await AddCompanyDialogAsync();
            var btnRef1 = new Button { Text = "Refresh", Size = new Size(94, 34), Location = new Point(410, 5) };
            Theme.ApplySecondaryButton(btnRef1);
            btnRef1.Click += async (s, e) => await LoadTenantsAsync();
            bar1.Controls.AddRange(new Control[] { lblComp, _btnAddCompany, btnRef1 });

            _gridCompanies = new DataGridView { Dock = DockStyle.Fill };
            Theme.ApplyGridTheme(_gridCompanies);
            card1.Controls.Add(_gridCompanies);
            card1.Controls.Add(bar1);

            return card1;
        }

        private Control BuildUsersScreen()
        {
            var card = new RoundedCardPanel { Dock = DockStyle.Fill, Padding = new Padding(20, 16, 20, 16) };
            var bar = new Panel { Dock = DockStyle.Top, Height = 48, BackColor = Theme.CardWhite };

            _lblManageUsersTitle = new Label { Text = "Manage Tenants", Font = Theme.CardTitleFont, ForeColor = Theme.BodyText, AutoSize = true, Location = new Point(0, 9) };
            _btnAddUser = new Button { Text = "Create Tenant Owner", Size = new Size(168, 34), Location = new Point(220, 5) };
            Theme.ApplyPrimaryButton(_btnAddUser);
            _btnAddUser.Click += async (s, e) => await AddUserDialogAsync();

            var btnRef = new Button { Text = "Refresh", Size = new Size(94, 34), Location = new Point(398, 5) };
            Theme.ApplySecondaryButton(btnRef);
            btnRef.Click += async (s, e) => await LoadUsersAsync();

            bar.Controls.AddRange(new Control[] { _lblManageUsersTitle, _btnAddUser, btnRef });

            _gridUsers = new DataGridView { Dock = DockStyle.Fill };
            Theme.ApplyGridTheme(_gridUsers);

            card.Controls.Add(_gridUsers);
            card.Controls.Add(bar);
            return card;
        }

        private Control BuildCustomersScreen()
        {
            var card = new RoundedCardPanel { Dock = DockStyle.Fill, Padding = new Padding(20, 16, 20, 16) };
            var bar = new Panel { Dock = DockStyle.Top, Height = 48, BackColor = Theme.CardWhite };

            _btnAddCustomer = new Button { Text = "Add Customer", Size = new Size(132, 34), Location = new Point(0, 5) };
            Theme.ApplyPrimaryButton(_btnAddCustomer);
            _btnAddCustomer.Click += async (s, e) => await AddCustomerDialogAsync();

            _btnEditCustomer = new Button { Text = "Edit Customer", Size = new Size(126, 34), Location = new Point(142, 5) };
            Theme.ApplySecondaryButton(_btnEditCustomer);
            _btnEditCustomer.Click += async (s, e) => await EditCustomerDialogAsync();

            _btnDeleteCustomer = new Button { Text = "Archive Customer", Size = new Size(142, 34), Location = new Point(278, 5) };
            Theme.ApplyDangerButton(_btnDeleteCustomer);
            _btnDeleteCustomer.Click += async (s, e) => await DeleteCustomerAsync();

            var btnRef = new Button { Text = "Refresh", Size = new Size(94, 34), Location = new Point(422, 5) };
            Theme.ApplySecondaryButton(btnRef);
            btnRef.Click += async (s, e) => await LoadCustomersAsync();

            bar.Controls.AddRange(new Control[] { _btnAddCustomer, _btnEditCustomer, _btnDeleteCustomer, btnRef });

            _gridCustomers = new DataGridView { Dock = DockStyle.Fill };
            Theme.ApplyGridTheme(_gridCustomers);

            card.Controls.Add(_gridCustomers);
            card.Controls.Add(bar);
            return card;
        }

        private Control BuildOrdersScreen()
        {
            var card = new RoundedCardPanel { Dock = DockStyle.Fill, Padding = new Padding(20, 16, 20, 16) };
            var bar = new Panel { Dock = DockStyle.Top, Height = 48, BackColor = Theme.CardWhite };

            _btnNewOrder = new Button { Text = "New Order", Size = new Size(120, 34), Location = new Point(0, 5) };
            Theme.ApplyPrimaryButton(_btnNewOrder);
            _btnNewOrder.Click += async (s, e) => await CreateOrderDialogAsync();

            _btnToggleOrderStatus = new Button { Text = "Toggle Status", Size = new Size(120, 34), Location = new Point(130, 5) };
            Theme.ApplySecondaryButton(_btnToggleOrderStatus);
            _btnToggleOrderStatus.Click += async (s, e) => await ToggleOrderStatusAsync();

            _btnDeleteOrder = new Button { Text = "Archive Order", Size = new Size(128, 34), Location = new Point(260, 5) };
            Theme.ApplyDangerButton(_btnDeleteOrder);
            _btnDeleteOrder.Click += async (s, e) => await DeleteOrderAsync();

            var btnRef = new Button { Text = "Refresh", Size = new Size(94, 34), Location = new Point(390, 5) };
            Theme.ApplySecondaryButton(btnRef);
            btnRef.Click += async (s, e) => await LoadOrdersAsync();

            bar.Controls.AddRange(new Control[] { _btnNewOrder, _btnToggleOrderStatus, _btnDeleteOrder, btnRef });

            _gridOrders = new DataGridView { Dock = DockStyle.Fill };
            Theme.ApplyGridTheme(_gridOrders);

            card.Controls.Add(_gridOrders);
            card.Controls.Add(bar);
            return card;
        }

        private Control BuildFeedbackScreen()
        {
            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = Theme.PageBackground
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 14));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 210));

            var card = new RoundedCardPanel { Dock = DockStyle.Fill, Padding = new Padding(20, 16, 20, 16) };
            var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 46, BackColor = Theme.CardWhite, WrapContents = false };

            _btnAddFeedback = new Button { Text = "Submit Feedback", UseMnemonic = false, Size = new Size(140, 34), Margin = new Padding(0, 4, 8, 0) };
            Theme.ApplyPrimaryButton(_btnAddFeedback);
            _btnAddFeedback.Click += async (s, e) => await AddFeedbackDialogAsync();

            _btnUpdateFeedback = new Button { Text = "Resolve / Update", UseMnemonic = false, Size = new Size(134, 34), Margin = new Padding(0, 4, 8, 0) };
            Theme.ApplySecondaryButton(_btnUpdateFeedback);
            _btnUpdateFeedback.Click += async (s, e) => await UpdateFeedbackDialogAsync();

            _btnRequestLoyaltyPoints = new Button
            {
                Text = "Request loyalty points",
                UseMnemonic = false,
                Size = new Size(168, 34),
                Margin = new Padding(0, 4, 8, 0),
                BackColor = Color.FromArgb(194, 65, 12),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Enabled = false,
                Visible = false
            };
            _btnRequestLoyaltyPoints.FlatAppearance.BorderSize = 0;
            _btnRequestLoyaltyPoints.Click += async (s, e) => await RequestLoyaltyPointsDialogAsync();

            _btnDeleteFeedback = new Button { Text = "Archive Feedback", UseMnemonic = false, Size = new Size(138, 34), Margin = new Padding(0, 4, 8, 0) };
            Theme.ApplyDangerButton(_btnDeleteFeedback);
            _btnDeleteFeedback.Click += async (s, e) => await DeleteFeedbackAsync();

            var btnRef = new Button { Text = "Refresh", UseMnemonic = false, Size = new Size(88, 34), Margin = new Padding(0, 4, 0, 0) };
            Theme.ApplySecondaryButton(btnRef);
            btnRef.Click += async (s, e) => await LoadFeedbackAsync();

            bar.Controls.AddRange(new Control[] { _btnAddFeedback, _btnUpdateFeedback, _btnRequestLoyaltyPoints, _btnDeleteFeedback, btnRef });

            _lblFeedbackToast = new Label
            {
                Dock = DockStyle.Top,
                Height = 28,
                BackColor = Color.FromArgb(236, 253, 245),
                ForeColor = Color.FromArgb(6, 95, 70),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 10, 0),
                UseMnemonic = false,
                Visible = false
            };

            _gridFeedback = new DataGridView { Dock = DockStyle.Fill };
            Theme.ApplyGridTheme(_gridFeedback);
            _gridFeedback.SelectionChanged += (s, e) => UpdateFeedbackLoyaltyButtonState();
            _gridFeedback.CellClick += (s, e) => UpdateFeedbackLoyaltyButtonState();
            _gridFeedback.DataBindingComplete += (s, e) => UpdateFeedbackLoyaltyButtonState();

            card.Controls.Add(_gridFeedback);
            card.Controls.Add(_lblFeedbackToast);
            card.Controls.Add(bar);
            root.Controls.Add(card, 0, 0);

            _myRequestsCard = new RoundedCardPanel { Dock = DockStyle.Fill, Padding = new Padding(20, 12, 20, 12), Visible = false };
            var reqBar = new Panel { Dock = DockStyle.Top, Height = 36, BackColor = Theme.CardWhite };
            var lblMyReqTitle = new Label
            {
                Text = "My Loyalty Point Requests",
                UseMnemonic = false,
                Font = Theme.CardTitleFont,
                ForeColor = Theme.BodyText,
                AutoSize = true,
                Location = new Point(0, 6)
            };
            _btnCancelMyRequest = new Button
            {
                Text = "Cancel Request",
                UseMnemonic = false,
                Size = new Size(124, 30),
                Dock = DockStyle.Right,
                Enabled = false
            };
            Theme.ApplyDangerButton(_btnCancelMyRequest);
            _btnCancelMyRequest.Click += async (s, e) => await CancelSelectedMyRequestAsync();
            reqBar.Controls.Add(lblMyReqTitle);
            reqBar.Controls.Add(_btnCancelMyRequest);

            _lblMyRequestsEmpty = new Label
            {
                Text = "No loyalty point requests submitted yet.",
                UseMnemonic = false,
                Font = Theme.SmallFont,
                ForeColor = Theme.MutedText,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Visible = false
            };

            _gridMyRequests = new DataGridView { Dock = DockStyle.Fill };
            Theme.ApplyGridTheme(_gridMyRequests);
            _gridMyRequests.AutoGenerateColumns = false;
            _gridMyRequests.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { Name = "CustomerName", DataPropertyName = "CustomerName", HeaderText = "Customer", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, FillWeight = 22, MinimumWidth = 120 },
                new DataGridViewTextBoxColumn { Name = "FeedbackType", DataPropertyName = "FeedbackType", HeaderText = "Feedback Type", Width = 110, AutoSizeMode = DataGridViewAutoSizeColumnMode.None },
                new DataGridViewTextBoxColumn { Name = "Points", DataPropertyName = "Points", HeaderText = "Points", Width = 72, AutoSizeMode = DataGridViewAutoSizeColumnMode.None },
                new DataGridViewTextBoxColumn { Name = "Reason", DataPropertyName = "Reason", HeaderText = "Reason", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, FillWeight = 30, MinimumWidth = 150 },
                new DataGridViewTextBoxColumn { Name = "CreatedDateText", DataPropertyName = "CreatedDateText", HeaderText = "Date", Width = 100, AutoSizeMode = DataGridViewAutoSizeColumnMode.None },
                new DataGridViewTextBoxColumn { Name = "Status", DataPropertyName = "Status", HeaderText = "Status", Width = 92, AutoSizeMode = DataGridViewAutoSizeColumnMode.None },
                new DataGridViewTextBoxColumn { Name = "ReviewNote", DataPropertyName = "ReviewNote", HeaderText = "Review Note", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, FillWeight = 26, MinimumWidth = 130 }
            });
            _gridMyRequests.SelectionChanged += (s, e) => UpdateCancelMyRequestButtonState();

            _myRequestsCard.Controls.Add(_gridMyRequests);
            _myRequestsCard.Controls.Add(_lblMyRequestsEmpty);
            _myRequestsCard.Controls.Add(reqBar);
            root.Controls.Add(_myRequestsCard, 0, 2);

            return root;
        }

        private void UpdateFeedbackLoyaltyButtonState()
        {
            if (_btnRequestLoyaltyPoints == null) return;
            var fb = _gridFeedback?.CurrentRow?.DataBoundItem as FeedbackItem;
            bool canReq = _loyaltyController.CanManagerRequestForFeedback(fb);
            _btnRequestLoyaltyPoints.Enabled = canReq;
            _btnRequestLoyaltyPoints.BackColor = canReq
                ? Color.FromArgb(194, 65, 12)
                : Color.FromArgb(214, 203, 190);
        }

        private void UpdateCancelMyRequestButtonState()
        {
            if (_btnCancelMyRequest == null) return;
            var req = _gridMyRequests?.CurrentRow?.DataBoundItem as LoyaltyPointRequestItem;
            _btnCancelMyRequest.Enabled = req != null && string.Equals(req.Status, "Pending", StringComparison.OrdinalIgnoreCase);
        }

        private async Task RequestLoyaltyPointsDialogAsync()
        {
            var fb = _gridFeedback?.CurrentRow?.DataBoundItem as FeedbackItem;
            if (!_loyaltyController.CanManagerRequestForFeedback(fb)) return;

            using (var dlg = new LoyaltyPointRequestDialog(_loyaltyController, fb))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    _lblFeedbackToast.Text = dlg.ResultMessage ?? "Loyalty point request submitted.";
                    _lblFeedbackToast.Visible = true;
                    await LoadFeedbackAsync();
                }
            }
        }

        private async Task CancelSelectedMyRequestAsync()
        {
            var req = _gridMyRequests?.CurrentRow?.DataBoundItem as LoyaltyPointRequestItem;
            if (req == null || !string.Equals(req.Status, "Pending", StringComparison.OrdinalIgnoreCase)) return;

            using (var confirm = new ConfirmActionDialog(
                "LOYALTY REQUEST",
                "Cancel Request",
                $"Cancel your pending request for {req.Points} points to {req.CustomerName}?",
                "Cancel Request"))
            {
                if (confirm.ShowDialog(this) != DialogResult.OK) return;
            }

            var res = await _loyaltyController.CancelMyRequestAsync(req.RequestId);
            if (res.Success)
            {
                _lblFeedbackToast.Text = "Pending loyalty point request cancelled.";
                _lblFeedbackToast.Visible = true;
                await LoadFeedbackAsync();
            }
            else
            {
                MessageBox.Show(res.FormError, "Cancel Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ApplyRoleConfiguration()
        {
            var cfg = _usersController.GetSessionConfiguration();
            if (cfg == null) return;

            _lblRoleBadge.Text = cfg.RoleBadgeText;
            _lblRoleBadge.BackColor = Theme.SidebarAccent;
            _lblAvatar.Text = GetInitials(cfg.FullName);
            _lblSideUser.Text = cfg.FullName;
            _lblSideCompany.Text = cfg.CompanyDisplayName;

            _gridUsers.CellDoubleClick -= OnSuperAdminTenantDoubleClick;
            _gridOrders.CellDoubleClick -= OnManagerOrderDoubleClick;

            _navListPanel.Controls.Clear();
            _navButtons.Clear();

            if (cfg.IsSuperAdmin)
            {
                _lblManageUsersTitle.Text = cfg.ManageUsersTitle;
                _btnAddUser.Text = cfg.AddUserButtonText;
                _gridUsers.CellDoubleClick += OnSuperAdminTenantDoubleClick;
            }
            else if (cfg.IsManager)
            {
                _gridOrders.CellDoubleClick += OnManagerOrderDoubleClick;
            }

            foreach (var item in cfg.NavItems)
            {
                AddNavItem(item.Key, item.PageTitle, item.PageSubtitle);
            }

            _adminProductsView.ConfigurePermissions(cfg.CanAddProduct, cfg.CanEditProduct, cfg.CanDeleteProduct);

            _btnAddCustomer.Visible = cfg.CanAddCustomer;
            _btnEditCustomer.Visible = cfg.CanEditCustomer;
            _btnDeleteCustomer.Visible = cfg.CanDeleteCustomer;

            _btnNewOrder.Visible = cfg.CanCreateOrder;
            _btnToggleOrderStatus.Visible = cfg.CanToggleOrderStatus;
            _btnDeleteOrder.Visible = cfg.CanDeleteOrder;

            _btnAddFeedback.Visible = cfg.CanAddFeedback;
            _btnUpdateFeedback.Visible = cfg.CanUpdateFeedback;
            _btnDeleteFeedback.Visible = cfg.CanDeleteFeedback;
            _btnRequestLoyaltyPoints.Visible = cfg.IsManager;
            _myRequestsCard.Visible = cfg.IsManager;

            if (cfg.DefaultScreen != null)
            {
                SelectScreen(cfg.DefaultScreen.Key, cfg.DefaultScreen.PageTitle, cfg.DefaultScreen.PageSubtitle);
            }
        }

        private void AddNavItem(string key, string pageTitle, string pageSubtitle)
        {
            var btn = new Button
            {
                Text = key,
                UseMnemonic = false,
                Dock = DockStyle.Top,
                Height = 42,
                Margin = new Padding(0, 2, 0, 2)
            };
            Theme.StyleSidebarButton(btn, false);
            btn.Click += async (s, e) =>
            {
                SelectScreen(key, pageTitle, pageSubtitle);
                await LoadActiveScreenAsync();
            };

            _navListPanel.Controls.Add(btn);
            btn.BringToFront();
            _navButtons[key] = btn;
        }

        private void SelectScreen(string key, string pageTitle, string pageSubtitle)
        {
            _activeScreenKey = key;
            _lblPageTitle.Text = pageTitle;
            _lblPageSubtitle.Text = pageSubtitle;

            foreach (var kv in _navButtons)
            {
                Theme.StyleSidebarButton(kv.Value, string.Equals(kv.Key, key, StringComparison.Ordinal));
            }

            Control target = ResolveScreenControl(key);
            if (target != null)
            {
                _contentPanel.Controls.Clear();
                target.Dock = DockStyle.Fill;
                _contentPanel.Controls.Add(target);
            }
        }

        private Control ResolveScreenControl(string key)
        {
            switch (key)
            {
                case "Dashboard":
                    return _usersController.IsCurrentUserAdmin() ? (Control)_adminDashboardView : _managerDashboardView;
                case "Home":
                    return _staffHomeView;
                case "Branches":
                    return _adminBranchesView;
                case "Manage Account":
                    return _adminEmployeesView;
                case "Product Performance":
                    return _adminProductPerfView;
                case "Branch Performance":
                    return _adminBranchPerfView;
                case "Active Promotions":
                case "Promotions":
                    return _adminPromotionsView;
                case "Manage Promotion":
                case "Retention & Promotions":
                case "Retention":
                    return _retentionPromotionsView;
                case "Reports":
                    return _adminReportsView;
                case "Tenant Companies":
                    return _screenTenants;
                case "Manage Tenants":
                    return _screenUsers;
                case "Menu & Products":
                    return _adminProductsView;
                case "Customer Profiles":
                    return _screenCustomers;
                case "Manage Sales History":
                case "Orders & Transactions":
                    return _screenOrders;
                case "Feedback & Inquiries":
                    return _screenFeedback;
                default:
                    return _adminDashboardView;
            }
        }

        private async Task LoadActiveScreenAsync()
        {
            if (string.IsNullOrEmpty(_activeScreenKey)) return;

            switch (_activeScreenKey)
            {
                case "Dashboard":
                    if (_usersController.IsCurrentUserAdmin()) await _adminDashboardView.LoadDataAsync();
                    else await _managerDashboardView.LoadDataAsync();
                    break;
                case "Home":
                    await _staffHomeView.LoadDataAsync();
                    break;
                case "Branches":
                    await _adminBranchesView.LoadDataAsync();
                    break;
                case "Manage Account":
                    await _adminEmployeesView.LoadDataAsync();
                    break;
                case "Product Performance":
                    await _adminProductPerfView.LoadDataAsync();
                    break;
                case "Branch Performance":
                    await _adminBranchPerfView.LoadDataAsync();
                    break;
                case "Active Promotions":
                case "Promotions":
                    await _adminPromotionsView.LoadDataAsync();
                    break;
                case "Manage Promotion":
                case "Retention & Promotions":
                case "Retention":
                    await _retentionPromotionsView.LoadDataAsync();
                    break;
                case "Reports":
                    await _adminReportsView.LoadDataAsync();
                    break;
                case "Tenant Companies":
                    await LoadTenantsAsync();
                    break;
                case "Manage Tenants":
                    await LoadUsersAsync();
                    break;
                case "Menu & Products":
                    await _adminProductsView.LoadDataAsync();
                    break;
                case "Customer Profiles":
                    await LoadCustomersAsync();
                    break;
                case "Manage Sales History":
                case "Orders & Transactions":
                    await LoadOrdersAsync();
                    break;
                case "Feedback & Inquiries":
                    await LoadFeedbackAsync();
                    break;
            }
        }

        // ================= Double-Click Handlers =================

        private async void OnSuperAdminTenantDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (_gridUsers.Rows[e.RowIndex].DataBoundItem is TenantOverviewItem tenant)
            {
                using (var dlg = new TenantDetailsDialog(_tenantsController, tenant.CompanyId))
                {
                    if (dlg.ShowDialog(this) == DialogResult.OK)
                    {
                        await LoadUsersAsync();
                    }
                }
            }
        }

        private void OnManagerOrderDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (_gridOrders.Rows[e.RowIndex].DataBoundItem is OrderItem ord)
            {
                ShowOrderItemsDialog(ord);
            }
        }

        private void ShowOrderItemsDialog(OrderItem ord)
        {
            if (ord == null) return;
            using (var dlg = new Form())
            {
                dlg.Text = $"Order Items — {ord.OrderCode}";
                dlg.Size = new Size(560, 420);
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;
                dlg.BackColor = Theme.CardWhite;
                dlg.Font = Theme.BodyFont;

                var header = new Panel { Dock = DockStyle.Top, Height = 54, BackColor = Theme.PrimaryBlue };
                var lblTitle = new Label
                {
                    Text = $"  Order: {ord.OrderCode}   |   {ord.CustomerName}   |   ₱{ord.TotalAmount:N2}",
                    ForeColor = Color.White,
                    Font = Theme.BodyBoldFont,
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleLeft
                };
                header.Controls.Add(lblTitle);
                dlg.Controls.Add(header);

                var grid = new DataGridView { Dock = DockStyle.Fill };
                Theme.ApplyGridTheme(grid);

                if (ord.Items != null && ord.Items.Count > 0)
                {
                    grid.DataSource = ord.Items;
                    dlg.Controls.Add(grid);
                    grid.BringToFront();
                }
                else
                {
                    var noDataLbl = new Label
                    {
                        Text = "No item details available for this order.",
                        Dock = DockStyle.Fill,
                        TextAlign = ContentAlignment.MiddleCenter,
                        ForeColor = Theme.SecondaryText
                    };
                    dlg.Controls.Add(noDataLbl);
                    noDataLbl.BringToFront();
                }

                var footer = new Panel { Dock = DockStyle.Bottom, Height = 54, BackColor = Theme.RowAltColor, Padding = new Padding(12, 10, 16, 10) };
                var btnClose = new Button { Text = "Close", Size = new Size(96, 34), Location = new Point(436, 10), Anchor = AnchorStyles.Top | AnchorStyles.Right };
                Theme.ApplySecondaryButton(btnClose);
                btnClose.Click += (s, ev) => dlg.Close();
                footer.Controls.Add(btnClose);
                dlg.Controls.Add(footer);
                dlg.CancelButton = btnClose;

                dlg.ShowDialog(this);
            }
        }

        // ================= Data Loaders =================

        private async Task LoadTenantsAsync()
        {
            var res = await _tenantsController.GetCompaniesAndDatabasesAsync();
            if (res.Success)
            {
                _gridCompanies.DataSource = res.Data.Companies;
            }
            else
            {
                MessageBox.Show(res.FormError, "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async Task LoadUsersAsync()
        {
            if (_usersController.IsCurrentUserSuperAdmin())
            {
                var res = await _usersController.GetManageTenantsAsync();
                if (res.Success) _gridUsers.DataSource = res.Data;
                else MessageBox.Show(res.FormError, "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                var res = await _usersController.GetUsersAsync();
                if (res.Success) _gridUsers.DataSource = res.Data;
                else MessageBox.Show(res.FormError, "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async Task LoadCustomersAsync()
        {
            var res = await _customersController.GetAllAsync();
            if (res.Success) _gridCustomers.DataSource = res.Data;
            else MessageBox.Show(res.FormError, "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private async Task LoadOrdersAsync()
        {
            var res = await _ordersController.GetAllAsync();
            if (res.Success) _gridOrders.DataSource = res.Data;
            else MessageBox.Show(res.FormError, "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private async Task LoadFeedbackAsync()
        {
            var res = await _feedbackController.GetAllAsync();
            if (res.Success)
            {
                _gridFeedback.DataSource = null;
                _gridFeedback.DataSource = res.Data;
                UpdateFeedbackLoyaltyButtonState();
            }
            else
            {
                MessageBox.Show(res.FormError, "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            if (_loyaltyController.IsCurrentUserManager())
            {
                var myRes = await _loyaltyController.GetMyRequestsAsync();
                if (myRes.Success && myRes.Data != null)
                {
                    bool hasRows = myRes.Data.Count > 0;
                    _lblMyRequestsEmpty.Visible = !hasRows;
                    _gridMyRequests.Visible = hasRows;
                    _gridMyRequests.DataSource = null;
                    if (hasRows) _gridMyRequests.DataSource = myRes.Data;
                    UpdateCancelMyRequestButtonState();
                }
            }
        }

        // ================= Action Dialogs =================

        private async Task AddCompanyDialogAsync()
        {
            using (var modal = new RecordModalForm("Register Company", "Create company, owner account, and database routing in one step"))
            {
                modal.AddTextBox("name", "Company Name:", placeholder: "e.g. Burger Queen Franchise");
                modal.AddTextBox("code", "Company Code:", placeholder: "e.g. COMP003");
                modal.AddTextBox("ownerName", "Owner Full Name:", placeholder: "e.g. Jane Queen");
                modal.AddTextBox("ownerEmail", "Owner Email Address:", placeholder: "e.g. owner@burgerqueen.com");
                modal.AddTextBox("ownerPass", "Temporary Password:", isPassword: true, placeholder: "Minimum 6 characters");
                modal.AddTextBox("phone", "Contact Phone:", placeholder: "e.g. 09171234567");
                modal.AddTextBox("address", "Address:", placeholder: "e.g. 123 Franchise Ave");
                modal.AddComboBox("plan", "Subscription Plan:", new[] { "Standard", "Basic", "Premium", "Enterprise" }, "Standard");

                modal.OnSubmitAsync = m => _tenantsController.RegisterCompanyAsync(
                    m.GetString("name"),
                    m.GetString("code"),
                    m.GetString("ownerName"),
                    m.GetString("ownerEmail"),
                    m.GetString("ownerPass"),
                    m.GetString("phone"),
                    m.GetString("address"),
                    m.GetString("plan"));

                if (modal.ShowDialog(this) == DialogResult.OK)
                {
                    await LoadTenantsAsync();
                }
            }
        }

        private async Task AddUserDialogAsync()
        {
            if (_usersController.IsCurrentUserSuperAdmin())
            {
                var companyChoices = await _tenantsController.GetCompanyChoicesAsync();

                using (var modal = new RecordModalForm("Create Tenant Owner", "Assign an Admin (Owner) to a franchise company"))
                {
                    modal.AddTextBox("name", "Owner Full Name:", placeholder: "e.g. Franchise Owner");
                    modal.AddTextBox("email", "Owner Email Address:", placeholder: "e.g. owner@franchise.com");
                    modal.AddTextBox("password", "Password:", isPassword: true, placeholder: "Minimum 6 characters");
                    modal.AddComboBox("company", "Tenant Company:", companyChoices, allowFreeText: true);

                    modal.OnSubmitAsync = m => _usersController.CreateTenantOwnerAsync(
                        m.GetString("name"),
                        m.GetString("email"),
                        m.GetString("password"),
                        m.GetString("company"));

                    if (modal.ShowDialog(this) == DialogResult.OK)
                    {
                        await LoadUsersAsync();
                    }
                }
            }
            else
            {
                using (var modal = new RecordModalForm("Create User", "Add a Manager or Staff member to your company"))
                {
                    modal.AddTextBox("name", "Full Name:", placeholder: "e.g. Marco Cruz");
                    modal.AddTextBox("email", "Email Address:", placeholder: "e.g. staff@farsight.com");
                    modal.AddTextBox("password", "Password:", isPassword: true, placeholder: "Minimum 6 characters");
                    modal.AddComboBox("role", "Role:", new[] { "Staff", "Manager" }, "Staff");

                    modal.OnSubmitAsync = m => _usersController.CreateCompanyUserAsync(
                        m.GetString("name"),
                        m.GetString("email"),
                        m.GetString("password"),
                        m.GetString("role"));

                    if (modal.ShowDialog(this) == DialogResult.OK)
                    {
                        await LoadUsersAsync();
                    }
                }
            }
        }

        private async Task AddCustomerDialogAsync()
        {
            using (var modal = new RecordModalForm("Add Customer Profile", "Register customer for ordering, loyalty points, and inquiries"))
            {
                modal.AddTextBox("name", "Customer Name:", defaultValue: "", placeholder: "e.g. Maria Santos");
                modal.AddTextBox("phone", "Contact Number:", defaultValue: "", placeholder: "e.g. 09181234567");
                modal.AddTextBox("email", "Email Address:", defaultValue: "", placeholder: "e.g. maria@example.com");
                modal.AddTextBox("address", "Delivery Address:", defaultValue: "", placeholder: "e.g. Davao City");

                modal.OnSubmitAsync = m => _customersController.CreateAsync(
                    m.GetString("name"),
                    m.GetString("phone"),
                    m.GetString("email"),
                    m.GetString("address"));

                if (modal.ShowDialog(this) == DialogResult.OK)
                {
                    await LoadCustomersAsync();
                }
            }
        }

        private async Task EditCustomerDialogAsync()
        {
            if (_gridCustomers.CurrentRow?.DataBoundItem is CustomerItem cust)
            {
                using (var modal = new RecordModalForm("Edit Customer Profile", $"Update details for {cust.CustomerName}"))
                {
                    modal.AddTextBox("name", "Customer Name *", cust.CustomerName, placeholder: "e.g. Maria Santos");
                    modal.AddTextBox("phone", "Contact Number", cust.ContactNumber, placeholder: "e.g. 09181234567");
                    modal.AddTextBox("email", "Email Address", cust.EmailAddress, placeholder: "e.g. maria@example.com");
                    modal.AddTextBox("address", "Delivery Address", cust.Address, placeholder: "e.g. Davao City");

                    modal.OnSubmitAsync = m => _customersController.UpdateAsync(
                        cust.CustomerId,
                        m.GetString("name"),
                        m.GetString("phone"),
                        m.GetString("email"),
                        m.GetString("address"),
                        cust.IsActive);

                    if (modal.ShowDialog(this) == DialogResult.OK)
                    {
                        await LoadCustomersAsync();
                    }
                }
            }
        }

        private async Task DeleteCustomerAsync()
        {
            if (_gridCustomers.CurrentRow?.DataBoundItem is CustomerItem cust)
            {
                if (MessageBox.Show($"Are you sure you want to archive customer '{cust.CustomerName}'?", "Confirm Archive", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    var res = await _customersController.DeleteAsync(cust.CustomerId);
                    if (res.Success) await LoadCustomersAsync();
                    else MessageBox.Show(res.FormError, "Action Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private async Task CreateOrderDialogAsync()
        {
            var data = await _ordersController.GetOrderDialogDataAsync();

            using (var dlg = new CreateOrderDialog(_ordersController, data))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    if (_activeScreenKey == "Orders & Transactions")
                    {
                        await LoadOrdersAsync();
                    }
                }
            }
        }

        private async Task ToggleOrderStatusAsync()
        {
            if (_gridOrders.CurrentRow?.DataBoundItem is OrderItem ord)
            {
                var res = await _ordersController.ToggleStatusAsync(ord.CustomerOrderId, ord.IsActive);
                if (res.Success) await LoadOrdersAsync();
                else MessageBox.Show(res.FormError, "Action Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async Task DeleteOrderAsync()
        {
            if (_gridOrders.CurrentRow?.DataBoundItem is OrderItem ord)
            {
                if (MessageBox.Show($"Are you sure you want to archive order '{ord.OrderCode}'?", "Confirm Archive", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    var res = await _ordersController.DeleteAsync(ord.CustomerOrderId);
                    if (res.Success) await LoadOrdersAsync();
                    else MessageBox.Show(res.FormError, "Action Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private async Task AddFeedbackDialogAsync()
        {
            var customerChoices = await _feedbackController.GetCustomerChoicesAsync();

            using (var modal = new RecordModalForm("Submit Customer Feedback", "Log customer comment, complaint, or inquiry"))
            {
                modal.AddComboBox("customer", "Customer (Select or type ID):", customerChoices, allowFreeText: true);
                modal.AddComboBox("type", "Feedback Type:", new[] { "Feedback", "Complaint", "Inquiry" });
                modal.AddTextBox("subject", "Subject:", placeholder: "e.g. Food Quality & Service");
                modal.AddTextBox("comments", "Comments / Remarks:", isMultiline: true, placeholder: "Enter customer comments");
                modal.AddComboBox("rating", "Rating (1 to 5 Stars):", new object[] { 5, 4, 3, 2, 1 }, 5);

                modal.OnSubmitAsync = m => _feedbackController.CreateAsync(
                    m.GetString("customer"),
                    m.GetString("type"),
                    m.GetString("subject"),
                    m.GetString("comments"),
                    m.GetString("rating"));

                if (modal.ShowDialog(this) == DialogResult.OK)
                {
                    await LoadFeedbackAsync();
                }
            }
        }

        private async Task UpdateFeedbackDialogAsync()
        {
            if (_gridFeedback.CurrentRow?.DataBoundItem is FeedbackItem fb)
            {
                using (var modal = new RecordModalForm("Resolve / Update Feedback", $"Update Feedback #{fb.FeedbackId}"))
                {
                    modal.AddComboBox("status", "Resolution Status:", new[] { "Open", "InReview", "Resolved" }, fb.Status);
                    modal.AddComboBox("rating", "Rating:", new object[] { 5, 4, 3, 2, 1 }, fb.Rating ?? 5);
                    modal.AddTextBox("comments", "Resolution Remarks:", fb.Comments ?? "", isMultiline: true, placeholder: "Enter resolution remarks");

                    modal.OnSubmitAsync = m => _feedbackController.UpdateAsync(
                        fb.FeedbackId,
                        m.GetString("status"),
                        m.GetString("comments"),
                        m.GetString("rating"));

                    if (modal.ShowDialog(this) == DialogResult.OK)
                    {
                        await LoadFeedbackAsync();
                    }
                }
            }
        }

        private async Task DeleteFeedbackAsync()
        {
            if (_gridFeedback.CurrentRow?.DataBoundItem is FeedbackItem fb)
            {
                if (MessageBox.Show($"Are you sure you want to archive feedback #{fb.FeedbackId}?", "Confirm Archive", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    var res = await _feedbackController.DeleteAsync(fb.FeedbackId);
                    if (res.Success) await LoadFeedbackAsync();
                    else MessageBox.Show(res.FormError, "Action Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void SwitchActor()
        {
            using (var login = new LoginForm(_loginController))
            {
                if (login.ShowDialog(this) == DialogResult.OK)
                {
                    ApplyRoleConfiguration();
                    _ = LoadActiveScreenAsync();
                }
            }
        }
    }
}
