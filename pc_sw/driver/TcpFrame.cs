using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FpgaDaqEth
{
    internal class TcpFrame
    {
        public Byte[] Data = null;
        public String Direction;
        public TcpFrame(byte[] data, String direction, UInt16 len = 0)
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
    }
}
