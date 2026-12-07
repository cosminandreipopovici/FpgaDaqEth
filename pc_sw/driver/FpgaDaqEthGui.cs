using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace FpgaDaqEth
{
    public partial class FpgaDaqEthGui : Form
    {
        private Panel[] dios;
        private FpgaDaqEthDriver FpgaDaqEthDriver;
        public FpgaDaqEthGui(FpgaDaqEthDriver driver)
        {
            TextBox.CheckForIllegalCrossThreadCalls = false;
            Panel.CheckForIllegalCrossThreadCalls = false;
            ProgressBar.CheckForIllegalCrossThreadCalls = false;

            InitializeComponent();

            openFileDialog_MasterBin = new OpenFileDialog
            {
                Filter = "BIN File (*.bin)|*.bin",
                DefaultExt = ".bin",
                InitialDirectory = Directory.GetCurrentDirectory()
            };
            openFileDialog_SlaveBin = new OpenFileDialog
            {
                Filter = "BIN File (*.bin)|*.bin",
                DefaultExt = ".bin",
                InitialDirectory = Directory.GetCurrentDirectory()
            };

            FpgaDaqEthDriver = driver;

            comboBox_PwmSlaveNo.Items.Clear();
            for(int i=0;i<3;++i) comboBox_PwmSlaveNo.Items.Add(i.ToString());
            comboBox_pwmInChannel.Items.Clear();
            for(int i=0;i<64;++i) comboBox_pwmInChannel.Items.Add(i.ToString());

            dios = new Panel[256];
            for (int i = 0; i < 256; ++i) dios[i] = this.Controls.Find("panel" + i.ToString(), true).FirstOrDefault() as Panel;

            driver.Register_log(log);

            driver.Register_dio_panels(dios);

            driver.Register_textBox_versions(textBox_versions);
            driver.Register_textBox_DaqDIOsMask(textBox_DaqDIOsMask);

            driver.Register_progressBarFlashMaster(progressBar_MasterFlashing);
            driver.Register_textBoxFlashMaster(textBox_MasterFlashStatus);

            driver.Register_progressBarSlave(progressBar_SlavesFlashing);
            driver.Register_textBoxFlashSlave(textBox_SlaveFlashStatus);

            driver.Register_formsPlot_DAQ(formsPlot_DAQ);
        }

        private String GetTimestamp() => DateTime.Now.ToString("MM_dd__HH:mm:ss");
        private void LogMessage(String s)
        {
            log.Text = ((log.Lines.Count() >= 99) ? String.Format("{0}\r\n", s) : String.Format("{0}{1}\r\n", log.Text, s));
            log.SelectionStart = log.Text.Length;
            log.ScrollToCaret();
        }

        #region PWM Controls
        private void button_SetPwmInChannel_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox_PwmSlaveNo.SelectedIndex == -1)
                    throw new ApplicationException("Set Slave Number Error: Slave Number not selected");
                if(comboBox_pwmInChannel.SelectedIndex == -1)
                    throw new ApplicationException("Set Pwm Channel Number Error: Pwm Channel Number not selected");
                FpgaDaqEthDriver.SetPwmMeasInputChannel((Byte)comboBox_PwmSlaveNo.SelectedIndex, (Byte)comboBox_pwmInChannel.SelectedIndex);
                LogMessage(String.Format("{0} -> PWM Input Channel Set Success: Slave No {1}, Input Channel {2}", GetTimestamp(), (Byte)comboBox_PwmSlaveNo.SelectedIndex, (Byte)comboBox_pwmInChannel.SelectedIndex));
            }
            catch (Exception ee) { LogMessage(String.Format("{0} -> {1}", GetTimestamp(), ee.Message)); }
        }

        private void button_GetPwmInChannel_Click(object sender, EventArgs e)
        {
            try 
            {
                if (comboBox_PwmSlaveNo.SelectedIndex == -1)
                    throw new ApplicationException("Set Slave Number Error: Slave Number not selected");
                FpgaDaqEthDriver.GetPwmMeasInputChannel((Byte)comboBox_PwmSlaveNo.SelectedIndex, out Byte inputCh);
                comboBox_pwmInChannel.SelectedIndex = (int)inputCh;
                LogMessage(String.Format("{0} -> PWM Input Channel Get Success", GetTimestamp()));
            }
            catch (Exception ee) { LogMessage(String.Format("{0} -> {1}", GetTimestamp(), ee.Message)); }

        }

        private void button_GetPwmMeas_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox_PwmSlaveNo.SelectedIndex == -1)
                    throw new ApplicationException("Set Slave Number Error: Slave Number not selected");
                FpgaDaqEthDriver.GetPwmMeas((Byte)comboBox_PwmSlaveNo.SelectedIndex, out double _, out double _, out string pwmResult);
                textBox_PwmMeasRes.Text = pwmResult;
                LogMessage(String.Format("{0} -> PWM Measurement Succes", GetTimestamp()));
            }
            catch (Exception ee) { LogMessage(String.Format("{0} -> {1}", GetTimestamp(), ee.Message)); }
        }
        #endregion

        #region Device Operations
        private void rebootToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                LogMessage(String.Format("{0} -> Reboot initiated...", GetTimestamp()));
                FpgaDaqEthDriver.Reboot();               
            }
            catch (Exception ee) { LogMessage(String.Format("{0} -> {1}", GetTimestamp(), ee.Message)); }
        }
        #endregion

        #region Memories Flashing Controls
        private void button_FlashMaster_Click(object sender, EventArgs e)
        {
            try
            {
                if (openFileDialog_MasterBin.ShowDialog() == DialogResult.OK)
                {
                    FpgaDaqEthDriver.SetMasterBinUpdateFileName(openFileDialog_MasterBin.FileName);
                    FpgaDaqEthDriver.Flash_Master_Memory();
                }
                else
                {
                    LogMessage(String.Format("{0} -> Unable to open Master Bin File!", GetTimestamp()));
                }
            }
            catch (Exception ee) { LogMessage(String.Format("{0} -> {1}", GetTimestamp(), ee.Message)); }
        }
        private void button_MemoryFlash_Click(object sender, EventArgs e)
        {
            try
            {
                if (openFileDialog_SlaveBin.ShowDialog() == DialogResult.OK)
                {
                    FpgaDaqEthDriver.SetSlaveBinUpdateFileName(openFileDialog_SlaveBin.FileName);
                    FpgaDaqEthDriver.Do_SF_FlashSlaveMemory();
                }
                else
                {
                    LogMessage(String.Format("{0} -> Unable to open Slaves Bin File!", GetTimestamp()));
                }
            }
            catch (Exception ee) { LogMessage(String.Format("{0} -> {1}", GetTimestamp(), ee.Message)); }


        }

        #endregion

        #region DAQ
        private void button_DaqStart_Click(object sender, EventArgs e)
        {
            try
            {
                LogMessage(String.Format("{0} -> DAQ Recording Started", GetTimestamp()));
                FpgaDaqEthDriver.Do_DAQ_Start(textBox_DaqDIOsMask.Text);
            }
            catch (Exception ee) { LogMessage(String.Format("{0} -> {1}", GetTimestamp(), ee.Message)); }
        }

        private void button_DaqStop_Click(object sender, EventArgs e)
        {
            try
            {
                LogMessage(String.Format("{0} -> DAQ Recording Stopped", GetTimestamp()));
                FpgaDaqEthDriver.Do_DAQ_Stop();
            }
            catch (Exception ee) { LogMessage(String.Format("{0} -> {1}", GetTimestamp(), ee.Message)); }
        }
        private void button_DaqLoadTraces_Click(object sender, EventArgs e)
        {
            try
            {
                LogMessage(String.Format("{0} -> DAQ Loading Digital Waveforms", GetTimestamp()));
                tabControl1.SelectedIndex = 1;
                FpgaDaqEthDriver.Do_DAQ_LoadDigitalWaveforms();
            }
            catch (Exception ee) { LogMessage(String.Format("{0} -> {1}", GetTimestamp(), ee.Message)); }
        }
        #endregion


    }
}
