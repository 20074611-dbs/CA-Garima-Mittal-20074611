/* The user will enter the city in the text box
   On buttonclick , a connection request is sent to server with city 
   Client can request city data multiple times in same server connection. 
   On each client request, a client socket is opened and closed 
   all connection will be closed on form exit 
*/

using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq.Expressions;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Net.WebSockets;

namespace Que2_WeatherClient;

public partial class Form1 : Form
{
        //InitializeComponent();
        public Label lblCity;
        public TextBox txtCity;
        public Button btnSearch;
        public Label lblResult;
        public Label lblTitle;
        private Socket clientSock;

        public Form1()
         {
            Text= "Weather Data";
            Size = new Size(700, 450);
            BackColor = Color.WhiteSmoke;

         lblTitle = new Label();
         lblTitle.Text="WEATHER INFORMATION SYSTEM";
         lblTitle.Font=new Font("Segoe UI",16,FontStyle.Bold);
         lblTitle.Location= new Point(120,20);
         lblTitle.AutoSize=true;

         lblCity = new Label();
         lblCity.Text="Enter the City :";
         lblCity.Location= new Point(100,80);
         lblCity.Width = 100;
         lblCity.Font=new Font("Segoe UI",16,FontStyle.Bold);
         lblCity.AutoSize=true;

         txtCity = new TextBox();
         txtCity.Location= new Point(180,80);
         txtCity.Width=250;
         txtCity.TextAlign=HorizontalAlignment.Center;

         btnSearch = new Button();
         btnSearch.Text="Get Details";
         btnSearch.ForeColor=Color.White;
         btnSearch.Font=new Font("Segoe UI",12,FontStyle.Bold);
         btnSearch.Location= new Point(260,130);
         btnSearch.AutoSize=true;
         btnSearch.BackColor=Color.SteelBlue;
         btnSearch.Click+=btnSearch_click;

         lblResult = new Label();
         lblResult.Text = "Details are :";
         lblResult.Location=new Point(100,200);
         lblResult.Size=new Size(500,150);
         lblResult.TextAlign=ContentAlignment.TopLeft;
         lblResult.BorderStyle=BorderStyle.FixedSingle;
         lblResult.BackColor=Color.GhostWhite;

         Controls.Add(lblTitle);
         Controls.Add(lblCity);
         Controls.Add(txtCity);
         Controls.Add(btnSearch);
         Controls.Add(lblResult);

         }  // constructor close
        public void btnSearch_click(object sender,EventArgs e)
            {
                string inputCity = txtCity.Text.Trim();
                string serverIp="127.0.0.1";
                int port=5000;
                string cityName= "";
                cityName =txtCity.Text.Trim();
                if(string.IsNullOrWhiteSpace(cityName) || cityName.All(char.IsDigit) )
                {
                    lblResult.Text="Please enter city name correctly";  // validation to check city is not empty or contains digit.
                    return;
                }
                 try
                 {  
                       
                    clientSock= new Socket(
                         AddressFamily.InterNetwork,
                         SocketType.Stream,
                         ProtocolType.Tcp
                                  );
                    clientSock.Connect(new IPEndPoint(IPAddress.Parse(serverIp),port));
                    Console.WriteLine("\n\n Connecting to Server .......");

                    byte[] sendMsg = Encoding.UTF8.GetBytes(inputCity);
                    clientSock.Send(sendMsg); // User input city sent to server 

                    byte[] receiveMsg = new byte[1024];
                    int size = clientSock.Receive(receiveMsg);

                    string response = Encoding.UTF8.GetString(receiveMsg,0,size);
                    Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
                    Console.WriteLine("              Response from Server          ");
                    Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
                    Console.WriteLine(response);

                /* lblResult will the response received from server. 
                It will show city data on successful search and data not available otherwise */
                    lblResult.Text=response; 
                }
                catch(SocketException ex) // catch Socket exception
                {
                    Console.WriteLine($"Socket Exception: {ex.Message}");  
                 }
                catch(NetworkInformationException ex)//catch Network Exception
                {
                    Console.WriteLine($" Network Exeception : {ex.Message}");
                }
                catch (Exception ex) //catch general exception 
                {
                    Console.WriteLine($" General Exeception : {ex.Message}");  
                
                }
            }
    
    protected override void OnFormClosing(FormClosingEventArgs e) // close all connection 
        {
            clientSock.Close();
            base.OnFormClosing(e);
            Console.WriteLine("Connection closed with Server.....");
            Environment.Exit(0);
            
        }

 }