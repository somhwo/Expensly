using System.ComponentModel.DataAnnotations;

namespace Expensly.Models
{
    public class Expense
    {
        public int ID { get; set; }

        public decimal Value { get; set; }


        required
        public string Description { get; set; }
    }
}
