using ScottPlot.Drawing.Colormaps;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FpgaDaqEth
{
    internal class SignalsCache
    {
        public List<Double> timestamps;
        public List<List<Double>> signals;
        public List<int> indexes;
        public List<Byte> bytes;
        public int BytesPerTx;
        public bool AlreadyPlottedOnce;

        public SignalsCache()
        {
            timestamps = new List<Double>();
            signals = new List<List<Double>>();
            indexes = null;
            bytes = new List<byte>();
            AlreadyPlottedOnce = false;
        }

        public void RegisterIndexesList(List<int> idxList)
        {
            indexes = idxList;
            for (int i = 0; indexes.Count > i; i++)
            {
                signals.Add(new List<double>());
            }
        }
        public void RegisterBytesPerTx(int bytesPerTx) => BytesPerTx = bytesPerTx;

        public void ClearStructures()
        {
            timestamps.Clear();
            foreach (List<Double> list in signals) list.Clear();
            signals.Clear();
            if (indexes != null) indexes.Clear();
            bytes.Clear();
        }

        public void Add_X_ValuesSet_DiffSizes(byte[] bytes, int BytesPerDio, int DiosPerTx, List<int> diosList)
        {
            int i = 0, j = 0;
            int pos = 1;

            for (i = 0; i < DiosPerTx; ++i)
            {
                UInt64 timestamp = 0;
                for (j = 0; j < 4; ++j)
                {
                    timestamp += (((UInt64)bytes[pos + j]) << (8 * (4 - j - 1)));
                }
                timestamps.Add((double)timestamp);

                int signal_cnt = 0;
                for (j = 4; j < BytesPerDio; ++j)
                {
                    Byte byt = bytes[j + pos];
                    for (int idx_bit = 7; idx_bit >= 0; idx_bit--)
                    {
                        signals[diosList[signal_cnt]].Add(((((Byte)(byt >> idx_bit) & 1) == 1) ? 0.1 : 0.0)/*+0.1d*signal_cnt*/);
                        signal_cnt++;
                    }
                }
                pos += BytesPerDio;
            }
        }

        public void ClearCache()
        {
            timestamps.Clear();
            foreach (List<double> signal in signals) signal.Clear();
        }

        public void DumpAllTimeStamps()
        {

            StreamWriter stream = new StreamWriter("timestamps_log.txt");
            for (int i = 0; i < timestamps.Count; ++i)
            {
                stream.WriteLine(timestamps[i].ToString());
            }
            stream.Flush();
            stream.Close();
        }

        public void LoadFromSomeFile()
        {
            if (AlreadyPlottedOnce == true)
            {
                timestamps.Clear();
                foreach (List<Double> list in signals) list.Clear();
                bytes.Clear();
            }
            else AlreadyPlottedOnce = true;

            string[] bytes_strings = File.ReadAllText("trace.txt").Split(' ');

            for (int i = 0; i < bytes_strings.Length - 1; ++i)
            {
                bytes.Add(Byte.Parse(bytes_strings[i], System.Globalization.NumberStyles.HexNumber));
            }

            int el_to_delete = bytes.Count % BytesPerTx;
            int cnt_init = bytes.Count;
            for (int i = 1; i <= el_to_delete; ++i) bytes.RemoveAt(cnt_init - i);

            StringBuilder sb_bytes_dumped = new StringBuilder();
            StringBuilder sb_bytes_dump16 = new StringBuilder();
            for (int i = 0; i < bytes.Count; i++)
            {
                sb_bytes_dumped.Append(String.Format("{0:X2} ", bytes[i]));
                if ((i % BytesPerTx) == BytesPerTx - 1) sb_bytes_dumped.Append("\r\n");

                sb_bytes_dump16.Append(String.Format("{0:X2} ", bytes[i]));
                if ((i % 16) == 15) sb_bytes_dump16.Append("\r\n");
            }

            if (File.Exists("trace_bytes_dump.txt")) File.Delete("trace_bytes_dump.txt");
            File.WriteAllText("trace_bytes_dump.txt", sb_bytes_dumped.ToString());

            if (File.Exists("trace_bytes_dump_16.txt")) File.Delete("trace_bytes_dump_16.txt");
            File.WriteAllText("trace_bytes_dump_16.txt", sb_bytes_dump16.ToString());

            bool first_ts = false;
            bool first_dt = false;

            byte[] ports_prev = new byte[BytesPerTx - 4];
            for (int i = 0; i < bytes.Count; i += BytesPerTx)
            {
                int m = i;

                UInt32 ts = (((UInt32)(bytes[m])) << 24) | (((UInt32)(bytes[m + 1])) << 16) | (((UInt32)(bytes[m + 2])) << 8) | (((UInt32)(bytes[m + 3])) << 0);

                if (first_ts == false) first_ts = true;
                else timestamps.Add(ts - 1);
                timestamps.Add(ts);


                int idx_pos = 0;
                if (first_dt == false) first_dt = true;
                else
                {
                    for (int j = m + 4; j < m + BytesPerTx; ++j)
                    {
                        Byte port = ports_prev[j - m - 4];
                        for (int k = 7; k >= 0; --k)
                        {
                            signals[idx_pos].Add(((((Byte)(port >> k) & 1) == 1) ? 0.1 : 0.0) + 0.1d * idx_pos);
                            idx_pos++;
                        }
                    }
                }
                idx_pos = 0;

                for (int j = m + 4; j < m + BytesPerTx; ++j)
                {
                    Byte port = bytes[j];
                    ports_prev[j - m - 4] = bytes[j];
                    for (int k = 7; k >= 0; --k)
                    {
                        signals[idx_pos].Add(((((Byte)(port >> k) & 1) == 1) ? 0.1 : 0.0) + 0.1d * idx_pos);
                        idx_pos++;
                    }
                }
            }
        }
    }
}
