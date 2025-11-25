namespace Roommanagement.Models
{
    public class Expense
    {
        public int expense_id { get; set; }
        public string expense_type { get; set; }
        public string expense_amount { get; set; }
    }


    public class Grocery
    {
        public int grocery_id { get; set; }
        public int total_grocery { get; set; }
        public int divided_by { get; set; }
        public DateTime created_date { get; set; }
        public int created_by { get; set; }
    }


    public class Calculation
    {
        public int calculate_id { get; set; }
        public string Roommate { get; set; }
        public int Baserent { get; set; }
        public int groceryamt { get; set; }
        public int groceryperhead { get; set; }
        public int reduction { get; set; }
        public int pending { get; set; }
        public int totalrent { get; set; }

    }
}
