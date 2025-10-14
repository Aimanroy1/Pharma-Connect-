using System.ComponentModel.DataAnnotations;

namespace Project.Models
{
    public class AnalyticsViewModel
    {
        public decimal TotalRevenue { get; set; }
        public decimal RevenueGrowth { get; set; }
        public int TotalOrders { get; set; }
        public decimal OrderGrowth { get; set; }
        public int TotalProducts { get; set; }
        public decimal ProductGrowth { get; set; }
        public int TotalCustomers { get; set; }
        public decimal CustomerGrowth { get; set; }
        
        public List<DailyReport> DailyReports { get; set; } = new List<DailyReport>();
        public List<TopProduct> TopProducts { get; set; } = new List<TopProduct>();
        public List<OrderStatusData> OrderStatusData { get; set; } = new List<OrderStatusData>();
        public List<CustomerDemographic> CustomerDemographics { get; set; } = new List<CustomerDemographic>();
    }

    public class DailyReport
    {
        public DateTime Date { get; set; }
        public int Orders { get; set; }
        public decimal Revenue { get; set; }
        public int ProductsSold { get; set; }
        public int NewCustomers { get; set; }
        public decimal AverageOrderValue { get; set; }
        public decimal ConversionRate { get; set; }
    }

    public class TopProduct
    {
        public string Name { get; set; } = string.Empty;
        public int QuantitySold { get; set; }
        public decimal Revenue { get; set; }
        public decimal Percentage { get; set; }
    }

    public class OrderStatusData
    {
        public string Status { get; set; } = string.Empty;
        public int Count { get; set; }
        public decimal Percentage { get; set; }
    }

    public class CustomerDemographic
    {
        public string Category { get; set; } = string.Empty;
        public int Count { get; set; }
        public decimal Percentage { get; set; }
    }

    public class AnalyticsDataRequest
    {
        public string DateRange { get; set; } = "30";
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }

    public class AnalyticsDataResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public AnalyticsChartData Analytics { get; set; } = new AnalyticsChartData();
    }

    public class AnalyticsChartData
    {
        public ChartData RevenueData { get; set; } = new ChartData();
        public ChartData TopProducts { get; set; } = new ChartData();
        public ChartData OrderStatus { get; set; } = new ChartData();
        public ChartData CustomerDemographics { get; set; } = new ChartData();
    }

    public class ChartData
    {
        public List<string> Labels { get; set; } = new List<string>();
        public List<decimal> Values { get; set; } = new List<decimal>();
    }


    public class ExportDataRequest
    {
        public string Format { get; set; } = "excel";
        public string DateRange { get; set; } = "30";
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string Table { get; set; } = string.Empty;
    }
}
