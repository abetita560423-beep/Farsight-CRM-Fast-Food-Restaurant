using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Farsight.Services
{
    public class ProductPerformanceData
    {
        public string TopProductName { get; set; }
        public string TopProductSub { get; set; }
        public string UnitsSoldText { get; set; }
        public string UnitsSoldSub { get; set; }
        public string TotalRevenueText { get; set; }
        public string TotalRevenueSub { get; set; }
        public List<BarMetricItem> TopRevenueBars { get; set; } = new List<BarMetricItem>();
        public double TopRevenueMax { get; set; }
        public List<ProductPerformanceRow> Rows { get; set; } = new List<ProductPerformanceRow>();
    }

    public class BranchPerformanceData
    {
        public string LeadingBranch { get; set; }
        public string LeadingBranchSub { get; set; }
        public string AvgOrderValueText { get; set; }
        public string AvgOrderValueSub { get; set; }
        public string ActiveBranchesText { get; set; }
        public string ActiveBranchesSub { get; set; }
        public List<BarMetricItem> BranchBars { get; set; } = new List<BarMetricItem>();
        public double BranchBarsMax { get; set; }
        public List<BranchPerformanceRow> Rows { get; set; } = new List<BranchPerformanceRow>();
    }

    public class ReportTableData
    {
        public string ReportTitle { get; set; }
        public string FilterSummary { get; set; }
        public bool IsBranchLocked { get; set; }
        public List<BranchFilterOption> Branches { get; set; } = new List<BranchFilterOption>();
        public List<string> Headers { get; set; } = new List<string>();
        public List<List<string>> Rows { get; set; } = new List<List<string>>();
        public List<string> TotalsRow { get; set; } = new List<string>();
    }

    public class ReportsService
    {
        public string[] GetReportTypes()
        {
            return new[] { "Sales", "Product Performance", "Branch Performance", "Customer Retention" };
        }

        public BiDashboardFilter CreatePresetFilter(string period, int? branchId = null)
        {
            DateTime today = DateTime.Today;
            DateTime from;
            if (string.Equals(period, "Day", StringComparison.OrdinalIgnoreCase)) from = today;
            else if (string.Equals(period, "Week", StringComparison.OrdinalIgnoreCase)) from = today.AddDays(-6);
            else if (string.Equals(period, "Year", StringComparison.OrdinalIgnoreCase)) from = new DateTime(today.Year, 1, 1);
            else
            {
                period = "Month";
                from = new DateTime(today.Year, today.Month, 1);
            }

            return new BiDashboardFilter
            {
                Period = period,
                FromDate = from,
                ToDate = today,
                BranchId = branchId
            };
        }

        public async Task<OperationResult<ProductPerformanceData>> GetProductPerformanceAsync()
        {
            try
            {
                var data = await ApiClient.GetAsync<ProductPerformanceData>("api/reports/product-performance") ?? new ProductPerformanceData();
                return OperationResult<ProductPerformanceData>.OkData(data);
            }
            catch (Exception ex)
            {
                return OperationResult<ProductPerformanceData>.Fail(ex.Message);
            }
        }

        public async Task<OperationResult<BranchPerformanceData>> GetBranchPerformanceAsync()
        {
            try
            {
                var data = await ApiClient.GetAsync<BranchPerformanceData>("api/reports/branch-performance") ?? new BranchPerformanceData();
                return OperationResult<BranchPerformanceData>.OkData(data);
            }
            catch (Exception ex)
            {
                return OperationResult<BranchPerformanceData>.Fail(ex.Message);
            }
        }

        public async Task<OperationResult<ReportTableData>> GetReportTableAsync(string reportType, BiDashboardFilter filter = null)
        {
            var f = filter ?? CreatePresetFilter("Month");
            try
            {
                string endpoint =
                    $"api/reports/summary?type={Uri.EscapeDataString(reportType ?? "Sales")}" +
                    $"&period={Uri.EscapeDataString(f.Period ?? "Month")}" +
                    $"&from={f.FromDate:yyyy-MM-dd}&to={f.ToDate:yyyy-MM-dd}";

                if (f.BranchId.HasValue && f.BranchId.Value > 0)
                {
                    endpoint += $"&branchId={f.BranchId.Value}";
                }

                var data = await ApiClient.GetAsync<ReportTableData>(endpoint) ?? new ReportTableData();
                return OperationResult<ReportTableData>.OkData(data);
            }
            catch (Exception ex)
            {
                return OperationResult<ReportTableData>.Fail(ex.Message);
            }
        }

        public void ExportCsv(string filePath, ReportTableData data)
        {
            var sb = new StringBuilder();
            if (data.Headers != null && data.Headers.Count > 0)
            {
                sb.AppendLine(string.Join(",", data.Headers.Select(EscapeCsv)));
            }
            if (data.Rows != null)
            {
                foreach (var row in data.Rows)
                {
                    sb.AppendLine(string.Join(",", row.Select(EscapeCsv)));
                }
            }
            if (data.TotalsRow != null && data.TotalsRow.Count > 0)
            {
                sb.AppendLine(string.Join(",", data.TotalsRow.Select(EscapeCsv)));
            }
            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }

        private static string EscapeCsv(string val)
        {
            return "\"" + (val ?? string.Empty).Replace("\"", "\"\"") + "\"";
        }
    }
}
