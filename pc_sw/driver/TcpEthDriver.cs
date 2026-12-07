using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace FpgaDaqEth
{
    internal class TcpEthDriver
    {
        private Socket socket = null;

        EndPoint remoteIpEndPoint = null;

        private static Boolean connected = false;
        public static Boolean IsConected() => connected;

        public TcpEthDriver()
        {

        }

        public void Connect()
        {
            try
            {
                if (connected) throw new ApplicationException("Socket already opened/connected");
                socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

                remoteIpEndPoint = new IPEndPoint(IPAddress.Parse("169.254.240.240"), Convert.ToInt32("64529"));
                socket.Connect(remoteIpEndPoint);
                connected = true;
            }
            catch (Exception e) { throw new ApplicationException("UdpEthDriver:Connect: " + e.Message); }
        }

        public void Disconnect()
        {
            try
            {
                if (!connected) throw new ApplicationException("Socket already closed/disconnected");
                socket?.Close();
                socket?.Dispose();
                socket = null;
                connected = false;
            }
            catch (Exception e) { throw new ApplicationException("UdpEthDriver:Disconnect: " + e.Message); }
        }

        public void SetReceivedTimeout(int tout) => socket.ReceiveTimeout = tout;
        public void ResReceivedTimeout() => socket.ReceiveTimeout = -1;

        public void Send(TcpFrame tcpFrame)
        {
            try
            {
                if (!connected) throw new ApplicationException("Socket already closed/disconnected");
                if (tcpFrame == null) throw new ApplicationException("Null frame");
                if (tcpFrame.Data.Length == 0) throw new ApplicationException("Empty frame");
                if (remoteIpEndPoint == null) throw new ApplicationException("Null remote end point");
                socket.SendTo(tcpFrame.Data, remoteIpEndPoint);
            }
            catch (Exception e) { throw new ApplicationException("UdpEthDriver:Send: " + e.Message); }
        }

        public void Receive(out TcpFrame tcpFrame)
        {
            try
            {
                if (!connected) throw new ApplicationException("Socket already closed/disconnected");
                if (remoteIpEndPoint == null) throw new ApplicationException("Null remote end point");
                Byte[] data = new Byte[700];
                socket.ReceiveFrom(data, ref remoteIpEndPoint);
                tcpFrame = new TcpFrame(data, null);
            }
            catch (Exception e) { throw new ApplicationException("UdpEthDriver:Receive: " + e.Message); }
        }
        public void Receive(int nrx, out TcpFrame tcpFrame) //with expected bytes to be returned
        {
            try
            {
                if (!connected) throw new ApplicationException("Socket already closed/disconnected");
                if (remoteIpEndPoint == null) throw new ApplicationException("Null remote end point");
                Byte[] data = new Byte[nrx];
                socket.ReceiveFrom(data, ref remoteIpEndPoint);
                tcpFrame = new TcpFrame(data, null);
            }
            catch (Exception e) { throw new ApplicationException("UdpEthDriver:Receive: " + e.Message); }
        }

        public void Transmit(TcpFrame inFrame, out TcpFrame outFrame)
        {
            try
            {
                Send(inFrame);
                Receive(out outFrame);
            }
            catch (Exception e) { throw new ApplicationException("UdpEthDriver:Transmit: " + e.Message); }
        }

        public void Transmit(TcpFrame inFrame, int nrx, out TcpFrame outFrame)
        {
            try
            {
                Send(inFrame);
                Receive(nrx, out outFrame);
            }
            catch (Exception e) { throw new ApplicationException("UdpEthDriver:Transmit: " + e.Message); }
        }

        public void Transmit_wTS(TcpFrame inFrame, out TcpFrame outFrame, out Double ns_elapsed)
        {
            Stopwatch sw = new Stopwatch();
            try
            {
                sw.Restart();
                Send(inFrame);
                Receive(out outFrame);
                sw.Stop();
                ns_elapsed = ((Double)sw.ElapsedTicks / Stopwatch.Frequency) * 1000000000;
                sw.Reset();
            }
            catch (Exception e) { ns_elapsed = 0; throw new ApplicationException("UdpEthDriver:Transmit: " + e.Message); }
        }
    }
}
