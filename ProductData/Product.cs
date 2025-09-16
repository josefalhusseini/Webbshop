

namespace Webbshop.ProductData
{
    public class Product
    {

        public static double GlobalDiscount = 0.0;
        public static int NextId = 1;
        private static int TotalCount = 0;


        public int Id;
        public string Name;
        public string Brand;
        public double Price;

        public Product()
        {
            Id = NextId;
            NextId++;
            TotalCount++;
        }

        public virtual string ProductDetails
        {
            return ($"{Id} {Name} {Price}");
        }

       



    }
}
