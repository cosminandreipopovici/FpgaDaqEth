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
    internal class UdpEthDriver
    {
        private Socket socket = null;
        EndPoint remoteIpEndPoint = null;
        private static Boolean connected = false;
        public static Boolean IsConected() => connected;
        public UdpEthDriver() { }

        public void Connect()
        {
            try
            {
                if (connected) throw new ApplicationException("Socket already opened/connected");
                socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
                socket.EnableBroadcast = true;
                socket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
                socket.Bind(new IPEndPoint(IPAddress.Parse("169.254.240.120"), Convert.ToInt32("55345")));
                remoteIpEndPoint = new IPEndPoint(IPAddress.Parse("169.254.240.240"), Convert.ToInt32("57345"));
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

        public void Send(UdpFrame udpFrame)
        {
            try
            {
                if (!connected) throw new ApplicationException("Socket already closed/disconnected");
                if (udpFrame == null) throw new ApplicationException("Null frame");
                if (udpFrame.Data.Length == 0) throw new ApplicationException("Empty frame");
                if (remoteIpEndPoint == null) throw new ApplicationException("Null remote end point");
                socket.SendTo(udpFrame.Data, remoteIpEndPoint);
            }
            catch (Exception e) { throw new ApplicationException("UdpEthDriver:Send: " + e.Message); }
        }

        public void Receive(out UdpFrame udpFrame)
        {
            try
            {
                if (!connected) throw new ApplicationException("Socket already closed/disconnected");
                if (remoteIpEndPoint == null) throw new ApplicationException("Null remote end point");
                Byte[] data = new Byte[1500];
                socket.ReceiveFrom(data, ref remoteIpEndPoint);
                udpFrame = new UdpFrame(data, null);
            }
            catch (Exception e) { throw new ApplicationException("UdpEthDriver:Receive: " + e.Message); }
        }

        public void Receive(int nrx, out UdpFrame udpFrame)
        {
            try
            {
                if (!connected) throw new ApplicationException("Socket already closed/disconnected");
                if (remoteIpEndPoint == null) throw new ApplicationException("Null remote end point");
                Byte[] data = new Byte[nrx];
                socket.ReceiveFrom(data, ref remoteIpEndPoint);
                udpFrame = new UdpFrame(data, null);
            }
            catch (Exception e) { throw new ApplicationException("UdpEthDriver:Receive: " + e.Message); }
        }

        public void Transmit(UdpFrame inFrame, out UdpFrame outFrame)
        {
            try
            {
                Send(inFrame);
                Receive(out outFrame);
            }
            catch (Exception e) { throw new ApplicationException("UdpEthDriver:Transmit: " + e.Message); }
        }

        public void Transmit(UdpFrame inFrame, int nrx, out UdpFrame outFrame)
        {
            try
            {
                Send(inFrame);
                Receive(nrx, out outFrame);
            }
            catch (Exception e) { throw new ApplicationException("UdpEthDriver:Transmit: " + e.Message); }
        }

        public void Transmit_wTS(UdpFrame inFrame, out UdpFrame outFrame, out Double ns_elapsed)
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
