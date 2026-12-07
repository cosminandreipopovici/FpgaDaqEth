using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FpgaDaqEth
{
    internal class UdpFrame
    {
        public Byte[] Data = null;
        public String Direction;
        public UdpFrame(byte[] data, String direction, UInt16 len = 0)
        {
            Direction = direction;
            if (len != 0) Data = new byte[len];
            else Data = new byte[data.Length];
            for (int i = 0; i < Data.Length; i++) Data[i] = data[i];
        }
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            if (Direction != null) { sb.Append(Direction); sb.Append(" | "); }
            for (int i = 0; i < Data.Length; ++i) sb.Append(String.Format("{0:X2} ", Data[i]));
            sb.Append("\r\n");
            return sb.ToString();
        }

        public string PayloadToString()
        {
            if (Data[0] == 0x27)
            {
                StringBuilder sb = new StringBuilder();
                for (int i = 1; i <= 512; ++i) sb.Append(String.Format("{0:X2} ", Data[i]));
                return sb.ToString();
            }
            else return null;
        }

        public Byte[] PayloadToByteArray()
        {
            if (Data[0] == 0x27)
            {
                Byte[] bytes = new Byte[512];
                for (int i = 1; i <= 512; ++i) bytes[i - 1] = Data[i];
                return bytes;
            }
            else return null;
        }
    }
}
