namespace Application.DTOs
{
    public class DashboardStatisticsDto
    {
        public int TotalBooks { get; set; }
        public int TotalMembers { get; set; }
        public int BooksBorrowed { get; set; } // Số sách đang mượn
        public int TotalAuthors { get; set; }
    }
}
