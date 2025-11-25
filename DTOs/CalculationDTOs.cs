namespace Roommanagement.DTOs
{
    public class ExpenseAddDTO
    {
        public string expense_type {  get; set; }
        public string expense_amount { get; set; }
    }


    public class ExpenseDTO
    {
        public int expense_id { get; set; }
public string expense_type { get; set; }
public string expense_amount { get; set; }

    }

    public class ExpenseListDTO
    {
        public int expense_id { get; set; }
        public string expense_type { get; set; }
        public string expense_amount { get; set; }
    }


    public class GroceryAddDTO
    {
        public int total_grocery { get; set; }
        public int divided_by { get; set; }
        public int created_by { get; set; }
    }


    public class GroceryListdto
    {
        public int total_grocery { get; set; }
        public int divided_by { get; set; }
    }

    public class calculationDTO
    {
        public string Roommate { get; set; }
        public int Baserent { get; set; }
        public int groceryamt { get; set; }
        public int groceryperhead { get; set; }
        public int reduction { get; set; }
        public int pending { get; set; }
        public int totalrent { get; set; }

    }

    public class calculation_listdto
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
