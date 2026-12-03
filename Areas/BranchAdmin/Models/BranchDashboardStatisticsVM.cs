namespace Shah_Traveling_Agency_API.Areas.BranchAdmin.Models
{
    public class BranchDashboardStatisticsVM
    {
    }



    public class BranchDashboardStatisticsRequest
    {
        public DateTime? FromDate { get; set; }

        public DateTime? EndDate { get; set; }
    }

    public class BranchDashboardStatisticsModel
    {
        public int TotalBookings { get; set; }

        public int Total_Held { get; set; }

        public int Total_Confirmed { get; set; }

        public int Total_CancelledBy_Customer { get; set; }

        public int Total_CancelledBy_Admin { get; set; }

        public int Total_Expired { get; set; }
    }
    public class BranchDashboardStatisticsResult
    {
        public BranchDashboardStatisticsModel? Data { get; set; }

        public string? Message { get; set; }

        public int StatusCode { get; set; }
    }





    // Monthly Payment Report
    public class BranchPaymentStatisticsModel
    {
        public decimal TotalBookingAmount { get; set; }
        public decimal TotalPaid { get; set; }
        public decimal PendingAmount { get; set; }
    }

    public class MonthlyPaymentStatisticsModel
    {
        public int Year { get; set; }
        public int MonthNumber { get; set; }
        public string MonthName { get; set; }

        public decimal TotalBookingAmount { get; set; }
        public decimal TotalPaid { get; set; }
        public decimal PendingAmount { get; set; }
    }
}
