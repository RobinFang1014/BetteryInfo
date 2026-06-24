using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BatteryInfo
{
    public partial class MainForm : Form
    {
        public Dictionary<int, BatteryInformation> gBatteryLit;
        public MainForm()
        {
            InitializeComponent();
            try
            {
                BatteryInfo.InitBattery();
            }
            catch (Exception e) 
            {
                MessageBox.Show(e.Message);            
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                BatteryInfo.Refresh();
                gBatteryLit = BatteryInfo.BATList;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            if (gBatteryLit != null && gBatteryLit.Count >= 1)
            {
                MessageBox.Show("Detect Count : " + gBatteryLit.Count.ToString());
                
                this.Size = new System.Drawing.Size(new Point(grpBAT1.Right + 25, grpBAT1.Bottom + 50));
                
                if (gBatteryLit.ContainsKey(1))
                {
                    this.Size = new System.Drawing.Size(new Point(grpBAT2.Right + 25, grpBAT2.Bottom + 50));
                }
            }
            else 
            {
                timer1.Enabled = false;
                this.Close();
            }                        
            refreshItem();
        }
        private string StateStr;
        private int States;
        private void refreshItem() 
        {
            grpBAT1.Visible = false;
            grpBAT2.Visible = false;
            if ((gBatteryLit != null) && (gBatteryLit.Count >= 1))
            {
                //this.Size = new System.Drawing.Size(475, 363);
                if (gBatteryLit.ContainsKey(0)) {
                    grpBAT1.Visible = true;
                    lbCurrentCapacity1.Text = "CurrentCapacity : " + gBatteryLit[0].CurrentCapacity.ToString();
                    lbDesignedMaxCapacity1.Text = "DesignedMaxCapacity : " + gBatteryLit[0].DesignedMaxCapacity.ToString();
                    lbDischargeRate1.Text = "DischargeRate : " + gBatteryLit[0].DischargeRate.ToString();
                    lbFullChargeCapacity1.Text = "FullChargeCapacity : " + gBatteryLit[0].FullChargeCapacity.ToString();
                    lbVoltage1.Text = "Voltage : " + gBatteryLit[0].Voltage.ToString();
                    lbManufactureName1.Text = "ManufactureName : " + gBatteryLit[0].ManufactureName.ToString();
                    lbSerialNumber1.Text = "SerialNumber : " + gBatteryLit[0].SerialNumber.ToString();
                    lbDeviceName1.Text = "DeviceName : " + gBatteryLit[0].DeviceName.ToString();
                    StateStr = "PowerStatus : ";
                    if (((int)gBatteryLit[0].PowerStatus & (int)Win32.POWER_STATE.BATTERY_CHARGING) != 0)
                    {
                        StateStr += " Charging";
                    }
                    else if (((int)gBatteryLit[0].PowerStatus & (int)Win32.POWER_STATE.BATTERY_DISCHARGING) != 0)
                    {
                        StateStr += " Discharging";
                    }
                    else
                    {
                        StateStr += " None";
                    }
                    if (((int)gBatteryLit[0].PowerStatus & (int)Win32.POWER_STATE.BATTERY_POWER_ONLINE) != 0)
                    {
                        StateStr += " && Online";
                    }
                    if (((int)gBatteryLit[0].PowerStatus & (int)Win32.POWER_STATE.BATTERY_CRITICAL) != 0)
                    {
                        StateStr += " && Critical Low";
                    }
                    lbPowerStatus1.Text = StateStr;                    
                }
                if (gBatteryLit.ContainsKey(1))
                {
                    //this.Size = new System.Drawing.Size(929, 363);
                    grpBAT2.Visible = true;
                    lbCurrentCapacity2.Text = "CurrentCapacity : " + gBatteryLit[1].CurrentCapacity.ToString();
                    lbDesignedMaxCapacity2.Text = "DesignedMaxCapacity : " + gBatteryLit[1].DesignedMaxCapacity.ToString();
                    lbDischargeRate2.Text = "DischargeRate : " + gBatteryLit[1].DischargeRate.ToString();
                    lbFullChargeCapacity2.Text = "FullChargeCapacity : " + gBatteryLit[1].FullChargeCapacity.ToString();
                    lbVoltage2.Text = "Voltage : " + gBatteryLit[1].Voltage.ToString();
                    lbManufactureName2.Text = "ManufactureName : " + gBatteryLit[1].ManufactureName.ToString();
                    lbSerialNumber2.Text = "SerialNumber : " + gBatteryLit[1].SerialNumber.ToString();
                    lbDeviceName2.Text = "DeviceName : " + gBatteryLit[1].DeviceName.ToString();
                    StateStr = "PowerStatus : ";
                    if (((int)gBatteryLit[1].PowerStatus & (int)Win32.POWER_STATE.BATTERY_CHARGING) != 0)
                    {
                        StateStr += " Charging";
                    }
                    else if (((int)gBatteryLit[1].PowerStatus & (int)Win32.POWER_STATE.BATTERY_DISCHARGING) != 0)
                    {
                        StateStr += " Discharging";
                    }
                    else
                    {
                        StateStr += " None";
                    }
                    if (((int)gBatteryLit[1].PowerStatus & (int)Win32.POWER_STATE.BATTERY_POWER_ONLINE) != 0)
                    {
                        StateStr += " && Online";
                    }
                    if (((int)gBatteryLit[1].PowerStatus & (int)Win32.POWER_STATE.BATTERY_CRITICAL) != 0)
                    {
                        StateStr += " && Critical Low";
                    }
                    lbPowerStatus2.Text = StateStr;
                }
            }
        
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                BatteryInfo.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                timer1.Stop();
                timer1.Enabled = false;
            }
            refreshItem();
        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            BatteryInfo.CloseBattery();
        }
    }
}
