using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FpgaDaqEth;

namespace FpgaDaqEth_DemoApp
{
    public partial class FpgaDaqEthDemoApp : Form
    {
        private FpgaDaqEthDriver driver;
        public FpgaDaqEthDemoApp()
        {
            InitializeComponent();
            driver = new FpgaDaqEthDriver();
        }

        private void buttonLaunch_Click(object sender, EventArgs e)
        {
            driver = new FpgaDaqEthDriver();
            driver.Connect();
            driver.GetFpgaDaqEthGui().ShowDialog();
            driver.Disconnect();
            driver = null;
        }
    }
}
