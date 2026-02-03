namespace WebApplication5.Entities
{
    public class Order : BaseEntity
    {
        public DateTime OrderDate { get; set; }
        public ICollection<Product> Products { get; set; }


    }
}
