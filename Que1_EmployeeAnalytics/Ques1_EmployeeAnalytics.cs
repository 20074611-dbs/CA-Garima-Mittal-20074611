/*
Read employee data from the file Employee.txt.
2. Display the employee details in the console window.
3. Calculate the total number of employees.
4. Calculate the total salary expenditure and the average employee salary.
5. Identify the highest-paid and lowest-paid employees.
6. Calculate the number of employees in each department.
7. Calculate the average salary for each department.
8. Identify all employees earning more than €60,000 per year.
9. Identify all employees earning less than €10,000 per year.
10. Store the analysis results in a JSON file.
*/
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace EmployeeAnalytics
{
    public class Employee // Employee class to read the data from the file
    {
        public int EmpId{get; set; }
        public string EmpName {get;set;}
        public string Department{get;set;}
        public double Salary {get; set;}
    };
   public class EmployeeDataAnalysis // Class to write all the requirment in Json format file 
    {
        public int TotalEmployees {get; set;}
        public double TotalSalaryEmployeeExpense {get;set;}
        public double AverageEmployeeSalary {get;set;}
        public Employee HighestPaid {get;set;} = new Employee();
        public Employee LowestPaid {get;set;}=new Employee();
        public Dictionary<string,double>DepartmentTotalCount{get;set;} =new Dictionary<string, double>();
        public Dictionary<string,double>DepartmentAverageSalary{get;set;} =new Dictionary<string, double>();
        public List<Employee> EmployeeSalAbove60000{get;set;}=new List<Employee>();
        public List<Employee> EmployeeSalBelow10000{get;set;}=new List<Employee>();
    };

    class AnalyserEngine
    {
    public static void Main(string[] args)
    {
       
       string InputfileName = "Employee.txt";
       string OutputfileName = "EmployeeDataAnalysis.json";
       EmployeeDataAnalysis EmpDataReport = new EmployeeDataAnalysis();  // object for data analysis class to store he value and write in Json file 
       double totSalary = 0; // total salary 
       double deptAvgSal;  // to store department average salary
       Console.OutputEncoding=System.Text.Encoding.UTF8;
          
            if(!File.Exists(InputfileName))  // check if input file exists 
                {
                    Console.WriteLine("Employee file doesnot exists");
                    return;
                }
            try
            {
                StreamReader reader = new StreamReader(InputfileName);  // to read the input file
                string line;
              
                List<Employee> employees = new List<Employee>();  // Creating list of employee object
                using (reader)   
                {
                    
                    while((line = reader.ReadLine()) !=null)  // read each line from the file
                    {
                        string [] employeeData = line.Split(','); // split the file record into data 
                        if (employeeData.Length == 4)
                        {
                            employees.Add(new Employee
                            {
                                EmpId = int.Parse(employeeData[0]), 
                                EmpName = employeeData[1],
                                Department=employeeData[2],
                                Salary = double.Parse(employeeData[3]),
                            });
                        }
                    }
                }    
         
            /* Below code section 

            a) Total Employee Count 
            b) Total and average salary expenditure 
            c) Find all employee with Salary>60000
            d) Find all employee with Salary<10000

             */
             EmpDataReport.TotalEmployees = employees.Count;
            
             foreach (var emp in employees)
                {
                    totSalary = totSalary + emp.Salary;
                    if (emp.Salary > 60000)
                    {
                       EmpDataReport.EmployeeSalAbove60000.Add(emp);
                    }
                    else if (emp.Salary < 10000)
                    {
                        EmpDataReport.EmployeeSalBelow10000.Add(emp);
                    }

                }  
              EmpDataReport.TotalSalaryEmployeeExpense = totSalary;
              EmpDataReport. AverageEmployeeSalary = Math.Round(
              EmpDataReport.TotalSalaryEmployeeExpense / EmpDataReport.TotalEmployees,2);

                /* to find highest paid employee by sorting employee list in descending order of salary
                   lowest paid employee in asceding order using List<>.orderby
                */
                EmpDataReport.HighestPaid = employees.OrderByDescending(e=>e.Salary).First();  
                EmpDataReport.LowestPaid = employees.OrderBy(e=>e.Salary).First(); 
       

             /* To calculate total employee by deparment , toatal average salary by deparment*/

             Dictionary<string,int> DepartmentCount = new (); //utilising dictionary to store deparment name, count of employee
             Dictionary<string,double> DepartmentAvgSal=new(); //utilising dictionary to store deparment name, average salary

              foreach(var emp in employees)
                {
                    if(DepartmentCount.ContainsKey(emp.Department))
                    {
                        DepartmentCount[emp.Department]++;
                        DepartmentAvgSal[emp.Department] += emp.Salary;
                    }
                    else 
                    {
                        DepartmentCount[emp.Department]=1;
                        DepartmentAvgSal[emp.Department] =emp.Salary;
                    }
                }
                  
            foreach(var dept in DepartmentCount)    // adding the final counted value for each department dictionary Department Total count
                {
                    EmpDataReport.DepartmentTotalCount.Add(dept.Key,dept.Value);
                }
            

            /* Calculate average salary for each department Total salary for each deparment / total count in each department*/

            foreach(var dept in DepartmentAvgSal)
                {
                    deptAvgSal = Math.Round(
                        dept.Value / DepartmentCount[dept.Key],2);
                    EmpDataReport.DepartmentAverageSalary.Add(dept.Key,deptAvgSal);
                }
            
            /* Below sectin is to display all the requirement in the console*/

             Console.WriteLine("**********************************************");
             Console.WriteLine("*************  Employee Details **************");
             Console.WriteLine("**********************************************");
                foreach (var emp in employees)
                    {
                        Console.WriteLine(
                            $"Employee ID: {emp.EmpId} ; " +
                            $"Name: {emp.EmpName} ; " +
                            $"Department: {emp.Department}; " +
                            $"Salary: {emp.Salary}");   
                    }
             Console.WriteLine("**********************************************");


             Console.WriteLine("_______________________________________________________");
             Console.WriteLine("!!!!!!!!!!!!!  Employee Analysis Report !!!!!!!!!!!!!!!");
             Console.WriteLine("_______________________________________________________");
             Console.WriteLine("Total Employee Count is : "+ EmpDataReport.TotalEmployees);
             Console.WriteLine("Total Salary Expense : €"+ EmpDataReport.TotalSalaryEmployeeExpense);
             Console.WriteLine("Total Average Salary : €"+ EmpDataReport.AverageEmployeeSalary);
             Console.WriteLine("________________________________________________________");
             Console.WriteLine("Employees Salary Below 10000");
             foreach (var emp in EmpDataReport.EmployeeSalBelow10000)
                    {
                        Console.WriteLine(
                            $"Employee ID: {emp.EmpId} ; " +
                            $"Name: {emp.EmpName} ; " +
                            $"Department: {emp.Department}; " +
                            $"Salary: €{emp.Salary}"); 
                    }
             Console.WriteLine("________________________________________________________");
             Console.WriteLine("Employees Salary Above 60000");
             foreach (var emp in EmpDataReport.EmployeeSalAbove60000)
                    {
                        Console.WriteLine(
                            $"Employee ID: {emp.EmpId} ; " +
                            $"Name: {emp.EmpName} ; " +
                            $"Department: {emp.Department}; " +
                            $"Salary: €{emp.Salary}"); 
                    }
            Console.WriteLine("_____________________________________________________________________________________________");
            Console.WriteLine("The highest paid employee is:");
            Console.WriteLine($"{EmpDataReport.HighestPaid.EmpName};{EmpDataReport.HighestPaid.Department};€{EmpDataReport.HighestPaid.Salary}");
            Console.WriteLine("_____________________________________________________________________________________________");
            Console.WriteLine("The lowest paid employee is:");
            Console.WriteLine($"{EmpDataReport.LowestPaid.EmpName};{EmpDataReport.LowestPaid.Department};€{EmpDataReport.LowestPaid.Salary}");
            Console.WriteLine("_____________________________________________________________________________________________");
            Console.WriteLine(" Total Count of Employee by Department");
            foreach(var dept in EmpDataReport.DepartmentTotalCount)
                {
                    Console.WriteLine($"{dept.Key} : {dept.Value}");
                }
            Console.WriteLine("________________________________________________________");
            Console.WriteLine(" Total Average Salary by Department");
            foreach(var dept in EmpDataReport.DepartmentAverageSalary)
                {
                    Console.WriteLine($"{dept.Key} : € {dept.Value:F2}");
                }
            Console.WriteLine("________________________________________________________");
               
               //Writing all the details for Data Analysis class in Json file.
                try
                {
                    var options = new JsonSerializerOptions {WriteIndented = true};
                    string jsonReport = JsonSerializer.Serialize(EmpDataReport,options);
                    File.WriteAllText(OutputfileName, jsonReport);
                }
                catch(JsonException ex)
                {
                    Console.WriteLine("Json Exception !!!!!!!!!!!..\n ");
                    Console.WriteLine(ex.Message);
                }
            }
            catch (Exception ex)
            {
            Console.WriteLine($"Error : {ex.Message}");
            }
            
    }
    }
}