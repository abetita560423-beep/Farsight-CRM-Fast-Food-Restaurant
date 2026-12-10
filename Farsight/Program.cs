using System;
using System.Windows.Forms;
using Farsight.Services;

namespace Farsight
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var LoginService = new LoginService();
            var UsersService = new UsersService();
            var TenantsService = new TenantsService();
            var ProductsService = new ProductsService();
            var CustomersService = new CustomersService();
            var OrdersService = new OrdersService();
            var FeedbackService = new FeedbackService();
            var EmployeesService = new EmployeesService();
            var DashboardService = new DashboardService();
            var ReportsService = new ReportsService();
            var RetentionService = new RetentionService();
            var PromotionsService = new PromotionsService();

            using (var login = new LoginForm(LoginService))
            {
                if (login.ShowDialog() == DialogResult.OK)
                {
                    Application.Run(new Form1(
                        LoginService,
                        UsersService,
                        TenantsService,
                        ProductsService,
                        CustomersService,
                        OrdersService,
                        FeedbackService,
                        EmployeesService,
                        DashboardService,
                        ReportsService,
                        RetentionService,
                        PromotionsService));
                }
            }
        }
    }
}
