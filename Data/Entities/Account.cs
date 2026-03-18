namespace App.Data.Entities
{
    public class Account
    {
        public int Id { get; set; }
        public string? Name {get; set;}
        public IEnumerable<AccountBalance> accountBalances = new List<AccountBalance>();
    }
}