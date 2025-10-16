using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.Net.Sockets;
using System.Diagnostics;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            //conexiunea cu bdd
            //foreach ( string ip in (ip-uri din bdd))
            {
                Socket sck = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

                IPEndPoint endPoint = new IPEndPoint(IPAddress.Parse("ip"), 8000); //trb si pt port o var.?
                sck.Connect(endPoint);

                string shell = "winget upgrade -h -all";
                byte[] shellbuf = Encoding.Default.GetBytes(shell);
                sck.Send(shellbuf, 0, shellbuf.Length, 0);

                byte[] buffer = new byte[255]; // buffer received command
                int rec = sck.Receive(buffer, 0, buffer.Length, 0); // receving

                Array.Resize(ref buffer, rec);
                string command;
                command = Encoding.Default.GetString(buffer); // recieved command from bytes to string

                // execute command
                Process p = new Process();
                p.StartInfo.WindowStyle = System.Diagnostics.ProcessWindowStyle.Hidden;
                p.StartInfo.CreateNoWindow = true;
                p.StartInfo.FileName = "cmd.exe";
                p.StartInfo.Arguments = "/C " + command;
                p.StartInfo.RedirectStandardOutput = true;
                p.StartInfo.RedirectStandardError = true;
                p.StartInfo.UseShellExecute = false;
                p.Start();
                string output = p.StandardOutput.ReadToEnd();
                string error = p.StandardError.ReadToEnd();

                // sending command output
                byte[] outputbuf = Encoding.Default.GetBytes(output);
                byte[] errorbuf = Encoding.Default.GetBytes(error);
                sck.Send(outputbuf, 0, outputbuf.Length, 0);
                sck.Send(errorbuf, 0, errorbuf.Length, 0);

                sck.Close();
            }

        }

    }
}