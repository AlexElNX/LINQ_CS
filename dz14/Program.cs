namespace dz14
{
    internal class Program
    {
        
        static void Main(string[] args)
        {
            List<Company> companies = new List<Company>()
            {
                new Company("Apple", "IT", "Tim Cook", "Cupertino, California", 166000, new DateTime(1976, 4, 1)),
                new Company("Valve", "IT", "Gabe Newell", "Bellevue, Washington", 336, new DateTime(1996, 8, 24)),
                new Company("Google", "IT", "Larry Page", "Mountain View, California", 187000, new DateTime(1998, 9, 4)),
                new Company("Volkswagen Group", "Automobile Manufacturers", "Porsche SE", "Berlin, Germany", 680000, new DateTime(1937, 5, 28))
            };


            var companyQuery =
                from company in companies
                where company.CompanyName == "Food"
                select company;
            Print(companyQuery);



            companyQuery = 
                from company in companies
                where company.CompanyType.Contains("IT")
                select company;
            Print(companyQuery);



            companyQuery =
                from company in companies
                where company.CompanyType.Contains("Marketing")
                select company;
            Print(companyQuery);



            companyQuery =
                from company in companies
                where company.CompanyType.Contains("Marketing") || company.CompanyType.Contains("IT")
                select company;
            Print(companyQuery);



            companyQuery =
                from company in companies
                where company.NumberOfEmployees > 100
                select company;
            Print(companyQuery);



            companyQuery =
                from company in companies
                where company.NumberOfEmployees > 100 && company.NumberOfEmployees < 300
                select company;
            Print(companyQuery);



            companyQuery =  
                from company in companies
                where company.Address.Contains("London")
                select company;
            Print(companyQuery);



            companyQuery =
                from company in companies
                where company.OwnerFullName.Contains("White")
                select company;
            Print(companyQuery);



            companyQuery =
                from company in companies
                where DateTime.Now >= company.Founded.AddYears(2)
                select company;
            Print(companyQuery);



            companyQuery =
                from company in companies
                where (DateTime.Now.Date - company.Founded.Date).Days  == 123
                select company;
            Print(companyQuery);



            companyQuery =
                from company in companies
                where company.OwnerFullName.Contains("Black") && company.CompanyName.Contains("White")
                select company;
            Print(companyQuery);
        }

        static public void Print(IEnumerable<Company> companies)
        {
            foreach (var company in companies)
            {
                Console.WriteLine(company);
            }
            Console.WriteLine("\n\n");
        }
    }

}
