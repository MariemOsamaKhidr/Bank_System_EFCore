using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bank_System.Models;
using Bank_System.Data;
using Bank_System.Enums;
using Microsoft.EntityFrameworkCore;

namespace Bank_System.Services
{
    internal static class BankServices
    {


        public static void AddNewCustomer(AppDbContext context)
        {
            var customer = new Customer() { Name = new Name() };
            Console.WriteLine("--- Add New Customer ---");
            Console.Write("First Name:");
            customer.Name.FirstName= Console.ReadLine();
            Console.Write("Last Name:");
            customer.Name.LastName = Console.ReadLine();
            Console.Write("National ID:");
            customer.NationalId = Console.ReadLine();
            Console.Write("Email:");
            customer.Email = Console.ReadLine();
            Console.Write("Phone:");
            customer.PhoneNumber = Console.ReadLine();
            Console.Write("Address:");
            customer.Address = Console.ReadLine();
            Console.WriteLine("Customer Type");
            Console.WriteLine("\tIndividual");
            Console.WriteLine("\tBusiness");
            Console.Write("Choice:");
            customer.CustomerType= (Enums.CustomerType)int.Parse(Console.ReadLine());
            try
            {
                context.Add(customer);
                var rowsAffected = context.SaveChanges();
                if (rowsAffected > 0)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Customer Added Successfully . customerId ={customer.Id}");
                    Console.WriteLine("--------------------------------------------------------");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine("The customer was not saved :(");
                }
            }
            catch (Exception ex) {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Database Error: {ex.InnerException?.Message ?? ex.Message}");
                Console.ResetColor();
            }
        }

        public static void OpenNewAccount(AppDbContext context)
        {
            var customerAcc = new CustomerAccount();
            var account=new Account();
            Console.WriteLine("--- Open New Account ---");
            Console.Write("Account Number:");
            account.AccountNumber = int.Parse(Console.ReadLine());
            Console.WriteLine("Account Type");
            Console.WriteLine("\t Savings");
            Console.WriteLine("\t Current");
            Console.WriteLine("\t Business");
            Console.Write("Choice:");
            account.AccountType = (Enums.AccountType)int.Parse(Console.ReadLine());
            Console.Write("Branch Code \t");
            account.BranchCode = Console.ReadLine();
            Console.Write("Customer Id \t");
            customerAcc.CustomerId=int.Parse(Console.ReadLine());
            Console.WriteLine("Ownership Rule");
            Console.WriteLine("\t Primary");
            Console.WriteLine("\t Co_Holder");
            Console.Write("Choice:");
            customerAcc.OwnershipType = (Enums.OwnershipType)int.Parse(Console.ReadLine());
            customerAcc.AccountNumber = account.AccountNumber;
            customerAcc.OwnershipStartDate= DateTime.Now;
            customerAcc.AcoountStaus = AccountStatus.active;
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"Validating Branch {account.BranchCode} and customer #{customerAcc.CustomerId} ...");
            Console.ResetColor();
            
            try
            {
                context.Add(account);
                context.CustomerAccounts.Add(customerAcc);
                var rowsAffected = context.SaveChanges();
                if (rowsAffected > 0)
                {
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine($"Account {account.AccountNumber} created and linked to customer {customerAcc.CustomerId} as primary owner");
                    Console.ResetColor();
                }
            }
            catch (Exception ex) 
            {

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Database Error: {ex.InnerException?.Message ?? ex.Message}");
                Console.ResetColor();

            }
        }

        internal static void RemoveAccount(AppDbContext context)
        {
            Console.WriteLine("--- Remove Account Link ---");
            Console.Write("Account Number:");
            var AccountNumber = int.Parse(Console.ReadLine());
            Console.Write("Customer Id \t");
            var CustomerId = int.Parse(Console.ReadLine());
            var link = context.CustomerAccounts
       .FirstOrDefault(ca => ca.AccountNumber == AccountNumber && ca.CustomerId == CustomerId);
            if (link != null) { 
                context.Remove(link);
                context.SaveChanges();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"Ownership link deleted.");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n No link found for the provided Customer ID and Account Number.");
                Console.ResetColor();
            }


        }

        internal static void UpdateAccountStatus(AppDbContext context)
        {
            Console.WriteLine("--- Update Account Status ---");
            Console.Write("Account Number:");
            var AccountNumber = int.Parse(Console.ReadLine());
            Console.Write("Customer Id \t");
            var CustomerId = int.Parse(Console.ReadLine());
           
            var link = context.CustomerAccounts
        .FirstOrDefault(ca => ca.AccountNumber == AccountNumber && ca.CustomerId == CustomerId);
            if (link != null )
            {
                Console.WriteLine("New Status");
                Console.WriteLine("\t 1) Active");
                Console.WriteLine("\t 2) Closed");
                Console.Write("Choice:");



                if (int.TryParse(Console.ReadLine(), out int choice))
                {
                    link.AcoountStaus = (Enums.AccountStatus)choice;
                    context.SaveChanges();

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($" Status updated to {link.AcoountStaus}");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine("Invalid input. Status not changed.");
                }

            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error: Connection between this Customer and Account not found.");
                Console.ResetColor();

            }
        }
        internal static void ListAllCustomers(AppDbContext context)
        {
            Console.WriteLine("--- All Customers ---");
            var customers = context.customers
            .Include(c => c.CustomerAccounts)      
            .ThenInclude(ca => ca.account).
            ThenInclude(a => a.Branch)
        .ToList();

            if (!customers.Any())
            {
                Console.WriteLine("No customers found in the system.");
                return;
            }
            foreach (var customer in customers)
            {         
                Console.WriteLine($"\n#{customer.Id} {customer.Name.FirstName} {customer.Name.LastName} ({customer.CustomerType})");

                if (customer.CustomerAccounts.Any())
                {
                    foreach (var link in customer.CustomerAccounts)
                    {
                        var acc = link.account;
                        Console.WriteLine(string.Format("    {0,-10} {1,-10} Balance: {2,12:N2}    {3,-10} {4,-10} @ {5}",
                            acc.AccountNumber,          
                            acc.AccountType,            
                            acc.AccountBalance,         
                            link.OwnershipType,         
                            link.AcoountStaus,         
                            acc.Branch?.Name ?? "N/A"   
                        ));
                    }
                }
                else
                {
                    Console.WriteLine("    (no accounts)");
                }
            }


        }
    }
}
