using System;
using System.Drawing;
using System.Linq.Expressions;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Net.WebSockets;
using System.Text.Json;
using System.Xml.Schema;

public class CityWeather  // class for weather data
{
    public string city {get;set;}="";
    public string county {get; set;}="";
    public double current_temperature_c{get;set;}
    public string current_conditions {get;set;}="";
    public double forecast_high_c{get;set;}
    public double forecast_low_c{get;set;}
    public string forecast_summary{get;set;}="";
}

public class CityWeatherData 
{
        public List<CityWeather> cities {get;set;}= new();
}

public class WeatherServer
{
    public static void Main()
    {
      int port=5000;  // port number 
      string filename="ireland_weather_10_cities.json"; // json file contating city json data
      
      /* Listner Socket created*/
      Socket Listener=new Socket(
                    AddressFamily.InterNetwork,
                    SocketType.Stream,
                    ProtocolType.Tcp);
        try
        {
            Listener.Bind(new IPEndPoint(IPAddress.Any,port));   //Bind
            Listener.Listen(5);                                           // Listen
            Console.WriteLine($"\n Server is running and listening to port {port}....");  
            
            while(true)
            {
                Console.WriteLine("\n Waiting for Client Connection....");
                Socket clientSock = Listener.Accept();               // Accept client request
                try
                {
                    Console.WriteLine("\n Client connected");
                    byte[] buffer = new byte[1024];               
                    int size= clientSock.Receive(buffer); // receive the client input
                    if (size ==0)
                    {
                        Console.WriteLine("No Data received from the Client side ");   
                        continue;
                    }

                    string request = Encoding.UTF8.GetString(buffer,0,size);
                    Console.WriteLine($"Client city received on server:{request}"); // to display and confirm if the same data has been received on server
                    String response ="Requested City Data not available";  //initalised but later replaced if city data is found
                    string clientCity = request.Trim();
                    string jsonFile = File.ReadAllText(filename); //reading the json file
                    
                    try
                    {
                        if(jsonFile !=null)
                        {
                        Console.WriteLine($"Json file opened for reading ......."); 
                        }
                    }
                    catch(JsonException ex)
                    {
                        Console.WriteLine($" Json File issue :{ex.Message}");
                    }


                    CityWeatherData cityData = JsonSerializer.Deserialize<CityWeatherData>(jsonFile); // Deserializing the data
                    //Console.WriteLine($" Json city :{cityData}");
                    if (cityData != null)
                    {
                        foreach(CityWeather cw in cityData.cities)
                        {
                           
                            if(clientCity.Trim().Equals(cw.city.Trim(),StringComparison.OrdinalIgnoreCase)) // compare client sent city with city in JSON data
                            {
                                response = $"\n City :{cw.city} "+
                                           $"\n County : {cw.county} "+
                                           $"\n Current Temperature(in C) : {cw.current_temperature_c.ToString()}" +
                                           $"\n Current Conditions : {cw.current_conditions}" +
                                           $"\n Forcast High Temperature(in C) : {cw.forecast_high_c.ToString()} " +
                                           $"\n Forecast Low Temperature(in C) : {cw.forecast_low_c.ToString()} " +
                                           $"\n Forecast Summary : {cw.forecast_summary}";
                                Console.WriteLine("City Data Available");
                                break;
                            }
                        }
                    }

                    byte[] response_buffer = new byte[1024];
                    response_buffer = Encoding.UTF8.GetBytes(response); // response generated above is encoded
                    clientSock.Send(response_buffer); //response sent to client

                    Console.WriteLine(" Response sent to client .....");
                }
                catch(SocketException ex) //Any Socket Exception
                {
                    Console.WriteLine($"Socket Message : { ex.Message}");
                }
                catch(NetworkInformationException ex) // NetworkInformation Exception
                {
                    Console.WriteLine($"Network InformationError  Message : { ex.Message}");
                }
                catch(Exception ex) // Any General exception message 
                {
                    Console.WriteLine($"General Exception Error  Message : { ex.Message}");
                }
                finally
                {
                    clientSock.Close();  // closing the client socket
                    Console.WriteLine(" Client Connection Closed.....");
                }
            }
        }
        catch(Exception ex)
        {
            Console.WriteLine($"GeneralError Message: {ex.Message}");
        }
        finally
        {
            Listener.Shutdown(SocketShutdown.Both);
            Console.WriteLine("Server Connection Completly Closed ...Good Bye !!!");
        }
    }
}