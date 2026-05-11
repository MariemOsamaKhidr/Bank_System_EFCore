
using Bank_System.Data;
using Microsoft.EntityFrameworkCore;
using Bank_System.Models;
using Bank_System.Services;

namespace Bank_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using AppDbContext context = new AppDbContext();
            context.Database.Migrate();
            #region data seeding
            if (!context.Branches.Any())
            {
                context.Branches.Add(new Branch()
                {
                    Code = "CAI-01",
                    Name = "Cairo",
                    Address = "Down Town",
                    PhoneNumber = "01287566347",
                });
                context.Branches.Add(new Branch()
                {
                    Code = "ALX-02",
                    Name = "ALexandria",
                    Address = "San Stefno",
                    PhoneNumber = "01087565347",
                });
                context.SaveChanges();

            }
            if (!context.managers.Any())
            {
                context.managers.Add(new Manager()
                {
                   Name= new Name
                    {
                        FirstName="Mariem",LastName="Selim"
                    },
                   Email="mariem@gmil.com",
                   PhoneNumber="0128745693",
                   HireDate= DateTime.Now,
                   BranchCode= "CAI-01"
                });
                context.managers.Add(new Manager()
                {
                    Name = new Name
                    {
                        FirstName = "Malak",
                        LastName = "Osama"
                    },
                    Email = "malak@gmil.com",
                    PhoneNumber = "0108745693",
                    HireDate = DateTime.Now,
                    BranchCode = "AlX-02"
                });
                try
                {
                    context.SaveChanges();
                }
                catch (DbUpdateException ex)
                {
                    Console.WriteLine(ex.InnerException?.Message);
                }


            }
            #endregion
            bool exit = true;
            while (exit) {
                Console.WriteLine("========================================");
                Console.WriteLine("       National Bank _ Management       ");
                Console.WriteLine("========================================");
                Console.WriteLine("1) Add a new Customer");
                Console.WriteLine("2) Open a new Account for a Customer");
                Console.WriteLine("3) Update Account Status (Active / Closed)");
                Console.WriteLine("4) Remove an Account from a Customer");
                Console.WriteLine("5) List all Customers (with accounts)");
                Console.WriteLine("0) Exit");
                Console.WriteLine("----------------------------------------");
                Console.Write("Enter choice: ");

                int input = int.Parse(Console.ReadLine());
                switch (input) {
                    case 1:
                        BankServices.AddNewCustomer(context);
                        break;
                    case 2:
                        BankServices.OpenNewAccount(context);
                        break;
                    case 3:
                        BankServices.UpdateAccountStatus(context);
                        break;
                    case 4:
                        BankServices.RemoveAccount(context);
                        break;
                    case 5:
                        BankServices.ListAllCustomers(context);
                        break;
                    case 0:
                        exit = false;
                        break;         
                }

                Console.WriteLine("\nPress any key to return to menu...");
                Console.ReadKey(true);
                Console.Clear();







            }
        }
    }
}
