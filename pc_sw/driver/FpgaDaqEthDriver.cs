using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FpgaDaqEth
{
    public class FpgaDaqEthDriver
    {
        #region Private variables

        #region Driver and other handlers
        private UdpEthDriver udpEthDriver;
        private StreamWriter udpTrace;
        private SignalsCache signalsCache;
        private FpgaDaqEthGui gui;
        #endregion

        #region GUI component variables
        private StreamWriter stream = null;

        private String daqDiosMask;

        private TextBox log;

        private Panel[] dio_panels;

        private TextBox textBox_versions;

        private TextBox textBox_DaqDIOsMask;

        private ProgressBar progressBarSlave;
        private TextBox textBoxFlashSlave;
        //private Panel panelSlaveFlashBusy;
        private String slaveBinForUpdateFileName;

        private ProgressBar progressBarFlashMaster;
        private TextBox textBoxFlashMaster;
        private String masterBinForUpdateFileName;

        private ScottPlot.FormsPlot formsPlot_DAQ;

        
        #endregion

        #region Function Codes (FCs)
        #region Timestamp Writer Function Codes (FC)
        private static readonly Byte FC_TS_Req_PreSync = 0xC0;
        private static readonly Byte FC_TS_Res_PreSync = 0x3F;

        private static readonly Byte FC_TS_Req_Sync = 0xC1;

        private static readonly Byte FC_TS_Req_FollowUp = 0xC2;
        private static readonly Byte FC_TS_Res_PtpDelReq = 0x3D;

        private static readonly Byte FC_TS_Req_PtpDelRes = 0xC3;
        private static readonly Byte FC_TS_Res_Conf = 0x3C;
        #endregion

        #region Register File Operation Function Codes (FC)
        private static readonly Byte FC_RF_Req_Wr = 0xF0;
        //private static readonly Byte FC_RF_Res_Wr = 0x0F;

        private static readonly Byte FC_RF_Req_Rd = 0xF1;
        //private static readonly Byte FC_RF_Res_Rd = 0x0E;

        private static readonly Byte FC_RF_Req_Rs = 0xF2;
        //private static readonly Byte FC_RF_Res_Rs = 0x0D;
        #endregion

        #region SPI Communication Function Codes (FC)
        private static readonly Byte FC_SP_Req_Test = 0xDF;
        //private static readonly Byte FC_SP_Res_Test = 0x20;
        #endregion

        #region Flash Memory and Slaves Configuration Function Codes(FC)
        private static readonly Byte FC_SF_REQ_G_STT = 0xA1;
        //private static readonly Byte FC_SF_RES_G_STT = 0x5E;

        private static readonly Byte FC_SF_REQ_W_8BY = 0xA2;
        //private static readonly Byte FC_SF_RES_W_8BY = 0x5D;

        private static readonly Byte FC_SF_REQ_S_WEN = 0xA3;
        //private static readonly Byte FC_SF_RES_S_WEN = 0x5C;

        private static readonly Byte FC_SF_REQ_S_WDS = 0xA4;
        //private static readonly Byte FC_SF_RES_S_WDS = 0x5B;

        private static readonly Byte FC_SF_REQ_C_ERS = 0xA8;
        //private static readonly Byte FC_SF_RES_C_ERS = 0x57;

        private static readonly Byte FC_SF_REQ_G_DON = 0xA9;
        //private static readonly Byte FC_SF_RES_G_DON = 0x56;

        private static readonly Byte FC_SF_REQ_F_8BY = 0xAA;
        //private static readonly Byte FC_SF_RES_F_8BY = 0x55;

        private static readonly Byte FC_SF_REQ_G_SCF = 0xAB;
        //private static readonly Byte FC_SF_RES_G_SCF = 0x54;
        #endregion
        #endregion

        #region DAQ Constants
        private static readonly Byte DAQ_Num_Addr = 0x04;
        private static readonly Byte DAQ_Lst_Addr = 0x05;

        private static readonly Byte Adr_31302928 = 0x07;
        private static readonly Byte Adr_27262524 = 0x08;
        private static readonly Byte Adr_23222120 = 0x09;
        private static readonly Byte Adr_19181716 = 0x0A;
        private static readonly Byte Adr_15141312 = 0x0B;
        private static readonly Byte Adr_11100908 = 0x0C;
        private static readonly Byte Adr_07060504 = 0x0D;
        private static readonly Byte Adr_03020100 = 0x0E;

        private const Byte ACQ_Status_DAQ_NotEnabled = 0x00;
        private const Byte ACQ_Status_DAQ_Enabled = 0x01;
        private const Byte ACQ_Status_DAQ_Suspend = 0x02;
        private const Byte ACQ_Status_DAQ_HasStopped = 0x03;
        private const Byte ACQ_Status_DAQ_MemReadComplete = 0x04;

        private static readonly String Acq_Status_Str_NotEnabled = "DAQ_NotEnabled";
        private static readonly String Acq_Status_Str_Enabled = "DAQ_Enabled";
        private static readonly String Acq_Status_Str_Suspend = "DAQ_Suspend";
        private static readonly String Acq_Status_Str_HasStopped = "DAQ_HasStopped";
        private static readonly String Acq_Status_Str_MemReadComplete = "DAQ_MemReadComplete";

        private static readonly String ReadProgress_Max = " / 268435456";

        //private static readonly bool TRACE_ON = true;
        private static readonly bool DEBUG_AND_LOG_ON = false;

        //private static readonly Byte Daq_Transfer_OFF = 0x10;
        //private static readonly Byte Daq_Transfer_ON  = 0x20;

        #endregion

        #region Other variables
        private int Wait_MS;
        private int Wait_CY;
        private String Wait_Op;
        #endregion

        #region Concurrent Structures
        private ConcurrentQueue<byte[]> framesCQ;
        private ConcurrentDictionary<String, Boolean> threads;
        private ConcurrentDictionary<String, String> statuses;
        private ConcurrentDictionary<String, Byte> daqOptions;
        private ConcurrentDictionary<int, Byte[]> diosCurrentState;

        private ConcurrentDictionary<int, String> dict_DIOs;
        private ConcurrentDictionary<int, ToolTip> dict_TTs;

        
        #endregion

        #region DAQ aux Variables
        private int BytesToSend_Num;
        private List<int> diosIndexes;
        private bool Daq_Suspended = false;
        #endregion

        #endregion

        #region aux functions
        #endregion

        #region Constructor
        public FpgaDaqEthDriver()
        {
            try
            {
                udpTrace = null;

                daqDiosMask = "00000001";

                log = null;
                dio_panels = null;

                textBox_versions = null;
                textBox_DaqDIOsMask = null;

                progressBarFlashMaster = null;
                textBoxFlashMaster = null;

                progressBarSlave = null;
                textBoxFlashSlave = null;

                masterBinForUpdateFileName = "master.bin";
                slaveBinForUpdateFileName = "top.bin";

                formsPlot_DAQ = null;

                Wait_MS = 1000;
                Wait_CY = 16;
                Wait_Op = "operation";

                udpEthDriver = new UdpEthDriver();
                framesCQ = new ConcurrentQueue<byte[]>();

                threads = new ConcurrentDictionary<String, Boolean>(5, 9);
                statuses = new ConcurrentDictionary<String, String>(5, 9);
                daqOptions = new ConcurrentDictionary<string, byte>(5, 5);

                threads.TryAdd("trc", false);
                threads.TryAdd("acq", false);
                threads.TryAdd("wat", false);
                threads.TryAdd("upd", false);

                statuses.TryAdd("acqStatus", "Acq_Status_Str_NotEnabled");
                statuses.TryAdd("readProgress", "0" + ReadProgress_Max);
                statuses.TryAdd("wr_addr", "0");
                statuses.TryAdd("rd_addr", "0");
                statuses.TryAdd("daq_state", "0");
                statuses.TryAdd("freeop", "1");

                daqOptions.TryAdd("suspend", 0x00);

                diosCurrentState = new ConcurrentDictionary<int, byte[]>(5,1);
                diosCurrentState.TryAdd(0,new Byte[32]);

                signalsCache = new SignalsCache();

                diosIndexes = new List<int>();
                diosIndexes.Clear();

                gui = new FpgaDaqEthGui(this);

                textBox_DaqDIOsMask.Text = daqDiosMask;
            }
            catch (Exception e) { throw new ApplicationException("FpgaDaqEthDriver:Constructor: " + e.Message); }
        }
        public void Register_log(TextBox tblog) => log = tblog; 
        public void Register_progressBarFlashMaster(ProgressBar progressBar) => progressBarFlashMaster = progressBar;
        public void Register_textBoxFlashMaster(TextBox textBox) => textBoxFlashMaster = textBox;
        public void Register_progressBarSlave(ProgressBar progressBar) => progressBarSlave = progressBar;
        public void Register_textBoxFlashSlave(TextBox textBox) => textBoxFlashSlave = textBox;
        public void Register_formsPlot_DAQ(ScottPlot.FormsPlot formsPlot) => formsPlot_DAQ = formsPlot;
        public void Register_textBox_versions(TextBox textBox) => textBox_versions = textBox;
        public void Register_textBox_DaqDIOsMask(TextBox textBox)
        { 
            textBox_DaqDIOsMask = textBox;
            textBox_DaqDIOsMask.Text = daqDiosMask;
        }
        public void Register_dio_panels(Panel[] panels) 
        { 
            dio_panels = panels;

            dict_DIOs = new ConcurrentDictionary<int, string>(10, 256);
            for (int i = 0; i < 256; ++i) dict_DIOs.TryAdd(i, String.Format("DIO[{0}]", i));

            dict_TTs = new ConcurrentDictionary<int, ToolTip>(10, 256);
            for (int i = 0; i < 256; ++i)
            {
                dict_TTs.TryAdd(i, new ToolTip());
                dict_TTs[i].SetToolTip(dio_panels[i], dict_DIOs[i]);
            }
        }
        private String GetTimestamp() => DateTime.Now.ToString("MM_dd__HH:mm:ss");
        private void LogMessage(String s)
        {
            log.Text = ((log.Lines.Count() >= 99) ? String.Format("{0}\r\n", s) : String.Format("{0}{1}\r\n", log.Text, s));
            log.SelectionStart = log.Text.Length;
            log.ScrollToCaret();
        }
        #endregion

        #region UDP Connection Management
        public void Connect()
        {
            String Identity;
            String Versions;
            try
            {
                
                if (Connected()) throw new ApplicationException("Already connected");

                if (OpsBlocked())
                {
                    Identity = "0"; Versions = "0"; return;
                }
                else Block_Ops();

                if (DEBUG_AND_LOG_ON) udpTrace = new StreamWriter("AllUdpLogs_" + GetTimestamp() + ".txt", false);

                bool MasterIsConfigured = false;
                while (MasterIsConfigured == false)
                {
                    MasterIsConfigured = GetFpgaDaqEthAvailable();
                    Thread.Sleep(1);
                }
                udpEthDriver.Connect();

                bool SlavesAreConfigured = false;
                while (SlavesAreConfigured == false)
                {
                    SlavesAreConfigured = Do_AllSlaves_Are_Configured();
                    Thread.Sleep(1);
                }

                Do_RF_Read(0x00, out UInt32 identity);
                Do_RF_Read(0x01, out UInt32 versions);

                Do_SPI_Transfer_B(new byte[] { FC_SP_Req_Test, 0x41, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 }, out byte[] slaveVersionBytes);

                Identity = String.Format("{0:X8}", identity);
                Versions = String.Format("M_HW = {0:X2}.{1:X2} | M_FW = {2:X2}.{3:X2} || S_HW = {4:X2}.{5:X2} | S_FW = {6:X2}.{7:X2}",
                    ((Byte)((versions >> 24) & 0xFF)), ((Byte)((versions >> 16) & 0xFF)), ((Byte)((versions >> 8) & 0xFF)), ((Byte)((versions >> 0) & 0xFF)),
                    slaveVersionBytes[33], slaveVersionBytes[34], slaveVersionBytes[35], slaveVersionBytes[36]
                    );
                textBox_versions.Text = String.Format("{0} || {1}", Identity, Versions);

                Do_DAQ_SetListAndNum(daqDiosMask);

                Freee_Ops();
            }
            catch (Exception e) { Freee_Ops(); throw new ApplicationException("FpgaDaqEthDriver:Connecting: " + e.Message); }
        }
        public void Disconnect()
        {
            try
            {
                if (!Connected()) throw new ApplicationException("Already disconnected");
                udpEthDriver.Disconnect();
                if (DEBUG_AND_LOG_ON) udpTrace.Flush();
                if (DEBUG_AND_LOG_ON) udpTrace.Close();
            }
            catch (Exception e) { Freee_Ops(); throw new ApplicationException("FpgaDaqEthDriver:Disconnecting: " + e.Message); }
        }
        public static Boolean Connected() => UdpEthDriver.IsConected();
        #endregion

        #region Timestamp Synchronization
        public void RegisterStreamWriter(StreamWriter writer) => stream = writer;

        private static UInt64 GetNanoSecondX10()
        {
            double timestamp = Stopwatch.GetTimestamp();
            double nanoseconds = 1_000_000_00.0 * timestamp / Stopwatch.Frequency; //multiplied by 10e8 'cause FPGA's timestamp is multiple of 10ns

            return (UInt64)(nanoseconds);
        }
        private static Byte[] GetTimestampBytes(UInt64 ts)
        {
            Byte[] bytes = new Byte[8];
            for (int i = 0; i < 8; ++i)
            {
                bytes[i] = (Byte)((ts >> (8 * (i))) & 0xFF);
            }
            return bytes;
        }

        public void Do_TS_Synchronization(out string diffResult)
        {
            diffResult = "";
            try
            {
                if (!Connected()) throw new ApplicationException("Not connected");

                Byte[] bytes_in = new Byte[11];
                UdpFrame txf = null, rxf = null, raux = null;

                //Presync Exchange
                bytes_in[0] = FC_TS_Req_PreSync;
                Byte[] TO_bytes = GetTimestampBytes(GetNanoSecondX10());
                for (int i = 0; i < 8; ++i) bytes_in[i + 1] = TO_bytes[i];
                bytes_in[9] = 0x00;
                bytes_in[10] = 0x00;
                //bytes_in[10] = Checksum(bytes_in);
                txf = new UdpFrame(bytes_in, "TX", 11);
                if (DEBUG_AND_LOG_ON) udpTrace.Write(txf.ToString());
                udpEthDriver.Transmit(txf, out raux);
                rxf = new UdpFrame(raux.Data, "RX", raux.Data[9]);
                if (DEBUG_AND_LOG_ON) udpTrace.Write(rxf.ToString());
                if (rxf.Data[0] != FC_TS_Res_PreSync) throw new ApplicationException("Wrong FC received [0]");
                //if (Checksum(rxf.Data) != rxf.Data[10]) throw new ApplicationException("Wrong CS received [0]");
                //
                Thread.Sleep(5);
                //Sync Req Send
                bytes_in[0] = FC_TS_Req_Sync;
                for (int i = 1; i < 10; ++i) bytes_in[i] = 0x00;
                bytes_in[10] = 0x00;
                //bytes_in[10] = Checksum(bytes_in);
                txf = new UdpFrame(bytes_in, "TX", 11);
                if (DEBUG_AND_LOG_ON) udpTrace.Write(txf.ToString());
                udpEthDriver.Send(txf);
                Byte[] T1_bytes = GetTimestampBytes(GetNanoSecondX10());

                //Follow-Up - DelayReq Exchange
                bytes_in[0] = FC_TS_Req_FollowUp;
                for (int i = 0; i < 8; ++i) bytes_in[i + 1] = T1_bytes[i];
                bytes_in[9] = 0;
                bytes_in[10] = 0x00;
                //bytes_in[10] = Checksum(bytes_in);
                txf = new UdpFrame(bytes_in, "TX", 11);
                if (DEBUG_AND_LOG_ON) udpTrace.Write(txf.ToString());
                udpEthDriver.Transmit(txf, out raux);
                Byte[] T4_bytes = GetTimestampBytes(GetNanoSecondX10());
                rxf = new UdpFrame(raux.Data, "RX", raux.Data[9]);
                if (DEBUG_AND_LOG_ON) udpTrace.Write(rxf.ToString());
                if (rxf.Data[0] != FC_TS_Res_PtpDelReq) throw new ApplicationException("Wrong FC received [1]");
                //if (Checksum(rxf.Data) != rxf.Data[10]) throw new ApplicationException("Wrong CS received [1]");                
                UInt64 diff1 = 0;
                for (int i = 0; i < 8; ++i) diff1 |= (((UInt64)rxf.Data[i + 1]) << (8 * i));
                //diff = ~diff;

                Thread.Sleep(1);
                //DelayRes - Conf Exchange
                bytes_in[0] = FC_TS_Req_PtpDelRes;
                for (int i = 0; i < 8; ++i) bytes_in[i + 1] = T4_bytes[i];
                bytes_in[9] = 0;
                bytes_in[10] = 0x00;
                //bytes_in[10] = Checksum(bytes_in);
                txf = new UdpFrame(bytes_in, "TX", 11);
                if (DEBUG_AND_LOG_ON) udpTrace.Write(txf.ToString());
                udpEthDriver.Transmit(txf, out raux);
                rxf = new UdpFrame(raux.Data, "RX", raux.Data[9]);
                if (DEBUG_AND_LOG_ON) udpTrace.Write(rxf.ToString());
                if (rxf.Data[0] != FC_TS_Res_Conf) throw new ApplicationException("Wrong FC received [2]");
                //if (Checksum(rxf.Data) != rxf.Data[10]) throw new ApplicationException("Wrong CS received [2]");
                UInt64 diff2 = 0;
                for (int i = 0; i < 8; ++i) diff2 |= (((UInt64)rxf.Data[i + 1]) << (8 * i));


                String diff1Result = String.Format("{0:X16} | {1} ns | {2} us | {3} ms", diff1, (diff1 * 10), ((diff1 * 10 / 1000)), (diff1 * 10 / 1000000));
                //String diff2Result = String.Format("{0:X16} | {1} ns | {2} us | {3} ms", diff2, (diff2 * 10), ((diff2 * 10 / 1000)), (diff2 * 10 / 1000000));


                //UInt64 diff = diff1+diff2;
                //String diffsResult = String.Format("{0:X16} | {1} ns | {2} us | {3} ms", diff, (diff * 10), ((diff * 10 / 1000)), (diff * 10 / 1000000));

                //diffResult = diff1Result + "\r\n" + diff2Result;
                diffResult = diff1Result;
                if (stream != null) stream.Write(diffResult + "\r\n");
                //DelayResp-Confirmation Exchange
                /*bytes_in[0] = FC_TS_Req_List[2];
                //Byte[] T4_bytes = GetTimestampBytes(GetNanoSecondX10());
                for (int i = 0; i < 8; ++i) bytes_in[i + 1] = T4_bytes[i];
                bytes_in[9] = 0x00;
                bytes_in[10] = 0x00;
                //bytes_in[10] = Checksum(bytes_in);
                txf = new UdpFrame(bytes_in, "TX", 11);
                udpTrace.AppendText(txf.ToString());
                udpEthDriver.Transmit(txf, out raux);
                rxf = new UdpFrame(raux.Data, "RX", raux.Data[9]);
                udpTrace.AppendText(rxf.ToString());
                if (rxf.Data[0] != FC_TS_Res_List[2]) throw new ApplicationException("Wrong FC received [2]");
                //if (Checksum(rxf.Data) != rxf.Data[10]) throw new ApplicationException("Wrong CS received [2]");
                UInt64 diff = 0;
                for(int i=0;i<8;++i) diff|= (((UInt64)rxf.Data[i+1])<<(8*i));
                //diff = ~diff;
                diffResult = String.Format("{0:X16} | {1} ns | {2} us | {3} ms",diff,(diff*10),((diff * 10/1000)), (diff * 10/1000000));
                //*/
            }
            catch (Exception e) { throw new ApplicationException("" + e.Message + Environment.NewLine); }
        }
        #endregion

        #region RF Operation Functions
        private void Do_RF_Write(Byte address, UInt32 data)
        {
            try
            {
                UdpFrame txf = null, rxf = null/*, raux = null*/;
                if (!Connected()) throw new ApplicationException("Not connected");

                Byte[] datain = new Byte[11];
                datain[0] = FC_RF_Req_Wr;
                datain[1] = address;
                for (int i = 0; i < 4; ++i) datain[i + 2] = (Byte)((data >> ((4 - i - 1) * 8)) & 0xFF);
                for (int i = 6; i < 11; ++i) datain[i] = 0x00;
                txf = new UdpFrame(datain, "TX", 11);
                if (DEBUG_AND_LOG_ON) udpTrace.Write(txf.ToString());

                udpEthDriver.Transmit(txf, out UdpFrame outframe);

                rxf = new UdpFrame(outframe.Data, "RX", outframe.Data[6]);
                if (DEBUG_AND_LOG_ON) udpTrace.Write(rxf.ToString());

                if (rxf.Data[0] != (Byte)(~(datain[0]))) throw new ApplicationException("Wrong FC received");
                if (rxf.Data[1] != 0x00) throw new ApplicationException("Register is not read-only!");
            }
            catch (Exception e) { throw new ApplicationException("FpgaDaqEthDriver:RF_Write: " + e.Message + Environment.NewLine); }
        }
        private void Do_RF_Reset(Byte address)
        {
            try
            {
                UdpFrame txf = null, rxf = null/*, raux = null*/;
                if (!Connected()) throw new ApplicationException("Not connected");

                Byte[] datain = new Byte[11];
                datain[0] = FC_RF_Req_Rs;
                datain[1] = address;
                for (int i = 2; i < 11; ++i) datain[i] = 0x00;
                txf = new UdpFrame(datain, "TX", 11);

                if (DEBUG_AND_LOG_ON) udpTrace.Write(txf.ToString());

                udpEthDriver.Transmit(txf, out UdpFrame outframe);

                rxf = new UdpFrame(outframe.Data, "RX", outframe.Data[6]);
                if (DEBUG_AND_LOG_ON) udpTrace.Write(rxf.ToString());

                if (rxf.Data[0] != (Byte)(~(datain[0]))) throw new ApplicationException("Wrong FC received");
            }
            catch (Exception e) { throw new ApplicationException("FpgaDaqEthDriver:RF_Reset: " + e.Message + Environment.NewLine); }
        }
        private void Do_RF_Read(Byte address, out UInt32 data)
        {
            data = 0;
            try
            {
                UdpFrame txf = null, rxf = null;
                if (!Connected()) throw new ApplicationException("Not connected");

                Byte[] datain = new Byte[11];
                datain[0] = FC_RF_Req_Rd;
                datain[1] = address;
                for (int i = 2; i < 11; ++i) datain[i] = 0x00;
                txf = new UdpFrame(datain, "TX", 11);
                if (DEBUG_AND_LOG_ON) udpTrace.Write(txf.ToString());

                udpEthDriver.Transmit(txf, out UdpFrame outframe);

                rxf = new UdpFrame(outframe.Data, "RX", outframe.Data[6]);
                if (DEBUG_AND_LOG_ON) udpTrace.Write(rxf.ToString());

                if (rxf.Data[0] != (Byte)(~(datain[0]))) throw new ApplicationException("Wrong FC received");
                if (rxf.Data[1] != address) throw new ApplicationException("Reading error!");

                for (int i = 0; i < 4; ++i) data |= (UInt32)(rxf.Data[i + 2] << ((4 - i - 1) * 8));
            }
            catch (Exception e) { throw new ApplicationException("FpgaDaqEthDriver:RF_Read: " + e.Message + Environment.NewLine); }
        }
        #endregion

        #region Digital Data Acquisition and Transfer 
        private String Get_AcqStatus() => statuses["acqStatus"];
        private String Get_ReadProgress() => statuses["readProgress"];
        private String Get_Wr_Addr() => statuses["wr_addr"];
        private String Get_Rd_Addr() => statuses["rd_addr"];
        private String Get_DaqStat() => statuses["daq_state"];
        public void Set_DaqSuspend(bool on) => daqOptions["suspend"] = (Byte)((on == true) ? 0x11 : 0x00);
        private void RequestDaqData(out UdpFrame txDaqFrame, out UdpFrame rxDaqFrame, out bool isDaqData, out byte acqStatus, out UInt32 wr_addr, out UInt32 rd_addr, out Byte daq_state)
        {
            try
            {
                rxDaqFrame = null;
                isDaqData = false;
                acqStatus = 0xFF;
                wr_addr = 0xFFFFFFFF;
                rd_addr = 0xFFFFFFFF;
                daq_state = 0xFF;

                byte[] TX_Bytes = new byte[11];
                TX_Bytes[0] = 0xD0;

                if (daqOptions["suspend"] == 0x11) Daq_Suspended = true;
                udpEthDriver.SetReceivedTimeout(100);
                TX_Bytes[1] = daqOptions["suspend"];
                for (int i = 2; i <= 9; ++i) TX_Bytes[i] = 0x00;
                TX_Bytes[10] = 0x00;

                UdpFrame txf = null, outframe = null;

                txf = new UdpFrame(TX_Bytes, "TX", 11);

                udpEthDriver.Transmit(txf, out outframe);



                if (outframe.Data[0] == 0x27)
                {
                    txDaqFrame = txf;
                    rxDaqFrame = new UdpFrame(outframe.Data, "RX", (UInt16)((((UInt16)outframe.Data[514]) << 8) + (UInt16)outframe.Data[515]));
                    isDaqData = true;
                    acqStatus = 0xFF;
                    wr_addr = 0xFFFFFFFF;
                    rd_addr = 0xFFFFFFFF;
                }
                else if (outframe.Data[0] == 0x26)
                {
                    txDaqFrame = txf;
                    rxDaqFrame = new UdpFrame(outframe.Data, "RX", (UInt16)((UInt16)outframe.Data[43]));
                    isDaqData = false;
                    acqStatus = outframe.Data[1];
                    wr_addr = (((UInt32)outframe.Data[34]) << 24) | (((UInt32)outframe.Data[35]) << 16) | (((UInt32)outframe.Data[36]) << 8) | (((UInt32)outframe.Data[37]) << 0);
                    rd_addr = (((UInt32)outframe.Data[38]) << 24) | (((UInt32)outframe.Data[39]) << 16) | (((UInt32)outframe.Data[40]) << 8) | (((UInt32)outframe.Data[41]) << 0);
                    daq_state = outframe.Data[42];
                }
                else
                {
                    txDaqFrame = null;
                    rxDaqFrame = null;
                    isDaqData = false;
                    wr_addr = 0xFFFFFFFF;
                    rd_addr = 0xFFFFFFFF;
                    daq_state = 0xFF;
                }
            }
            catch (Exception)
            {
                txDaqFrame = null;
                rxDaqFrame = null;
                isDaqData = false;
                acqStatus = 0xFF;
                wr_addr = 0xFFFFFFFF;
                rd_addr = 0xFFFFFFFF;
                daq_state = 0xFF;
            }
        }
        private void RequestDaqDataAuto(out UdpFrame rxDaqFrame)
        {
            try
            {
                rxDaqFrame = null;
                UdpFrame outframe = null;

                udpEthDriver.Receive(out outframe);

                if (outframe.Data[0] == 0x27)
                {
                    rxDaqFrame = new UdpFrame(outframe.Data, "RX", (UInt16)((((UInt16)outframe.Data[514]) << 8) + (UInt16)outframe.Data[515]));
                }
                //if (outframe.Data[513] == 0x00) Daq_Suspended = false;
            }
            catch (Exception)
            {
                udpEthDriver.ResReceivedTimeout();
                rxDaqFrame = null;
            }
        }
        public void Do_DAQ_Start(String iosMaskList)
        {
            if (!Connected()) throw new ApplicationException("Not connected");
            if (OpsBlocked()) throw new ApplicationException("Other operation in progress...");

            if (threads["acq"] == false)
            {
                Block_Ops();
                Do_DAQ_SetListAndNum(iosMaskList);
                Thread.Sleep(5); //modif 20

                Do_SPI_Transfer_B(new byte[] { FC_SP_Req_Test, 0xC2, 0x00, 0x00, 0x00, 0x01, 0x00, 0x00, 0x00, 0x00 }, out _);
                Thread.Sleep(5); //modif 10

                threads["trc"] = true;
                new Thread(new ThreadStart(Thread_MakeTraceFile)).Start();
                Thread.Sleep(5); //modif 20

                threads["upd"] = true;
                new Thread(new ThreadStart(Thread_UpdateStates)).Start();
                Thread.Sleep(5);
                //
                new Thread(new ThreadStart(ThreadStart_DAQ)).Start();
                threads["acq"] = true;
            }
        }
        private void ThreadStart_DAQ()
        {
            try
            {
                daqOptions["suspend"] = 0x00;

                int readProgressVal = 0;

                Do_RF_Read(0x2, out UInt32 daqParm);

                daqParm |= ((UInt32)1u << 4);

                Do_RF_Write(0x2, daqParm);
                Thread.Sleep(1);

                while (threads["acq"] == true)
                {
                    UdpFrame rxDaqFrame = null;
                    if (Daq_Suspended == false)
                    {
                        RequestDaqData(out UdpFrame txDaqFrame, out rxDaqFrame, out bool isDaqData, out byte ackStatus, out UInt32 wr_addr, out UInt32 rd_addr, out Byte daq_state);
                        if (rxDaqFrame != null)
                        {
                            if (isDaqData == false)
                            {
                                statuses["wr_addr"] = wr_addr.ToString();
                                statuses["rd_addr"] = rd_addr.ToString();
                                statuses["daq_state"] = daq_state.ToString();
                                Do_DAQ_Update_DIOsCurrentState(rxDaqFrame.Data);
                                switch (ackStatus)
                                {
                                    case ACQ_Status_DAQ_NotEnabled: statuses["acqStatus"] = Acq_Status_Str_NotEnabled; break;
                                    case ACQ_Status_DAQ_Enabled: statuses["acqStatus"] = Acq_Status_Str_Enabled; break;
                                    case ACQ_Status_DAQ_Suspend: statuses["acqStatus"] = Acq_Status_Str_Suspend; break;
                                    case ACQ_Status_DAQ_HasStopped: statuses["acqStatus"] = Acq_Status_Str_HasStopped; break;
                                    case ACQ_Status_DAQ_MemReadComplete: statuses["acqStatus"] = Acq_Status_Str_MemReadComplete; threads["acq"] = false; break;
                                    default: statuses["acqStatus"] = "UnknownStatus"; break;
                                }
                            }
                        }
                    }
                    else
                    {
                        RequestDaqDataAuto(out rxDaqFrame);
                        if (rxDaqFrame != null)
                        {
                            framesCQ.Enqueue(rxDaqFrame.PayloadToByteArray());
                            readProgressVal += 512;
                            statuses["readProgress"] = readProgressVal.ToString() + ReadProgress_Max;
                        }
                        else
                        {
                            statuses["acqStatus"] = Acq_Status_Str_MemReadComplete;
                            Daq_Suspended = false;
                            break;
                        }
                    }
                }

                daqParm &= (~((UInt32)1u << 4)); //Disable DAQ On Master              
                Do_RF_Write(0x2, daqParm);
                Thread.Sleep(1);

                Do_RF_Write(0x2, (daqParm | ((UInt32)1u << 9))); //Clear all Memory Registers  //0x200
                Thread.Sleep(1);

                Do_RF_Write(0x2, (daqParm | ((UInt32)1u << 8))); //Clear all RegFile Registers //0x100
                Thread.Sleep(1);

                for (int k = 0; k < 3; ++k) // Disable DAQ Suspend
                {
                    UdpFrame tx_fr = new UdpFrame(new byte[] { 0xD0, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 }, "TX", 11);
                    udpEthDriver.Transmit(tx_fr, out UdpFrame rx_fr);
                    Thread.Sleep(1);
                }
                while (!framesCQ.IsEmpty) { }
                framesCQ.Enqueue(new byte[2] { 0xC, 0xA });
                threads["acq"] = false;
                threads["upd"] = false;
                Do_SPI_Transfer_B(new byte[] { FC_SP_Req_Test, 0xC2, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 }, out _);
                Thread.Sleep(1);
                Freee_Ops();
                MessageBox.Show("DAQ Stopped");
            }
            catch (Exception e)
            {
                threads["trc"] = false;
                threads["acq"] = false;
                threads["upd"] = false;
                Do_SPI_Transfer_B(new byte[] { FC_SP_Req_Test, 0xC2, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 }, out _);
                Thread.Sleep(1);
                Freee_Ops();
                MessageBox.Show("DAQ Stopped. Exception: " + e.Message);
                throw new ApplicationException("DAQ Stopped. Exception:" + e.Message);
            }

        }
        private void Thread_MakeTraceFile()
        {
            try
            {
                StreamWriter srt = null;
                if (File.Exists("trace.txt")) File.Delete("trace.txt");
                srt = new StreamWriter("trace.txt", false);
                while (threads["trc"] == true)
                {
                    if (framesCQ.IsEmpty == false)
                    {
                        bool res = framesCQ.TryDequeue(out Byte[] bytes);
                        if (res == true && bytes.Length == 512)
                        {
                            StringBuilder sb = new StringBuilder();
                            for (int i = 0; i < 512; ++i)
                            {
                                sb.Append(String.Format("{0:X2} ", bytes[i]));
                            }
                            srt.Write(sb.ToString());
                        }
                        else if (res == true || bytes.Length == 2)
                        {
                            break;
                        }

                    }
                }
                threads["trc"] = false;
                srt.Flush();
                srt.Close();
            }
            catch (Exception e)
            {
                MessageBox.Show("Thread MakeTraceFile: Exception: " + e.Message);
                throw new ApplicationException("Thread MakeTraceFile: Exception: " + e.Message);
            }
        }

        private void Thread_UpdateStates()
        {
            try
            {
                while (threads["upd"] == true)
                {
                    ChangeDIOsPanels();
                    Thread.Sleep(250);
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Thread UpdateStates: Exception: " + e.Message);
                throw new ApplicationException("Thread UpdateStates: Exception: " + e.Message);
            }
        }
        public void Do_DAQ_SetListAndNum(String list)
        {
            try
            {
                signalsCache.AlreadyPlottedOnce = false;
                signalsCache.ClearStructures();

                UInt32 Reg_31302928 = 0;
                UInt32 Reg_27262524 = 0;
                UInt32 Reg_23222120 = 0;
                UInt32 Reg_19181716 = 0;
                UInt32 Reg_15141312 = 0;
                UInt32 Reg_11100908 = 0;
                UInt32 Reg_07060504 = 0;
                UInt32 Reg_03020100 = 0;

                UInt32 diosList = Convert.ToUInt32(list, 16);

                Byte[] RegSels = new Byte[32];

                UInt32 dioNum = 0;
                diosIndexes.Clear();
                int mask_idx = 31;
                for (int i = 31; i >= 0; --i)
                {
                    if (((diosList >> i) & 1) == 1)
                    {
                        //MessageBox.Show(i.ToString()+":1");
                        dioNum++;
                        for (int j = ((i + 1) * 8) - 1; j >= i * 8; --j)
                        {
                            diosIndexes.Add(j);
                        }
                        RegSels[mask_idx] = (Byte)(i * 8);

                        mask_idx--;
                    }
                }

                StringBuilder sb_sels = new StringBuilder();
                for (int i = 31; i >= 0; --i)
                {
                    sb_sels.Append(RegSels[i].ToString()); sb_sels.Append('_');
                }

                BytesToSend_Num = (int)dioNum;

                Reg_31302928 = (((UInt32)RegSels[31]) << 24) | (((UInt32)RegSels[30]) << 16) | (((UInt32)RegSels[29]) << 8) | (((UInt32)RegSels[28]) << 0);
                Reg_27262524 = (((UInt32)RegSels[27]) << 24) | (((UInt32)RegSels[26]) << 16) | (((UInt32)RegSels[25]) << 8) | (((UInt32)RegSels[24]) << 0);
                Reg_23222120 = (((UInt32)RegSels[23]) << 24) | (((UInt32)RegSels[22]) << 16) | (((UInt32)RegSels[21]) << 8) | (((UInt32)RegSels[20]) << 0);
                Reg_19181716 = (((UInt32)RegSels[19]) << 24) | (((UInt32)RegSels[18]) << 16) | (((UInt32)RegSels[17]) << 8) | (((UInt32)RegSels[16]) << 0);
                Reg_15141312 = (((UInt32)RegSels[15]) << 24) | (((UInt32)RegSels[14]) << 16) | (((UInt32)RegSels[13]) << 8) | (((UInt32)RegSels[12]) << 0);
                Reg_11100908 = (((UInt32)RegSels[11]) << 24) | (((UInt32)RegSels[10]) << 16) | (((UInt32)RegSels[ 9]) << 8) | (((UInt32)RegSels[ 8]) << 0);
                Reg_07060504 = (((UInt32)RegSels[ 7]) << 24) | (((UInt32)RegSels[ 6]) << 16) | (((UInt32)RegSels[ 5]) << 8) | (((UInt32)RegSels[ 4]) << 0);
                Reg_03020100 = (((UInt32)RegSels[ 3]) << 24) | (((UInt32)RegSels[ 2]) << 16) | (((UInt32)RegSels[ 1]) << 8) | (((UInt32)RegSels[ 0]) << 0);

                Do_RF_Write(Adr_31302928, Reg_31302928);
                Do_RF_Write(Adr_27262524, Reg_27262524);
                Do_RF_Write(Adr_23222120, Reg_23222120);
                Do_RF_Write(Adr_19181716, Reg_19181716);
                Do_RF_Write(Adr_15141312, Reg_15141312);
                Do_RF_Write(Adr_11100908, Reg_11100908);
                Do_RF_Write(Adr_07060504, Reg_07060504);
                Do_RF_Write(Adr_03020100, Reg_03020100);

                Do_RF_Write(DAQ_Num_Addr, dioNum);
                Do_RF_Write(DAQ_Lst_Addr, diosList);

                signalsCache.RegisterIndexesList(diosIndexes);
                signalsCache.RegisterBytesPerTx((int)dioNum + 4);
            }
            catch (Exception ee)
            {
                throw new ApplicationException(ee.Message);
            }
        }
        public void Do_DAQ_Stop()
        {
            if (threads["acq"] == true)
            {
                daqOptions["suspend"] = 0x11;
            }
        }
        public void Do_DAQ_LoadDigitalWaveforms()
        {
            try
            {
                formsPlot_DAQ.Plot.Clear();
                signalsCache.LoadFromSomeFile();

                float offset = 0.0f;
                for (int i = 0; i < signalsCache.signals.Count; ++i)
                {
                    for (int j = 0; j < signalsCache.signals[i].Count; ++j)
                    {
                        signalsCache.signals[i][j] += offset;
                    }
                    offset += 0.2f;
                    formsPlot_DAQ.Plot.AddSignalXY(signalsCache.timestamps.ToArray(), signalsCache.signals[i].ToArray(), null, "DIO_" + i.ToString());
                }
            }
            catch (Exception e) { throw new ApplicationException("FpgaDaqEthDriver: LoadDigitalWaveforms: " + e.Message); }
        }
        private void Do_DAQ_Update_DIOsCurrentState(Byte[] data)
        {
            for(int i=0;i<32;++i) diosCurrentState[0][i] = data[i+9];
        }
        #endregion

        #region Graphics: Panels Update Functions 
        private void ChangeDIOsPanels()
        {
            for (int i = 0; i < 32; ++i)
            {
                for (int j = 0; j < 8; ++j)
                {
                    dio_panels[8 * (32 - i - 1) + j].BackColor = ((((diosCurrentState[0][i] >> j) & 1) == 1) ? System.Drawing.Color.Green : System.Drawing.Color.Red);
                }
            }
        }
        #endregion

        #region Master-Slaves FPGAs SPI Communication
        private void Do_SPI_Transfer_S(byte[] bytes, out string result)
        {
            try
            {
                UdpFrame txf = null; UdpFrame rxf = null;

                if (bytes == null) throw new ApplicationException("Null SPI payload");
                if (bytes.Length != 10) throw new ApplicationException("Invalid payload length; should be 10");

                Byte[] datain = new Byte[11];
                for (int i = 0; i < 10; ++i) datain[i] = bytes[i];
                datain[10] = 0x00;
                txf = new UdpFrame(datain, "TX", 11);
                if (DEBUG_AND_LOG_ON) udpTrace.Write(txf.ToString());

                udpEthDriver.Transmit(txf, out UdpFrame outframe);

                rxf = new UdpFrame(outframe.Data, "RX", outframe.Data[41]);
                if (DEBUG_AND_LOG_ON) udpTrace.Write(rxf.ToString());

                if (rxf.Data[0] != (Byte)(~(datain[0]))) throw new ApplicationException("Wrong FC received");

                StringBuilder sb = new StringBuilder();

                sb.Append(rxf.Data[0]);
                sb.Append(" | ");

                for (int i = 1; i <= 8; ++i)
                    sb.Append(String.Format("{0:X2} ", rxf.Data[i]));
                sb.Append("| ");

                for (int i = 9; i <= 16; ++i)
                    sb.Append(String.Format("{0:X2} ", rxf.Data[i]));
                sb.Append("| ");

                for (int i = 17; i <= 24; ++i)
                    sb.Append(String.Format("{0:X2} ", rxf.Data[i]));
                sb.Append("| ");

                for (int i = 25; i <= 32; ++i)
                    sb.Append(String.Format("{0:X2} ", rxf.Data[i]));
                sb.Append("| ");

                for (int i = 33; i <= 40; ++i)
                    sb.Append(String.Format("{0:X2} ", rxf.Data[i]));

                result = sb.ToString();
            }
            catch (Exception e) { result = ""; throw new ApplicationException("FpgaDaqEthDriver:SpTest: " + e.Message + Environment.NewLine); }
        }
        private void Do_SPI_Transfer_B(byte[] bytes, out byte[] resultBytes)
        {
            try
            {
                resultBytes = null;
                UdpFrame txf = null; UdpFrame rxf = null;

                if (bytes == null) throw new ApplicationException("Null SPI payload");
                if (bytes.Length != 10) throw new ApplicationException("Invalid payload length; should be 10");

                Byte[] datain = new Byte[11];
                for (int i = 0; i < 10; ++i) datain[i] = bytes[i];
                datain[10] = 0x00;
                txf = new UdpFrame(datain, "TX", 11);
                if (DEBUG_AND_LOG_ON) udpTrace.Write(txf.ToString());

                udpEthDriver.Transmit(txf, out UdpFrame outframe);

                rxf = new UdpFrame(outframe.Data, "RX", outframe.Data[41]);
                if (DEBUG_AND_LOG_ON) udpTrace.Write(rxf.ToString());

                if (rxf.Data[0] != (Byte)(~(datain[0]))) throw new ApplicationException("Wrong FC received");

                resultBytes = new byte[40];
                for (int i = 1; i <= 40; ++i) resultBytes[i - 1] = rxf.Data[i];

            }
            catch (Exception e) { resultBytes = null; throw new ApplicationException("FpgaDaqEthDriver:SpTestB: " + e.Message + Environment.NewLine); }
        }
        #endregion

        #region FPGA Master Management
        public void Reboot()
        {
            try
            {
                if (OpsFree()) { Set_Wait_OP("Reboot"); Block_Ops(); }
                else return;

                LogMessage(String.Format("{0} -> Rebooting...", GetTimestamp()));

                if (Connected() == true)
                {
                    Disconnect();
                    LogMessage(String.Format("{0} -> Disconnected!", GetTimestamp()));
                }

                TcpEthDriver tcpEthDriver = new TcpEthDriver();
                tcpEthDriver.Connect();

                TcpFrame tcpFrame1 = new TcpFrame(
                    new byte[] { 0xFE, 0x52, 0x13, 0x01, 0x01, 0x01, 0x00, 0x00, 0x20, 0x9F, 0x00, 0x00, 0x00 },
                    "TX",
                    13
                    );
                tcpEthDriver.Transmit(tcpFrame1, out TcpFrame outFrame1);

                TcpFrame tcpFrame2 = new TcpFrame(
                    new byte[] { 0xFE, 0x52, 0x13, 0x01, 0x01, 0x01, 0x00, 0x00, 0x20, 0x9F, 0x00, 0x00, 0x00 },
                    "TX",
                    13
                    );
                tcpEthDriver.Transmit(tcpFrame2, out TcpFrame outFrame2);

                TcpFrame tcpFrame3 = new TcpFrame(
                    new byte[] { 0xFE, 0x52, 0x17, 0x04, 0x00, 0x00, 0x00, 0x00, 0x00 },
                    "TX",
                    9
                    );
                tcpEthDriver.Transmit(tcpFrame3, out TcpFrame outFrame3);

                TcpFrame tcpFrame4 = new TcpFrame(
                    new byte[] { 0xFE, 0x52, 0x18, 0x05, 0x00,
                                 0x00, 0x00, 0x02, 0x08, 0x02,
                                 0x20, 0x00, 0x00, 0x00, 0x00,
                                 0xFF, 0xFF, 0xFF, 0xFF, 0x00,
                                 0xAA, 0x99, 0x55, 0x66, 0x00,
                                 0x20, 0x00, 0x00, 0x00, 0x00,
                                 0x30, 0x02, 0x00, 0x01, 0x00,
                                 0x00, 0x00, 0x00, 0x00, 0x00,
                                 0x30, 0x00, 0x80, 0x01, 0x00,
                                 0x00, 0x00, 0x00, 0x0F, 0x00,
                                 0x20, 0x00, 0x00, 0x00, 0x00,
                                 0x20, 0x00, 0x00, 0x00, 0x02,
                                 0x20, 0x00, 0x00, 0x00, 0x00,
                                 0x00, 0x00, 0x00, 0x00, 0x00,
                                 0x00, 0x00, 0x00, 0x00
                    },
                    "TX",
                    74
                    );
                tcpEthDriver.Send(tcpFrame4);

                tcpEthDriver.Disconnect();

                tcpEthDriver = null;
                
                Set_Wait_OP("Rebooting Done");
                Set_Wait_CY(16); StartWait();
                
                while (OpsBlocked())
                {
                    LogMessage(String.Format("{0} -> Waiting for reboot...", GetTimestamp()));
                    Thread.Sleep(600);
                }
                
                LogMessage(String.Format("{0} ->Reboot DONE", GetTimestamp()));

                if (Connected() == false)
                {
                    Connect();
                    LogMessage(String.Format("{0} -> Connected!", GetTimestamp()));
                }
            }
            catch (Exception e)
            {
                Freee_Ops();
                MessageBox.Show("Error: RebootMaster: " + e.Message);
                throw new ApplicationException("Error: RebootMaster: " + e.Message);
            }
        }
        public bool GetFpgaDaqEthAvailable()
        {
            try
            {
                TcpEthDriver tcpEthDriver = new TcpEthDriver();
                tcpEthDriver.Connect();

                tcpEthDriver.SetReceivedTimeout(70);

                TcpFrame tcpFrame1 = new TcpFrame(
                    new byte[] { 0xFE, 0x52, 0x13, 0x01, 0x01, 0x01, 0x00, 0x00, 0x20, 0x9F, 0x00, 0x00, 0x00 },
                    "TX",
                    13
                    );
                tcpEthDriver.Transmit(tcpFrame1, out TcpFrame outFrame1);

                tcpEthDriver.ResReceivedTimeout();
                tcpEthDriver.Disconnect();

                tcpEthDriver = null;
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public void SetMasterBinUpdateFileName(String fileName) => masterBinForUpdateFileName = fileName;
        private void FlashMasterMemoryThread()
        {
            try
            {
                if (OpsFree()) { Set_Wait_OP("Master Memory Flashing"); Block_Ops(); }
                else return;

                if (Connected() == true)
                {
                    Disconnect();
                    LogMessage(String.Format("{0} -> Disconnected!", GetTimestamp()));
                }

                String path = masterBinForUpdateFileName;
                textBoxFlashMaster.Text = "Reading BIN";
                progressBarFlashMaster.Value = 0;
                //Start Reading Master Binary File
                int chunks = 0x3A60;
                List<byte> data = new List<byte>();
                BinaryReader br = new BinaryReader(new FileStream(path, FileMode.Open));

                for (int i = 0; i < chunks; ++i)
                {
                    byte[] rbytes = br.ReadBytes(256);
                    for (int j = 0; j < 256; ++j) data.Add(rbytes[j]);
                }

                byte[] rbytess = br.ReadBytes(124);
                for (int j = 0; j < 124; ++j) data.Add(rbytess[j]);
                for (int j = 0; j < 132; ++j) data.Add(0x00);

                br.Close();

                chunks++;
                //Ended Reading Master Binary File
                textBoxFlashMaster.Text = "Erasing Flash Memory";
                TcpEthDriver tcpEthDriver = new TcpEthDriver();
                tcpEthDriver.Connect();

                progressBarFlashMaster.Value = 25;

                TcpFrame tcpFrame1 = new TcpFrame(new byte[] { 0xFE, 0x52, 0x13, 0x01, 0x01, 0x01, 0x00, 0x00, 0x20, 0x9F, 0x00, 0x00, 0x00 }, "TX", 13);
                tcpEthDriver.Transmit(tcpFrame1, 9, out TcpFrame outFrame1);
                tcpEthDriver.Transmit(tcpFrame1, 9, out TcpFrame outFrame2);

                TcpFrame tcpFrame3 = new TcpFrame(new byte[] { 0xFE, 0x52, 0x17, 0x04, 0x00, 0x00, 0x00, 0x00, 0x00 }, "TX", 9);
                tcpEthDriver.Transmit(tcpFrame3, 6, out TcpFrame outFrame3);

                TcpFrame tcpFrame4 = new TcpFrame(
                    new byte[] { 0xFE, 0x52, 0x18, 0x05, 0x00,
                                 0x00, 0x00, 0x02, 0x08, 0x02,
                                 0x20, 0x00, 0x00, 0x00, 0x00,
                                 0xFF, 0xFF, 0xFF, 0xFF, 0x00,
                                 0xAA, 0x99, 0x55, 0x66, 0x00,
                                 0x20, 0x00, 0x00, 0x00, 0x00,
                                 0x28, 0x01, 0x80, 0x01, 0x00,
                                 0x20, 0x00, 0x00, 0x00, 0x02,
                                 0x20, 0x00, 0x00, 0x00, 0x03,
                                 0x20, 0x00, 0x00, 0x00, 0x01,
                                 0x20, 0x00, 0x00, 0x00, 0x01,
                                 0x20, 0x00, 0x00, 0x00, 0x01,
                                 0x20, 0x00, 0x00, 0x00, 0x01,
                                 0x20, 0x00, 0x00, 0x00, 0x03,
                                 0x20, 0x00, 0x00, 0x00
                    },
                    "TX",
                    74
                    );
                tcpEthDriver.Transmit(tcpFrame4, 70, out TcpFrame outFrame4);

                progressBarFlashMaster.Value = 75;
                Thread.Sleep(50);
                progressBarFlashMaster.Value = 0;

                tcpEthDriver.Transmit(tcpFrame1, 9, out TcpFrame outFrame10);
                tcpEthDriver.Transmit(tcpFrame1, 9, out TcpFrame outFrame20);

                for (byte i = 0x00; i <= 0x39; ++i)
                {
                    TcpFrame tcpFrame404142 = new TcpFrame(
                        new byte[32]
                            {
                                0xFE, 0x52, 0x16, 0x02, 0x01, 0x02, 0x00, 0x00, 0x00,                     //TX: 9 , RX: 0
                                0xFE, 0x52, 0x10, 0x01, 0x01, 0x01, 0x00, 0x00, 0x08, 0x06,               //TX:10 , RX: 6
                                0xFE, 0x52, 0x11, 0x01, 0x01, 0x01, 0x00, 0x00, 0x20, 0xD8, i, 0x00, 0x00 //TX:13 , RX: 9
                            },
                        "TX", 32
                        );
                    tcpEthDriver.Transmit(tcpFrame404142, 15, out TcpFrame outFrame404142);

                    progressBarFlashMaster.Value = (int)((float)i / 0x3A * 100);
                }
                TcpFrame tcpFrame400410420 = new TcpFrame(
                        new byte[32]
                            {
                                0xFE, 0x52, 0x16, 0x02, 0x01, 0x02, 0x00, 0x00, 0x00,                        //TX: 9 , RX: 0
                                0xFE, 0x52, 0x10, 0x01, 0x01, 0x01, 0x00, 0x00, 0x08, 0x06,                  //TX:10 , RX: 6
                                0xFE, 0x52, 0x12, 0x01, 0x01, 0x01, 0x00, 0x00, 0x20, 0xD8, 0x3A, 0x00, 0x00 //TX:13 , RX: 9
                            },
                        "TX", 32
                        );
                tcpEthDriver.Transmit(tcpFrame400410420, 15, out TcpFrame outFrame400410420);

                textBoxFlashMaster.Text = "Writing Flash Memory";

                Byte[] cmd_1 = new Byte[9] { 0xFE, 0x52, 0x16, 0x02, 0x01, 0x02, 0x00, 0x00, 0x00 };                         //expects no response //sent 2 times
                Byte[] cmd_2 = new Byte[10] { 0xFE, 0x52, 0x10, 0x01, 0x01, 0x01, 0x00, 0x00, 0x08, 0x06 };                   //expects 6 bytes response
                Byte[] cmd_3 = new Byte[13] { 0xFE, 0x52, 0x14, 0x01, 0x01, 0x01, 0x00, 0x08, 0x20, 0x02, 0x00, 0x00, 0x00 }; //expects 265 (13+256-4 = 9+256) bytes reponse
                Byte[] flcmd = new Byte[297];

                UInt32 faddr = 0x00_00_00;

                for (int i = 0; i <= 8; ++i) flcmd[i] = cmd_1[i - 0];
                for (int i = 9; i <= 17; ++i) flcmd[i] = cmd_1[i - 9];
                for (int i = 18; i <= 27; ++i) flcmd[i] = cmd_2[i - 18];
                for (int i = 28; i <= 40; ++i) flcmd[i] = cmd_3[i - 28];

                for (int i = 0; i < chunks; ++i)
                {
                    flcmd[38] = (Byte)((faddr >> (2 * 8)) & 0xFF);
                    flcmd[39] = (Byte)((faddr >> (1 * 8)) & 0xFF);
                    flcmd[40] = (Byte)((faddr >> (0 * 8)) & 0xFF);

                    for (int j = 41; j <= 296; ++j) flcmd[j] = data[(int)faddr + j - 41];

                    TcpFrame tcpFrame7 = new TcpFrame(flcmd, "TX", 297);
                    tcpEthDriver.Transmit(tcpFrame7, 271, out TcpFrame outFrame7);

                    faddr += 0x100;

                    progressBarFlashMaster.Value = (int)((double)i / chunks * 100);
                }

                progressBarFlashMaster.Value = 100;

                TcpFrame tcpFrame9 = new TcpFrame(new byte[] { 0xFE, 0x52, 0x17, 0x04, 0x00, 0x00, 0x00, 0x00, 0x00 }, "TX", 9);
                tcpEthDriver.Transmit(tcpFrame9, 6, out TcpFrame outFrame9);

                TcpFrame tcpFrame10 = new TcpFrame(
                    new byte[] { 0xFE, 0x52, 0x18, 0x05, 0x00,
                                 0x00, 0x00, 0x02, 0x08, 0x02,
                                 0x20, 0x00, 0x00, 0x00, 0x00,
                                 0xFF, 0xFF, 0xFF, 0xFF, 0x00,
                                 0xAA, 0x99, 0x55, 0x66, 0x00,
                                 0x20, 0x00, 0x00, 0x00, 0x00,
                                 0x30, 0x02, 0x00, 0x01, 0x00,
                                 0x00, 0x00, 0x00, 0x00, 0x00,
                                 0x30, 0x00, 0x80, 0x01, 0x00,
                                 0x00, 0x00, 0x00, 0x0F, 0x00,
                                 0x20, 0x00, 0x00, 0x00, 0x00,
                                 0x20, 0x00, 0x00, 0x00, 0x02,
                                 0x20, 0x00, 0x00, 0x00, 0x00,
                                 0x00, 0x00, 0x00, 0x00, 0x00,
                                 0x00, 0x00, 0x00, 0x00
                    },
                    "TX",
                    74
                    );
                tcpEthDriver.Send(tcpFrame10);

                tcpEthDriver.Disconnect();

                tcpEthDriver = null;

                progressBarFlashMaster.Value = 0;
                textBoxFlashMaster.Text = "Reboot issued. Wait...";
                Set_Wait_CY(16); StartWait();
                
                while (OpsBlocked())
                {
                    LogMessage(String.Format("{0} -> Waiting for reboot...", GetTimestamp()));
                    Thread.Sleep(600);
                }
                
                LogMessage(String.Format("{0} ->Master Memory Flashing and Reboot DONE", GetTimestamp()));

                if (Connected() == false)
                {
                    Connect();
                    LogMessage(String.Format("{0} -> Connected!", GetTimestamp()));
                }
            }
            catch (Exception e)
            {
                Freee_Ops();
                progressBarFlashMaster.Value = 0;
                MessageBox.Show("Error: ReconfigureMaster: " + e.Message);
            }
        }
        public void Flash_Master_Memory()
        {
            new Thread(new ThreadStart(FlashMasterMemoryThread)).Start();
        }
        #endregion

        #region Slave Flash Memory and Slaves Configuration management
        public void SetSlaveBinUpdateFileName(String fileName) => slaveBinForUpdateFileName = fileName;
        private void Do_SF_MemWriteEnable()
        {
            try
            {
                UdpFrame txf = null, rxf = null/*, raux = null*/;
                if (!Connected()) throw new ApplicationException("Not disconnected");

                Byte[] datain = new Byte[11];
                datain[0] = FC_SF_REQ_S_WEN;
                for (int i = 1; i < 11; ++i) datain[i] = 0x00;
                txf = new UdpFrame(datain, "TX", 11);

                if (DEBUG_AND_LOG_ON) udpTrace.Write(txf.ToString());

                udpEthDriver.Transmit(txf, out UdpFrame outframe);

                rxf = new UdpFrame(outframe.Data, "RX", outframe.Data[6]);
                if (DEBUG_AND_LOG_ON) udpTrace.Write(rxf.ToString());

                if (rxf.Data[0] != (Byte)(~(datain[0]))) throw new ApplicationException("Wrong FC received");
            }
            catch (Exception e) { throw new ApplicationException("FpgaDaqEthDriver:SF_S_WEN: " + e.Message + Environment.NewLine); }
        }
        private void Do_SF_MemWriteDisable()
        {
            try
            {
                UdpFrame txf = null, rxf = null/*, raux = null*/;
                if (!Connected()) throw new ApplicationException("Not disconnected");

                Byte[] datain = new Byte[11];
                datain[0] = FC_SF_REQ_S_WDS;
                for (int i = 1; i < 11; ++i) datain[i] = 0x00;
                txf = new UdpFrame(datain, "TX", 11);

                if (DEBUG_AND_LOG_ON) udpTrace.Write(txf.ToString());

                udpEthDriver.Transmit(txf, out UdpFrame outframe);

                rxf = new UdpFrame(outframe.Data, "RX", outframe.Data[6]);
                if (DEBUG_AND_LOG_ON) udpTrace.Write(rxf.ToString());

                if (rxf.Data[0] != (Byte)(~(datain[0]))) throw new ApplicationException("Wrong FC received");
            }
            catch (Exception e) { throw new ApplicationException("FpgaDaqEthDriver:SF_S_WDS: " + e.Message + Environment.NewLine); }
        }
        private void Do_SF_MemChipErase()
        {
            try
            {
                UdpFrame txf = null, rxf = null/*, raux = null*/;
                if (!Connected()) throw new ApplicationException("Not disconnected");

                Byte[] datain = new Byte[11];
                datain[0] = FC_SF_REQ_C_ERS;
                for (int i = 1; i < 11; ++i) datain[i] = 0x00;
                txf = new UdpFrame(datain, "TX", 11);

                if (DEBUG_AND_LOG_ON) udpTrace.Write(txf.ToString());

                udpEthDriver.Transmit(txf, out UdpFrame outframe);

                rxf = new UdpFrame(outframe.Data, "RX", outframe.Data[6]);
                if (DEBUG_AND_LOG_ON) udpTrace.Write(rxf.ToString());

                if (rxf.Data[0] != (Byte)(~(datain[0]))) throw new ApplicationException("Wrong FC received");
            }
            catch (Exception e) { throw new ApplicationException("FpgaDaqEthDriver:SF_C_ERS: " + e.Message + Environment.NewLine); }
        }
        private void Do_SF_Send_8_Bytes(Byte[] bytes)
        {
            try
            {
                UdpFrame txf = null, rxf = null;
                if (!Connected()) throw new ApplicationException("Not disconnected");

                Byte[] datain = new Byte[11];
                datain[0] = FC_SF_REQ_W_8BY;
                for (int i = 1; i < 9; ++i) datain[i] = bytes[8 - (i - 1) - 1];
                datain[9] = datain[10] = 0x00;

                txf = new UdpFrame(datain, "TX", 11);

                if (DEBUG_AND_LOG_ON) udpTrace.Write(txf.ToString());

                udpEthDriver.Transmit(txf, out UdpFrame outframe);

                rxf = new UdpFrame(outframe.Data, "RX", outframe.Data[6]);
                if (DEBUG_AND_LOG_ON) udpTrace.Write(rxf.ToString());

                if (rxf.Data[0] != (Byte)(~(datain[0]))) throw new ApplicationException("Wrong FC received");
            }
            catch (Exception e) { throw new ApplicationException("FpgaDaqEthDriver:SF_R_9BY: " + e.Message + Environment.NewLine); }
        }
        private void Do_SF_Force_8_Bytes()
        {
            try
            {
                UdpFrame txf = null, rxf = null/*, raux = null*/;
                if (!Connected()) throw new ApplicationException("Not disconnected");

                Byte[] datain = new Byte[11];
                datain[0] = FC_SF_REQ_F_8BY;
                for (int i = 1; i < 11; ++i) datain[i] = 0x00;
                txf = new UdpFrame(datain, "TX", 11);

                if (DEBUG_AND_LOG_ON) udpTrace.Write(txf.ToString());

                udpEthDriver.Transmit(txf, out UdpFrame outframe);

                rxf = new UdpFrame(outframe.Data, "RX", outframe.Data[6]);
                if (DEBUG_AND_LOG_ON) udpTrace.Write(rxf.ToString());

                if (rxf.Data[0] != (Byte)(~(datain[0]))) throw new ApplicationException("Wrong FC received");
            }
            catch (Exception e) { throw new ApplicationException("FpgaDaqEthDriver:SF_REQ_F_8BY: " + e.Message + Environment.NewLine); }
        }
        private bool Do_SF_IsBusy()
        {
            try
            {
                UdpFrame txf = null, rxf = null;
                if (!Connected()) throw new ApplicationException("Not disconnected");

                Byte[] datain = new Byte[11];
                datain[0] = FC_SF_REQ_G_STT;
                for (int i = 1; i < 11; ++i) datain[i] = 0x00;
                txf = new UdpFrame(datain, "TX", 11);

                if (DEBUG_AND_LOG_ON) udpTrace.Write(txf.ToString());

                udpEthDriver.Transmit(txf, out UdpFrame outframe);

                rxf = new UdpFrame(outframe.Data, "RX", outframe.Data[6]);
                if (DEBUG_AND_LOG_ON) udpTrace.Write(rxf.ToString());

                if (rxf.Data[0] != (Byte)(~(datain[0]))) throw new ApplicationException("Wrong FC received");

                if (rxf.Data[1] == 0xFF) progressBarSlave.Value = 50;

                return ((Byte)((Byte)rxf.Data[1] & 1) == (Byte)1);
            }
            catch (Exception e) { throw new ApplicationException("FpgaDaqEthDriver:Do_SF_IsBusy: " + e.Message + Environment.NewLine); }
        }
        private void Do_SF_WaitWhileBusy()
        {
            bool busy = true;
            while (busy == true)
            {
                busy = Do_SF_IsBusy();
                if (busy == false) break;
                else Thread.Sleep(100);
            }
        }
        private bool Do_SF_IsDone()
        {
            try
            {
                UdpFrame txf = null, rxf = null;
                if (!Connected()) throw new ApplicationException("Not disconnected");

                Byte[] datain = new Byte[11];
                datain[0] = FC_SF_REQ_G_DON;
                for (int i = 1; i < 11; ++i) datain[i] = 0x00;
                txf = new UdpFrame(datain, "TX", 11);

                if (DEBUG_AND_LOG_ON) udpTrace.Write(txf.ToString());

                udpEthDriver.Transmit(txf, out UdpFrame outframe);

                rxf = new UdpFrame(outframe.Data, "RX", outframe.Data[6]);
                if (DEBUG_AND_LOG_ON) udpTrace.Write(rxf.ToString());

                if (rxf.Data[0] != (Byte)(~(datain[0]))) throw new ApplicationException("Wrong FC received");

                return ((Byte)((Byte)rxf.Data[1] & 1) == (Byte)1);
            }
            catch (Exception e) { throw new ApplicationException("FpgaDaqEthDriver:Do_SF_IsDone: " + e.Message + Environment.NewLine); }
        }
        private void Do_SF_WaitWhileIsNotDone()
        {
            bool done = false;
            while (done == false)
            {
                done = Do_SF_IsDone();
                if (done == true) break;
                else Thread.Sleep(100);
            }
        }
        private void FlashSlaveMemory()
        {
            try
            {
                if (OpsFree()) { Set_Wait_OP("Slaves Memory Flashing"); Block_Ops(); }
                else return;

                if (!Connected()) throw new ApplicationException("Not connected");

                textBoxFlashSlave.Text = "Reading Slave Bin File";

                progressBarSlave.Value = 0;
                int i = 0;
                int chunks = 42575;
                //int offset = 0;
                List<byte> data = new List<byte>();
                BinaryReader br = new BinaryReader(new FileStream(slaveBinForUpdateFileName, FileMode.Open));

                for (i = 0; i < chunks; ++i)
                {
                    byte[] rbytes = br.ReadBytes(8);
                    for (int j = 0; j < 8; ++j) data.Add(rbytes[j]);
                }
                byte[] rbytess = br.ReadBytes(4);
                for (int j = 0; j < 4; ++j) data.Add(rbytess[j]);
                for (int j = 4; j < 8; ++j) data.Add(0xFF);
                //for (int j = 4; j < 8; ++j) data.Add(0x00);

                br.Close();

                if (DEBUG_AND_LOG_ON)
                {

                    StreamWriter sw = new StreamWriter("slaveBinDump.txt");
                    for (i = 0; i < data.Count; ++i)
                    {
                        sw.Write(String.Format("{0:X2}", data[i]));
                        if ((i % 16) == 15) sw.Write("\r\n");
                        else sw.Write(" ");
                    }
                    sw.Flush();
                    sw.Close();
                }

                //****************************************************************************

                Do_SF_MemWriteEnable();
                Do_SF_WaitWhileBusy();

                textBoxFlashSlave.Text = "Erasing Slaves Flash Memory";

                Do_SF_MemChipErase();
                Do_SF_WaitWhileBusy();

                Do_SF_MemWriteEnable();
                Do_SF_WaitWhileBusy();

                textBoxFlashSlave.Text = "Writing Slaves Flash Memory";
                chunks++;
                int m = 0;
                for (i = 0; i < chunks; ++i)
                {
                    Byte[] configBytes = new Byte[8];
                    for (int j = m; j < m + 8; ++j)
                    {
                        configBytes[j - m] = data[j];
                    }
                    Do_SF_Send_8_Bytes(configBytes);
                    if (((int)i % 32) == 31)
                    {
                        Thread.Sleep(1);
                        Do_SF_WaitWhileBusy();
                        Do_SF_MemWriteEnable();
                        Do_SF_WaitWhileBusy();
                    }
                    m += 8;
                    progressBarSlave.Value = (int)(((double)i * 100) / chunks);
                }

                Do_SF_WaitWhileBusy();

                Do_SF_MemWriteEnable();
                Do_SF_WaitWhileBusy();

                Do_SF_Force_8_Bytes();
                Thread.Sleep(1);
                Do_SF_WaitWhileBusy();

                Do_SF_MemWriteDisable();
                Do_SF_WaitWhileBusy();

                progressBarSlave.Value = 100;
                textBoxFlashSlave.Text = "Rebooting...";
                progressBarSlave.Value = 0;
                Freee_Ops();
                Reboot();
            }
            catch (Exception e) { throw new ApplicationException("FpgaDaqEthDriver:FlashSlaveMemory: " + e.Message + Environment.NewLine); }
        }
        public void Do_SF_FlashSlaveMemory()
        {
            new Thread(new ThreadStart(FlashSlaveMemory)).Start();
        }
        private bool Do_AllSlaves_Are_Configured()
        {
            try
            {
                UdpFrame txf = null, rxf = null;
                if (!Connected()) throw new ApplicationException("Not disconnected");

                Byte[] datain = new Byte[11];
                datain[0] = FC_SF_REQ_G_SCF;
                for (int i = 1; i < 11; ++i) datain[i] = 0x00;
                txf = new UdpFrame(datain, "TX", 11);

                if (DEBUG_AND_LOG_ON) udpTrace.Write(txf.ToString());

                udpEthDriver.Transmit(txf, out UdpFrame outframe);

                rxf = new UdpFrame(outframe.Data, "RX", outframe.Data[6]);
                if (DEBUG_AND_LOG_ON) udpTrace.Write(rxf.ToString());

                if (rxf.Data[0] != (Byte)(~(datain[0]))) throw new ApplicationException("Wrong FC received");

                return (rxf.Data[1] == 0x10);
            }
            catch (Exception e) { throw new ApplicationException("FpgaDaqEthDriver:Do_AllSlaves_Are_Configured: " + e.Message + Environment.NewLine); }
        }
        #endregion

        #region Wait Functions
        private void Set_Wait_MS(int ms) => Wait_MS = ms;
        private void Set_Wait_CY(int cy) => Wait_CY = cy;
        private void Set_Wait_OP(String op) => Wait_Op = op;
        private void WaitThread()
        {
            Block_Ops();
            for (int i = 0; i < Wait_CY; ++i) Thread.Sleep(Wait_MS);
            Freee_Ops();
            //MessageBox.Show("Operation: " + Wait_Op + " finished!");
            if (Wait_Op.Contains("Master Memory")) textBoxFlashMaster.Text = "";
            else if (Wait_Op.Contains("Reboot")) textBoxFlashSlave.Text = "";
            Set_Wait_OP("");
        }
        private void StartWait() => new Thread(new ThreadStart(WaitThread)).Start();
        private void Freee_Ops() => statuses["freeop"] = "1";
        private void Block_Ops() => statuses["freeop"] = "0";
        private bool OpsFree() => statuses["freeop"].Equals("1");
        private bool OpsBlocked() => statuses["freeop"].Equals("0");
        #endregion

        #region Public methods
        public FpgaDaqEthGui GetFpgaDaqEthGui() => gui;
        public void SetDirections(Byte[] directionBytes)
        {
            try
            {
                if (!Connected()) throw new ApplicationException("Not connected");
                if (directionBytes.Length != 32) throw new ApplicationException("Wrong number of directions bytes!");
                //Setting Directions for Slave 3
                //Do_SPI_Transfer_B(new byte[] { FC_SP_Req_Test, 0xBC, directionBytes[31], directionBytes[30], directionBytes[29], directionBytes[28], 0x00, 0x00, 0x00, 0x00 }, out _);
                //Do_SPI_Transfer_B(new byte[] { FC_SP_Req_Test, 0xBD, directionBytes[27], directionBytes[26], directionBytes[25], directionBytes[24], 0x00, 0x00, 0x00, 0x00 }, out _);              
                //Setting Directions for Slave 2
                Do_SPI_Transfer_B(new byte[] { FC_SP_Req_Test, 0xAC, directionBytes[23], directionBytes[22], directionBytes[21], directionBytes[20], 0x00, 0x00, 0x00, 0x00 }, out _);
                Do_SPI_Transfer_B(new byte[] { FC_SP_Req_Test, 0xAD, directionBytes[19], directionBytes[18], directionBytes[17], directionBytes[16], 0x00, 0x00, 0x00, 0x00 }, out _);
                //Setting Directions for Slave 1
                Do_SPI_Transfer_B(new byte[] { FC_SP_Req_Test, 0x9C, directionBytes[15], directionBytes[14], directionBytes[13], directionBytes[12], 0x00, 0x00, 0x00, 0x00 }, out _);
                Do_SPI_Transfer_B(new byte[] { FC_SP_Req_Test, 0x9D, directionBytes[11], directionBytes[10], directionBytes[9], directionBytes[8], 0x00, 0x00, 0x00, 0x00 }, out _);
                //Setting Directions for Slave 0
                Do_SPI_Transfer_B(new byte[] { FC_SP_Req_Test, 0x8C, directionBytes[7], directionBytes[6], directionBytes[5], directionBytes[4], 0x00, 0x00, 0x00, 0x00 }, out _);
                Do_SPI_Transfer_B(new byte[] { FC_SP_Req_Test, 0x8D, directionBytes[3], directionBytes[2], directionBytes[1], directionBytes[0], 0x00, 0x00, 0x00, 0x00 }, out _);
            }
            catch (Exception e) { throw new ApplicationException("FpgaDaqEthDriver:SetDirections: " + e.Message); }
        }
        public void GetDirections(out Byte[] directionBytes)
        {
            try
            {
                directionBytes = null;

                if (!Connected()) throw new ApplicationException("Not connected");

                Do_SPI_Transfer_B(new byte[] { FC_SP_Req_Test, 0x4C, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 }, out byte[] directionBytes_63_32_all);
                Do_SPI_Transfer_B(new byte[] { FC_SP_Req_Test, 0x4D, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 }, out byte[] directionBytes_31_00_all);

                directionBytes = new byte[32]
                {
                    //Directions for Slave 0
                    directionBytes_31_00_all[36],directionBytes_31_00_all[35],directionBytes_31_00_all[34],directionBytes_31_00_all[33],
                    directionBytes_63_32_all[36],directionBytes_63_32_all[35],directionBytes_63_32_all[34],directionBytes_63_32_all[33],
                    //Directions for Slave 1
                    directionBytes_31_00_all[28],directionBytes_31_00_all[27],directionBytes_31_00_all[26],directionBytes_31_00_all[25],
                    directionBytes_63_32_all[28],directionBytes_63_32_all[27],directionBytes_63_32_all[26],directionBytes_63_32_all[25],                  
                    //Directions for Slave 2
                    directionBytes_31_00_all[20],directionBytes_31_00_all[19],directionBytes_31_00_all[18],directionBytes_31_00_all[17],
                    directionBytes_63_32_all[20],directionBytes_63_32_all[19],directionBytes_63_32_all[18],directionBytes_63_32_all[17],                  
                    //Directions for Slave 3
                    //directionBytes_31_00_all[12],directionBytes_31_00_all[11],directionBytes_31_00_all[10],directionBytes_31_00_all[9],
                    //directionBytes_63_32_all[12],directionBytes_63_32_all[11],directionBytes_63_32_all[10],directionBytes_63_32_all[9],                    
                    
                    //Directions for Slave 3
                    0,0,0,0,0,0,0,0,
                };
            }
            catch (Exception e) { directionBytes = null; throw new ApplicationException("FpgaDaqEthDriver:GetDirections: " + e.Message); }
        }
        public void SetOutputs(Byte[] outputBytes)
        {
            try
            {
                if (!Connected()) throw new ApplicationException("Not connected");
                if (outputBytes.Length != 32) throw new ApplicationException("Wrong number of output bytes!");

                //Setting Outputs for Slave 3
                //Do_SPI_Transfer_B(new byte[] { FC_SP_Req_Test, 0xBE, outputBytes[31], outputBytes[30], outputBytes[29], outputBytes[28], 0x00, 0x00, 0x00, 0x00 }, out _);
                //Do_SPI_Transfer_B(new byte[] { FC_SP_Req_Test, 0xBF, outputBytes[27], outputBytes[26], outputBytes[25], outputBytes[24], 0x00, 0x00, 0x00, 0x00 }, out _);               
                //Setting Outputs for Slave 2
                Do_SPI_Transfer_B(new byte[] { FC_SP_Req_Test, 0xAE, outputBytes[23], outputBytes[22], outputBytes[21], outputBytes[20], 0x00, 0x00, 0x00, 0x00 }, out _);
                Do_SPI_Transfer_B(new byte[] { FC_SP_Req_Test, 0xAF, outputBytes[19], outputBytes[18], outputBytes[17], outputBytes[16], 0x00, 0x00, 0x00, 0x00 }, out _);
                //Setting Outputs for Slave 1
                Do_SPI_Transfer_B(new byte[] { FC_SP_Req_Test, 0x9E, outputBytes[15], outputBytes[14], outputBytes[13], outputBytes[12], 0x00, 0x00, 0x00, 0x00 }, out _);
                Do_SPI_Transfer_B(new byte[] { FC_SP_Req_Test, 0x9F, outputBytes[11], outputBytes[10], outputBytes[9], outputBytes[8], 0x00, 0x00, 0x00, 0x00 }, out _);
                //Setting Outputs for Slave 0
                Do_SPI_Transfer_B(new byte[] { FC_SP_Req_Test, 0x8E, outputBytes[7], outputBytes[6], outputBytes[5], outputBytes[4], 0x00, 0x00, 0x00, 0x00 }, out _);
                Do_SPI_Transfer_B(new byte[] { FC_SP_Req_Test, 0x8F, outputBytes[3], outputBytes[2], outputBytes[1], outputBytes[0], 0x00, 0x00, 0x00, 0x00 }, out _);
            }
            catch (Exception e) { throw new ApplicationException("FpgaDaqEthDriver:SetOutputs: " + e.Message); }
        }
        public void GetOutputs(out Byte[] outputBytes)
        {
            try
            {
                outputBytes = null;

                if (!Connected()) throw new ApplicationException("Not connected");

                Do_SPI_Transfer_B(new byte[] { FC_SP_Req_Test, 0x4E, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 }, out byte[] outputBytes_63_32_all);
                Do_SPI_Transfer_B(new byte[] { FC_SP_Req_Test, 0x4F, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 }, out byte[] outputBytes_31_00_all);

                outputBytes = new byte[32]
                {
                    //Outputs for Slave 0
                    outputBytes_31_00_all[36],outputBytes_31_00_all[35],outputBytes_31_00_all[34],outputBytes_31_00_all[33],
                    outputBytes_63_32_all[36],outputBytes_63_32_all[35],outputBytes_63_32_all[34],outputBytes_63_32_all[33],

                    //Outputs for Slave 1
                    outputBytes_31_00_all[28],outputBytes_31_00_all[27],outputBytes_31_00_all[26],outputBytes_31_00_all[25],
                    outputBytes_63_32_all[28],outputBytes_63_32_all[27],outputBytes_63_32_all[26],outputBytes_63_32_all[25],

                    //Outputs for Slave 2
                    outputBytes_31_00_all[20],outputBytes_31_00_all[19],outputBytes_31_00_all[18],outputBytes_31_00_all[17],
                    outputBytes_63_32_all[20],outputBytes_63_32_all[19],outputBytes_63_32_all[18],outputBytes_63_32_all[17],

                    //Outputs for Slave 3
                    //outputBytes_31_00_all[12],outputBytes_31_00_all[11],outputBytes_31_00_all[10],outputBytes_31_00_all[9],
                    //outputBytes_63_32_all[12],outputBytes_63_32_all[11],outputBytes_63_32_all[10],outputBytes_63_32_all[9],
                    
                    //Outputs for Slave 3
                    0,0,0,0,0,0,0,0
                };
            }
            catch (Exception e) { outputBytes = null; throw new ApplicationException("FpgaDaqEthDriver:GetDirections: " + e.Message); }
        }
        public void GetChannels(out UInt64 timestamp, out Byte[] channels)
        {
            try
            {
                timestamp = 0;
                channels = null;

                if (!Connected()) throw new ApplicationException("Not connected");

                Do_SPI_Transfer_B(new byte[] { FC_SP_Req_Test, 0x40, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 }, out byte[] channelsBytes);

                for (int i = 0; i < 8; ++i)
                {
                    timestamp |= ((UInt64)channelsBytes[i]) << (8 * (8 - i - 1));
                }
                timestamp *= 10;

                channels = new byte[32];

                for (int i = 0; i < 32; ++i) channels[32 - i - 1] = channelsBytes[i + 8];
            }
            catch (Exception e) { timestamp = 0; channels = null; throw new ApplicationException("FpgaDaqEthDriver:Connecting: " + e.Message); }
        }

        private void SetPwmMeasSampleRatePeriod(Byte samplePeriodIn_Ticks_5ns)
        {
            try
            {
                if (!Connected()) throw new ApplicationException("Not connected");

                Do_SPI_Transfer_B(new byte[] { FC_SP_Req_Test, 0xC9, 0x00, 0x00, 0x00, samplePeriodIn_Ticks_5ns, 0x00, 0x00, 0x00, 0x00 }, out _);
            }
            catch (Exception e) { throw new ApplicationException("FpgaDaqEthDriver: SetPwmMeasSampleRate: " + e.Message); }
        }
        private void GetPwmMeasSampleRatePeriod(out Byte samplePeriodIn_Ticks_5ns)
        {
            try
            {
                samplePeriodIn_Ticks_5ns = 0x00;

                if (!Connected()) throw new ApplicationException("Not connected");

                Do_SPI_Transfer_B(new byte[] { FC_SP_Req_Test, 0x49, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 }, out Byte[] bytes);
                samplePeriodIn_Ticks_5ns = bytes[36];
            }
            catch (Exception e) { throw new ApplicationException("FpgaDaqEthDriver: GetPwmMeasSampleRate: " + e.Message); }
        }

        public void SetPwmMeasInputChannel(Byte SlaveNo, Byte InputCh)
        {
            try
            {
                if (!Connected()) throw new ApplicationException("Not connected");
                if (SlaveNo > 3) throw new ApplicationException("SlaveNo should be between 0 and 3");
                if (InputCh > 63) throw new ApplicationException("PWM Input Channel number should be between 0 and 63");

                switch (SlaveNo)
                {
                    case 0:
                        Do_SPI_Transfer_B(new byte[] { FC_SP_Req_Test, 0x8A, 0x00, 0x00, 0x00, InputCh, 0x00, 0x00, 0x00, 0x00 }, out _);
                        break;
                    case 1:
                        Do_SPI_Transfer_B(new byte[] { FC_SP_Req_Test, 0x9A, 0x00, 0x00, 0x00, InputCh, 0x00, 0x00, 0x00, 0x00 }, out _);
                        break;
                    case 2:
                        Do_SPI_Transfer_B(new byte[] { FC_SP_Req_Test, 0xAA, 0x00, 0x00, 0x00, InputCh, 0x00, 0x00, 0x00, 0x00 }, out _);
                        break;
                    /*case 3:
                        Do_SPI_Transfer_B(new byte[] { FC_SP_Req_Test, 0xBA, 0x00, 0x00, 0x00, InputCh, 0x00, 0x00, 0x00, 0x00 }, out _);
                        break;*/
                    default: break;
                }
            }
            catch (Exception e) { throw new ApplicationException("FpgaDaqEthDriver: SetPwmMeasInputChannel: " + e.Message); }
        }
        public void GetPwmMeasInputChannel(Byte SlaveNo, out Byte InputCh)
        {
            try
            {
                if (!Connected()) throw new ApplicationException("Not connected");
                if (SlaveNo > 3) throw new ApplicationException("SlaveNo should be between 0 and 3");
                InputCh = 0xFF;

                switch (SlaveNo)
                {
                    case 0:
                        Do_SPI_Transfer_B(new byte[] { FC_SP_Req_Test, 0x0A, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 }, out Byte[] bytes0);
                        InputCh = bytes0[36];
                        break;
                    case 1:
                        Do_SPI_Transfer_B(new byte[] { FC_SP_Req_Test, 0x1A, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 }, out Byte[] bytes1);
                        InputCh = bytes1[28];
                        break;
                    case 2:
                        Do_SPI_Transfer_B(new byte[] { FC_SP_Req_Test, 0x2A, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 }, out Byte[] bytes2);
                        InputCh = bytes2[20];
                        break;
                    /*case 3: 
                        Do_SPI_Transfer_B(new byte[] { FC_SP_Req_Test, 0x3A, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 }, out Byte[] bytes3); 
                        InputCh = bytes3[12]; 
                        break;*/
                    default: break;
                }
            }
            catch (Exception e) { throw new ApplicationException("FpgaDaqEthDriver: GetPwmMeasInputChannel: " + e.Message); }
        }

        public void GetPwmMeas(Byte SlaveNo, out Double Frequency, out Double DutyCycle, out String pwmResult)
        {
            try
            {
                Frequency = 0.0;
                DutyCycle = 0.0;
                pwmResult = "";

                UInt16 high = 0xFFFF;
                UInt16 low = 0xFFFF;

                if (!Connected()) throw new ApplicationException("Not connected");
                if (SlaveNo > 3) throw new ApplicationException("SlaveNo should be between 0 and 3");

                Do_SPI_Transfer_B(new byte[] { FC_SP_Req_Test, 0x49, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 }, out Byte[] bytes);
                Byte samplePeriodIn_Ticks_5ns = bytes[36];
                switch (SlaveNo)
                {
                    case 0:
                        Do_SPI_Transfer_B(new byte[] { FC_SP_Req_Test, 0x0B, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 }, out Byte[] bytes3);
                        high = (UInt16)((((UInt16)bytes3[33]) << 8) | (((UInt16)bytes3[34]) << 0));
                        low = (UInt16)((((UInt16)bytes3[35]) << 8) | (((UInt16)bytes3[36]) << 0));
                        break;
                    case 1:
                        Do_SPI_Transfer_B(new byte[] { FC_SP_Req_Test, 0x1B, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 }, out Byte[] bytes2);
                        high = (UInt16)((((UInt16)bytes2[25]) << 8) | (((UInt16)bytes2[26]) << 0));
                        low = (UInt16)((((UInt16)bytes2[27]) << 8) | (((UInt16)bytes2[28]) << 0));
                        break;

                    case 2:
                        Do_SPI_Transfer_B(new byte[] { FC_SP_Req_Test, 0x2B, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 }, out Byte[] bytes1);
                        high = (UInt16)((((UInt16)bytes1[17]) << 8) | (((UInt16)bytes1[18]) << 0));
                        low = (UInt16)((((UInt16)bytes1[19]) << 8) | (((UInt16)bytes1[20]) << 0));
                        break;
                    /*case 3: 
                        Do_SPI_Transfer_B(new byte[] { FC_SP_Req_Test, 0x3B, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 }, out Byte[] bytes0);
                        high = (UInt16)((((UInt16)bytes0[ 9]) << 8) | (((UInt16)bytes0[10]) << 0));
                        low  = (UInt16)((((UInt16)bytes0[11]) << 8) | (((UInt16)bytes0[12]) << 0));
                        break; 
                        */
                    default:
                        break;
                }

                if (high == 0xFFFF && low == 0xFFFF)
                {
                    pwmResult = "PWM reading error";
                }
                else if (high == 0x0000 && low == 0xFFFF)
                {
                    pwmResult = "Static LOW";
                }
                else if (high == 0xFFFF && low == 0x0000)
                {
                    pwmResult = "Static HIGH";
                }
                else
                {
                    Double T_high = (Double)high * (samplePeriodIn_Ticks_5ns + 1) * 5;
                    Double T_low = (Double)low * (samplePeriodIn_Ticks_5ns + 1) * 5;
                    Double T = T_high + T_low;
                    Double F = 1000_000_000.00 / T;
                    Double D = T_high * 100 / T;

                    Frequency = F;
                    DutyCycle = D;
                    pwmResult = String.Format("{0:0.000} Hz / {1:0.000} % DC", F, D);
                }

            }
            catch (Exception e) { throw new ApplicationException("FpgaDaqEthDriver: GetPwmMeasInputChannel: " + e.Message); }
        }
        #endregion
    }
}
