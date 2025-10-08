using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace WEBAPI_Client_ConsoleApp
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            string apiUrl = "http://localhost:5093/api/Employee/all";
            HttpClient client = new HttpClient();
            Console.WriteLine("Getting Records through API");
            try
            {
                List<Employee> employees = await client.GetFromJsonAsync<List<Employee>>(apiUrl);
                if (employees.Count != 0)
                {
                    foreach (Employee employee in employees)
                    {
                        Console.Write(employee.Id + "\t" + employee.Name + "\t" + employee.Department+"\n");
                    }
                }
                else
                {
                    Console.WriteLine("No records found");
                }
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine("Exception from API "+ex.Message);
            }
            catch(Exception ex)
            {
                Console.WriteLine("Unknown Exception: "+ex.Message);
            }
        }
    }
}
