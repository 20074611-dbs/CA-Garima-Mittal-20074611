//Inserting new student records in a table in databse
//Show the member_id generated in on the screen after successful addition 
//Search and show member details based on member id //

using System;
using System.Data.Common;
using System.Runtime.InteropServices.Marshalling;
using System.Security.Claims;
using System.Security.Cryptography;
using Npgsql;
using Npgsql.Internal;
using NpgsqlTypes;
using System.Text;

namespace LibraryRegistration
{
public class Member    // class for Member
{
    public string member_id {get; set;}
    public string first_name { get; set;} = " ";
    public string last_name { get; set;} =" ";
    public int age{get; set;}
    public string member_email {get;set;} = " ";
    public string member_phone {get;set;} = "";
    public int member_department {get;set;}
    public string member_address {get;set;} = "";
    public string[] member_pref_genre {get;set;} = Array.Empty<string>();
}

class Program
    {
        static string connectionString = "";
        static void RegisterNewMember()  // funcion to register a member
        {  //reading the details for new member
            Member mem = new Member();
            string department_name="";
            Console.WriteLine("Please enter follwoing Details :");

            /* Read Member First Name */
            Console.WriteLine(" Member First Name :");
             mem.first_name = Console.ReadLine()??"";
             while(string.IsNullOrWhiteSpace(mem.first_name)) // first name should not be blank
                {
                Console.WriteLine("First Name cannot be empty: Enter again:");
                mem.first_name = Console.ReadLine()??"";
                }

            /* Read Member Last Name */
             Console.WriteLine( " Member Last Name  :");
             mem.last_name = Console.ReadLine()??"";
             while(string.IsNullOrWhiteSpace(mem.last_name)) // last name should not be blank
                 {
                Console.WriteLine("Last Name cannot be Empty: Enter again:");
                mem.last_name = Console.ReadLine()??"";
                }

            /* Read Member age */
            do 
            {
            Console.WriteLine(" Member Age(age between 6 yrs to 120):"); // ask for age untill age is between  6 yrs to 120 yrs.
            mem.age= int.Parse(Console.ReadLine()??"");
            }
            while(mem.age < 6 || mem.age > 120);

            /* Read Member address */
            Console.WriteLine( " Member Address  :");      
            mem.member_address = Console.ReadLine()??"";
             while(string.IsNullOrWhiteSpace(mem.member_address)) //validation the address can not be blank
                {
                Console.WriteLine("Address cannot be blank: Enter again");
                mem.member_address = Console.ReadLine()??"";
                }

            /* Read Member Department */
            Console.WriteLine(" Member Department:");
            department_name = Console.ReadLine()??"";
            /* validation on Department 
              a) Department cannot be blank/null/spaces as using this variable to retrieve deparment id from department table. 
                 It will cause insertion issue in member table
              b) Checking if department is all characters not any number
            */
            while(string.IsNullOrWhiteSpace(department_name) || string.IsNullOrEmpty(department_name) ||department_name.All(char.IsDigit))
                {
                Console.WriteLine("Department cannot be blank: Enter again");
                department_name = Console.ReadLine()??"";
                }

            /* Read Member Email address */
            Console.WriteLine(" Member Email Address:");
            mem.member_email = Console.ReadLine()??"";
            while(!mem.member_email.Contains('@') || !mem.member_email.Contains('.')) //check if email conatin '@' and '.'
            {
                Console.WriteLine("Invalid Email id format : Enter again :");
                mem.member_email = Console.ReadLine()??"";
            }

            /* Read Member Phone No*/
            Console.WriteLine( "Member Phone No :");
            mem.member_phone = Console.ReadLine()??"";
            while(!mem.member_phone.All(char.IsDigit))//check if phone no is all digit. 
            {
              Console.WriteLine( "Invalid Phone Nubmer(only digits allowed): Enter again :");
              mem.member_phone = Console.ReadLine()??"";  
            }

            /* Read Member genre */
            Console.WriteLine(" Member preffered genres(comma separated) :");
            mem.member_pref_genre = (Console.ReadLine()??"").Split(',');


            /* Below code section is to
            a) Connect to database create for this excecise library_system
            b) Search member's departi_id based on deparment name 
            b) if department  not found display error message
            c) if found, perform insetion in library_system.member table.
            */
            try
            {
                using NpgsqlConnection conn=new NpgsqlConnection(connectionString);
                conn.Open();  
                /* get department id from department table */ 
                string dept_Query=@"SELECT department_id
                FROM library_system.department
                WHERE department_description ILIKE @deptName";

                using NpgsqlCommand deptCmd = new NpgsqlCommand(dept_Query, conn); //Select query execution 
                
                deptCmd.Parameters.AddWithValue("@deptName","%"+ department_name.ToUpper() + "%");
                
                object? dept_id = deptCmd.ExecuteScalar();
                //Console.WriteLine($"The Query res:{dept_id}");
                if (dept_id== null)
                {
                    Console.WriteLine("Department is not found");
                    return;
                }
                mem.member_department =Convert.ToInt32(dept_id); // convert the result - department id into int for insert query
                
                //below section is to perform insert in a new memnber
                string insert_query=@"   
                INSERT INTO library_system.member(
                    member_first_name,
                    member_last_name,
                    email,
                    phone,
                    member_age,
                    member_department_id,
                    member_address,
                    member_pref_genre) VALUES
                    (
                    @first_name,
                    @last_name,
                    @email,
                    @phone,
                    @age,
                    @deptid,
                    @address,
                    @prefgenre
                    )
                    returning member_id;";
                //    Console.WriteLine(insert_query);
                using NpgsqlCommand insertCmd = new NpgsqlCommand(insert_query,conn);
                insertCmd.Parameters.AddWithValue(
                 "@first_name",mem.first_name);
                insertCmd.Parameters.AddWithValue(
                 "@last_name",mem.last_name);
                insertCmd.Parameters.AddWithValue(
                "@email",mem.member_email.ToLower());
                insertCmd.Parameters.AddWithValue(
                 "@phone",mem.member_phone);
                insertCmd.Parameters.AddWithValue(
                 "@age",mem.age);
                insertCmd.Parameters.AddWithValue(
                "@deptid",mem.member_department);
                insertCmd.Parameters.AddWithValue(
                "@address",mem.member_address);
                insertCmd.Parameters.AddWithValue(
                "@prefgenre",NpgsqlDbType.Array | NpgsqlDbType.Text,mem.member_pref_genre);
               /*foreach(NpgsqlParameter p in insertCmd.Parameters)
                {
                    Console.WriteLine($"{p.ParameterName}={p.Value}");
                }*/
                mem.member_id = insertCmd.ExecuteScalar()?.ToString()??"";   
                Console.WriteLine("\n Registration is complete...Record inserted");
                Console.WriteLine($"Generated Member ID for {mem.first_name +" " + mem.last_name} is : {mem.member_id}"); //display console message
            }
            catch(PostgresException ex)  // catch Postgres Exception message
            {
                Console.WriteLine($"Message   :{ex.Message}");
                Console.WriteLine($"Position  :{ex.Position}");
                Console.WriteLine($"Detail    :{ex.Detail}");
                Console.WriteLine($"Where     :{ex.Where}");
                Console.WriteLine($"Schema    :{ex.SchemaName}");
                Console.WriteLine($"Table     :{ex.TableName}");
                Console.WriteLine($"Column    :{ex.ColumnName}");
            }
            catch(DbException ex) // catch any DBError
            {
                Console.WriteLine($"Database Error :{ex.Message}");
            }
            catch(Exception ex) //any general exception message
            {
                Console.WriteLine($"Error :{ex.Message}");
            }
        }
        static void MemberSearch()
        {
            Console.WriteLine("\n~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
            Console.WriteLine("   Enter Member-ID to be searched:    ");
            string memberId = Console.ReadLine()??"";
            try
            {
                using NpgsqlConnection conn=new NpgsqlConnection(connectionString);
                conn.Open(); 
                string selectQuery= @"
                SELECT member_id,
                       member_first_name,
                       member_last_name,
                       email,
                       phone,
                       member_age,
                       member_address,
                       is_active
                FROM library_system.member
                WHERE member_id =@memberid";

               using NpgsqlCommand readCmd = 
                            new NpgsqlCommand(selectQuery,conn);
                readCmd.Parameters.AddWithValue("@memberid",memberId.ToUpper());
                using NpgsqlDataReader reader =readCmd.ExecuteReader();
                if (reader.Read())
                {
                    Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
                    Console.WriteLine("                 Member Details               ");
                    Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
                    Console.WriteLine($"Member ID      : {reader["member_id"]}");
                    Console.WriteLine($"Member Name    : {reader["member_first_name"]} {reader["member_last_name"]}");
                    Console.WriteLine($"Member email   : {reader["email"]}");
                    Console.WriteLine($"Member Phone   : {reader["phone"]}");
                    Console.WriteLine($"Member Age     : {Convert.ToInt32(reader["member_age"])}");
                    Console.WriteLine($"Member Address : {reader["member_address"].ToString()}");
                    Console.WriteLine($"Member Status  : {reader["is_active"].ToString()}");
                }
                else
                {
                    Console.WriteLine("XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX");
                    Console.WriteLine("\u274C         MEMBER NOT FOUND        \u274C");
                    Console.WriteLine("XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX");
                }
            }
            catch(DbException ex) // catch any DBError
            {
                Console.WriteLine($"Database Error :{ex.Message}");
            }
             catch(Exception ex)
            {
            Console.WriteLine($"Error:{ex.Message}");
            }
        }
        static void Main(string[] args)
        {
            string fileName = "appsetting.txt";
            Console.OutputEncoding=Encoding.UTF8;
            connectionString = File.ReadAllText(fileName);
            NpgsqlConnection conn = new NpgsqlConnection(connectionString);
              try
              {
                conn.Open();
                Console.WriteLine("\n Connected to PostgresSQL database...!!!!!");
                while(true)
                    {
                        Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
                        Console.WriteLine("          Library Membership System         ");
                        Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
                        Console.WriteLine("         1. Register a New Member           ");
                        Console.WriteLine("         2. Search Existing Member          ");
                        Console.WriteLine("         3. Exit                            ");
                        Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
                        Console.WriteLine(" Enter Your Choice: ");
                        int choice = int.Parse(Console.ReadLine()??"");
                        switch(choice)
                            {
                            case 1:
                                Console.WriteLine(" Welcome to New Member Registration");
                                RegisterNewMember();  // function to register member
                                break;
                            case 2:
                                Console.WriteLine("Search of Existing Member");
                                MemberSearch(); // funtion to search member
                                break;
                            case 3:
                                Console.WriteLine("*******************************************");
                                Console.WriteLine("Thank you!!....Have a nice day !!!!! \u263A ");
                                Console.WriteLine("*******************************************");
                                return;
                            default: 
                                Console.WriteLine("Invalid Choice");
                                break;
                            }
                    }
              }
           catch(NpgsqlException ex) //Catch exception
            {
                Console.WriteLine(" Npgsql Exception " + ex.Message);
            }
            catch(DbException ex)
            {
                Console.WriteLine( " !!! DATABASE ERROR  !!!!");
                Console.WriteLine(ex.Message);
            }
            finally
            {
                conn.Close();   // Close the connecion to Db
                Console.WriteLine("..... Connection Closed .....");
            }
        }
    }
}
