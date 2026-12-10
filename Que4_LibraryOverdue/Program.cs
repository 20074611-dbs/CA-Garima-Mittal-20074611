/* Task4
1. Create a LibraryMember class containing:
    o Member ID
    o Member Name
    o Email Address
2. Create a Library class that manages books and members.
3. Define appropriate event in the Library class: BookOverdue
4. Create appropriate event handler that respond when these events occur.
5. When a borrowed book becomes overdue, the system should raise the BookOverdue
event and display an appropriate notification.
6. Demonstrate that an event can have multiple subscribers and that all registered event
handlers are executed when the event is raised
Design - Utilise the current Libray_system schema to check of any book issued reurn date is less hen curren system date
         For book lending , the date of return has rule i.e. Date of issue +14 days. Provide the sql script as part of assignment 
*/
using Npgsql;
using NpgsqlTypes;
using System;
using System.Data.Common;
using System.IO;


namespace LibraryOverdue
{
    public class Member
    {
        public string memberId {get;set;}="";
        public string first_name{get;set;}="";
        public string last_name{get;set;}="";
        public string  email {get;set;}="";

        public Member(string i_memberId, string i_first_name, string i_last_name, string i_email)
        {
            memberId = i_memberId;
            first_name = i_first_name;
            last_name = i_last_name;
            email = i_email;
        }
    }
    public class OverdueBookEvent:EventArgs
    {
        public string bookTitle {get;set;}="";
        public Member member {get;set;}
        public string overduedate {get;set;}
        public OverdueBookEvent(string bktitle,Member libMem,string duedate)
        {
            bookTitle = bktitle;  // to store book title
            member = libMem;      // to store Member object detail first and last name , email 
            overduedate = duedate;
        }
    }
  public class BookOverdue
    {
        private string connString;
        public BookOverdue(string connectionSring)
        {
            connString=connectionSring;
        }
     public delegate void OverdueNotificationHandler(object sender, OverdueBookEvent e); //delegate
     public event OverdueNotificationHandler OverdueBook;  //event 
    public void OnBookOverdue(OverdueBookEvent e)
        {
           if (OverdueBook != null)
            {
                OverdueBook?.Invoke(this,e);
            } 
        }

     public void OverdueCheck()   //connect  to Db and check overdue book.
        {
            using NpgsqlConnection conn = 
                    new NpgsqlConnection(connString);
            try
            {
               conn.Open();   // connection open to database 
               Console.WriteLine("Connecion to DB successful !!!!!!!!!");
               string query=@"
               SELECT
                 b.book_title,
                 m.member_id,
                 m.member_first_name,
                 m.member_last_name,
                 m.email,
                 bi.expected_date_of_retrun
                 FROM library_system.book_issued bi
                 INNER JOIN library_system.books b
                 ON bi.book_id = b.book_code
                 INNER JOIN library_system.member m
                 on bi.member_id = m.member_id
                 where bi.expected_date_of_retrun < CURRENT_DATE
                 AND bi.actual_date_of_return is NULL";

            using NpgsqlCommand cmd=
                    new NpgsqlCommand(query,conn);
            using NpgsqlDataReader reader = cmd.ExecuteReader();


            while(reader.Read())          //read the result and store in member object and then for OnBookOverdue
                {
                    Member mem = new Member(
                        reader["member_id"].ToString()??"",
                        reader["member_first_name"].ToString()??"",
                        reader["member_last_name"].ToString()??"",
                        reader["email"].ToString()??"");
                        OnBookOverdue(new OverdueBookEvent(reader["book_title"].ToString() ??"",
                     mem,reader["expected_date_of_retrun"].ToString()??""));
               }
            }
            catch(DbException ex)
            {
                Console.WriteLine($"DB Error Message: {ex.Message}");
            }
            catch(Exception ex)
            {
                Console.WriteLine($"Error Message: {ex.Message}");
            }
            finally
            {
                conn.Close();   //connection is closed
                Console.WriteLine(" The connection is closed now");
            }

        }
    }

public class Program
    {
        static void EmailNotfication(object sender, OverdueBookEvent e) // email notfication
        {
            Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
            Console.WriteLine($"Issued Book'{e.bookTitle}' to member {e.member.memberId} is due");
            Console.WriteLine($"Reminder Email sent to member : {e.member.memberId} on the {e.member.email}");
        }

         static void NoticeNotfication(object sender, OverdueBookEvent e) // to overload an alert is generated
         {
            Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
            Console.WriteLine($"Alert Generated for : {e.member.memberId} : {e.member.first_name} {e.member.last_name} ");
            Console.WriteLine($"Overdue Book is :'{e.bookTitle}' ");
            Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
         }

         static void NotficationLog(object sender, OverdueBookEvent e) // overaload to share book and overdue date
           {
            Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
            Console.WriteLine($"Due date for Overdue Book is :'{e.bookTitle}' is {e.overduedate}");
         }

        public static void Main(string[] args)
        {
            string filename = "appsettings.txt";
            string connString = File.ReadAllText(filename);
            try
            {
            BookOverdue bookDue = new BookOverdue(connString);
            bookDue.OverdueBook += NotficationLog;
            bookDue.OverdueBook += EmailNotfication;
            bookDue.OverdueBook += NoticeNotfication;
            bookDue.OverdueCheck();
            }
            catch(Exception ex)
            {
                Console.WriteLine($"Error Message :{ex.Message}");
            }
           
        }
    }

}

