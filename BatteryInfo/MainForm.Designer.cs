namespace BatteryInfo
{
    partial class MainForm
    {
        /// <summary>
        /// 設計工具所需的變數。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清除任何使用中的資源。
        /// </summary>
        /// <param name="disposing">如果應該處置 Managed 資源則為 true，否則為 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 設計工具產生的程式碼

        /// <summary>
        /// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器
        /// 修改這個方法的內容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.grpBAT1 = new System.Windows.Forms.GroupBox();
            this.lbSerialNumber1 = new System.Windows.Forms.Label();
            this.lbManufactureName1 = new System.Windows.Forms.Label();
            this.lbPowerStatus1 = new System.Windows.Forms.Label();
            this.lbDischargeRate1 = new System.Windows.Forms.Label();
            this.lbVoltage1 = new System.Windows.Forms.Label();
            this.lbFullChargeCapacity1 = new System.Windows.Forms.Label();
            this.lbDesignedMaxCapacity1 = new System.Windows.Forms.Label();
            this.lbCurrentCapacity1 = new System.Windows.Forms.Label();
            this.grpBAT2 = new System.Windows.Forms.GroupBox();
            this.lbSerialNumber2 = new System.Windows.Forms.Label();
            this.lbManufactureName2 = new System.Windows.Forms.Label();
            this.lbPowerStatus2 = new System.Windows.Forms.Label();
            this.lbDischargeRate2 = new System.Windows.Forms.Label();
            this.lbVoltage2 = new System.Windows.Forms.Label();
            this.lbFullChargeCapacity2 = new System.Windows.Forms.Label();
            this.lbDesignedMaxCapacity2 = new System.Windows.Forms.Label();
            this.lbCurrentCapacity2 = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.lbDeviceName1 = new System.Windows.Forms.Label();
            this.lbDeviceName2 = new System.Windows.Forms.Label();
            this.grpBAT1.SuspendLayout();
            this.grpBAT2.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpBAT1
            // 
            this.grpBAT1.Controls.Add(this.lbDeviceName1);
            this.grpBAT1.Controls.Add(this.lbSerialNumber1);
            this.grpBAT1.Controls.Add(this.lbManufactureName1);
            this.grpBAT1.Controls.Add(this.lbPowerStatus1);
            this.grpBAT1.Controls.Add(this.lbDischargeRate1);
            this.grpBAT1.Controls.Add(this.lbVoltage1);
            this.grpBAT1.Controls.Add(this.lbFullChargeCapacity1);
            this.grpBAT1.Controls.Add(this.lbDesignedMaxCapacity1);
            this.grpBAT1.Controls.Add(this.lbCurrentCapacity1);
            this.grpBAT1.Font = new System.Drawing.Font("新細明體", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.grpBAT1.Location = new System.Drawing.Point(12, 12);
            this.grpBAT1.Name = "grpBAT1";
            this.grpBAT1.Size = new System.Drawing.Size(434, 328);
            this.grpBAT1.TabIndex = 0;
            this.grpBAT1.TabStop = false;
            this.grpBAT1.Text = "Battery #1";
            // 
            // lbSerialNumber1
            // 
            this.lbSerialNumber1.AutoSize = true;
            this.lbSerialNumber1.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lbSerialNumber1.Location = new System.Drawing.Point(17, 268);
            this.lbSerialNumber1.Name = "lbSerialNumber1";
            this.lbSerialNumber1.Size = new System.Drawing.Size(106, 16);
            this.lbSerialNumber1.TabIndex = 1;
            this.lbSerialNumber1.Text = "SerialNumber : ";
            // 
            // lbManufactureName1
            // 
            this.lbManufactureName1.AutoSize = true;
            this.lbManufactureName1.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lbManufactureName1.Location = new System.Drawing.Point(17, 234);
            this.lbManufactureName1.Name = "lbManufactureName1";
            this.lbManufactureName1.Size = new System.Drawing.Size(136, 16);
            this.lbManufactureName1.TabIndex = 1;
            this.lbManufactureName1.Text = "ManufactureName : ";
            // 
            // lbPowerStatus1
            // 
            this.lbPowerStatus1.AutoSize = true;
            this.lbPowerStatus1.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lbPowerStatus1.Location = new System.Drawing.Point(17, 201);
            this.lbPowerStatus1.Name = "lbPowerStatus1";
            this.lbPowerStatus1.Size = new System.Drawing.Size(92, 16);
            this.lbPowerStatus1.TabIndex = 1;
            this.lbPowerStatus1.Text = "PowerStatus :";
            // 
            // lbDischargeRate1
            // 
            this.lbDischargeRate1.AutoSize = true;
            this.lbDischargeRate1.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lbDischargeRate1.Location = new System.Drawing.Point(17, 168);
            this.lbDischargeRate1.Name = "lbDischargeRate1";
            this.lbDischargeRate1.Size = new System.Drawing.Size(111, 16);
            this.lbDischargeRate1.TabIndex = 1;
            this.lbDischargeRate1.Text = "DischargeRate : ";
            // 
            // lbVoltage1
            // 
            this.lbVoltage1.AutoSize = true;
            this.lbVoltage1.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lbVoltage1.Location = new System.Drawing.Point(17, 137);
            this.lbVoltage1.Name = "lbVoltage1";
            this.lbVoltage1.Size = new System.Drawing.Size(69, 16);
            this.lbVoltage1.TabIndex = 1;
            this.lbVoltage1.Text = "Voltage : ";
            // 
            // lbFullChargeCapacity1
            // 
            this.lbFullChargeCapacity1.AutoSize = true;
            this.lbFullChargeCapacity1.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lbFullChargeCapacity1.Location = new System.Drawing.Point(17, 105);
            this.lbFullChargeCapacity1.Name = "lbFullChargeCapacity1";
            this.lbFullChargeCapacity1.Size = new System.Drawing.Size(144, 16);
            this.lbFullChargeCapacity1.TabIndex = 1;
            this.lbFullChargeCapacity1.Text = "FullChargeCapacity : ";
            // 
            // lbDesignedMaxCapacity1
            // 
            this.lbDesignedMaxCapacity1.AutoSize = true;
            this.lbDesignedMaxCapacity1.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lbDesignedMaxCapacity1.Location = new System.Drawing.Point(17, 73);
            this.lbDesignedMaxCapacity1.Name = "lbDesignedMaxCapacity1";
            this.lbDesignedMaxCapacity1.Size = new System.Drawing.Size(162, 16);
            this.lbDesignedMaxCapacity1.TabIndex = 1;
            this.lbDesignedMaxCapacity1.Text = "DesignedMaxCapacity : ";
            // 
            // lbCurrentCapacity1
            // 
            this.lbCurrentCapacity1.AutoSize = true;
            this.lbCurrentCapacity1.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lbCurrentCapacity1.Location = new System.Drawing.Point(17, 39);
            this.lbCurrentCapacity1.Name = "lbCurrentCapacity1";
            this.lbCurrentCapacity1.Size = new System.Drawing.Size(122, 16);
            this.lbCurrentCapacity1.TabIndex = 1;
            this.lbCurrentCapacity1.Text = "CurrentCapacity : ";
            // 
            // grpBAT2
            // 
            this.grpBAT2.Controls.Add(this.lbDeviceName2);
            this.grpBAT2.Controls.Add(this.lbSerialNumber2);
            this.grpBAT2.Controls.Add(this.lbManufactureName2);
            this.grpBAT2.Controls.Add(this.lbPowerStatus2);
            this.grpBAT2.Controls.Add(this.lbDischargeRate2);
            this.grpBAT2.Controls.Add(this.lbVoltage2);
            this.grpBAT2.Controls.Add(this.lbFullChargeCapacity2);
            this.grpBAT2.Controls.Add(this.lbDesignedMaxCapacity2);
            this.grpBAT2.Controls.Add(this.lbCurrentCapacity2);
            this.grpBAT2.Font = new System.Drawing.Font("新細明體", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.grpBAT2.Location = new System.Drawing.Point(461, 12);
            this.grpBAT2.Name = "grpBAT2";
            this.grpBAT2.Size = new System.Drawing.Size(434, 327);
            this.grpBAT2.TabIndex = 0;
            this.grpBAT2.TabStop = false;
            this.grpBAT2.Text = "Battery #2";
            // 
            // lbSerialNumber2
            // 
            this.lbSerialNumber2.AutoSize = true;
            this.lbSerialNumber2.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lbSerialNumber2.Location = new System.Drawing.Point(17, 268);
            this.lbSerialNumber2.Name = "lbSerialNumber2";
            this.lbSerialNumber2.Size = new System.Drawing.Size(106, 16);
            this.lbSerialNumber2.TabIndex = 1;
            this.lbSerialNumber2.Text = "SerialNumber : ";
            // 
            // lbManufactureName2
            // 
            this.lbManufactureName2.AutoSize = true;
            this.lbManufactureName2.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lbManufactureName2.Location = new System.Drawing.Point(17, 234);
            this.lbManufactureName2.Name = "lbManufactureName2";
            this.lbManufactureName2.Size = new System.Drawing.Size(136, 16);
            this.lbManufactureName2.TabIndex = 1;
            this.lbManufactureName2.Text = "ManufactureName : ";
            // 
            // lbPowerStatus2
            // 
            this.lbPowerStatus2.AutoSize = true;
            this.lbPowerStatus2.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lbPowerStatus2.Location = new System.Drawing.Point(17, 201);
            this.lbPowerStatus2.Name = "lbPowerStatus2";
            this.lbPowerStatus2.Size = new System.Drawing.Size(92, 16);
            this.lbPowerStatus2.TabIndex = 1;
            this.lbPowerStatus2.Text = "PowerStatus :";
            // 
            // lbDischargeRate2
            // 
            this.lbDischargeRate2.AutoSize = true;
            this.lbDischargeRate2.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lbDischargeRate2.Location = new System.Drawing.Point(17, 168);
            this.lbDischargeRate2.Name = "lbDischargeRate2";
            this.lbDischargeRate2.Size = new System.Drawing.Size(111, 16);
            this.lbDischargeRate2.TabIndex = 1;
            this.lbDischargeRate2.Text = "DischargeRate : ";
            // 
            // lbVoltage2
            // 
            this.lbVoltage2.AutoSize = true;
            this.lbVoltage2.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lbVoltage2.Location = new System.Drawing.Point(17, 137);
            this.lbVoltage2.Name = "lbVoltage2";
            this.lbVoltage2.Size = new System.Drawing.Size(69, 16);
            this.lbVoltage2.TabIndex = 1;
            this.lbVoltage2.Text = "Voltage : ";
            // 
            // lbFullChargeCapacity2
            // 
            this.lbFullChargeCapacity2.AutoSize = true;
            this.lbFullChargeCapacity2.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lbFullChargeCapacity2.Location = new System.Drawing.Point(17, 105);
            this.lbFullChargeCapacity2.Name = "lbFullChargeCapacity2";
            this.lbFullChargeCapacity2.Size = new System.Drawing.Size(144, 16);
            this.lbFullChargeCapacity2.TabIndex = 1;
            this.lbFullChargeCapacity2.Text = "FullChargeCapacity : ";
            // 
            // lbDesignedMaxCapacity2
            // 
            this.lbDesignedMaxCapacity2.AutoSize = true;
            this.lbDesignedMaxCapacity2.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lbDesignedMaxCapacity2.Location = new System.Drawing.Point(17, 73);
            this.lbDesignedMaxCapacity2.Name = "lbDesignedMaxCapacity2";
            this.lbDesignedMaxCapacity2.Size = new System.Drawing.Size(162, 16);
            this.lbDesignedMaxCapacity2.TabIndex = 1;
            this.lbDesignedMaxCapacity2.Text = "DesignedMaxCapacity : ";
            // 
            // lbCurrentCapacity2
            // 
            this.lbCurrentCapacity2.AutoSize = true;
            this.lbCurrentCapacity2.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lbCurrentCapacity2.Location = new System.Drawing.Point(17, 39);
            this.lbCurrentCapacity2.Name = "lbCurrentCapacity2";
            this.lbCurrentCapacity2.Size = new System.Drawing.Size(122, 16);
            this.lbCurrentCapacity2.TabIndex = 1;
            this.lbCurrentCapacity2.Text = "CurrentCapacity : ";
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 500;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // lbDeviceName1
            // 
            this.lbDeviceName1.AutoSize = true;
            this.lbDeviceName1.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lbDeviceName1.Location = new System.Drawing.Point(17, 302);
            this.lbDeviceName1.Name = "lbDeviceName1";
            this.lbDeviceName1.Size = new System.Drawing.Size(101, 16);
            this.lbDeviceName1.TabIndex = 1;
            this.lbDeviceName1.Text = "DeviceName : ";
            // 
            // lbDeviceName2
            // 
            this.lbDeviceName2.AutoSize = true;
            this.lbDeviceName2.Font = new System.Drawing.Font("新細明體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lbDeviceName2.Location = new System.Drawing.Point(18, 302);
            this.lbDeviceName2.Name = "lbDeviceName2";
            this.lbDeviceName2.Size = new System.Drawing.Size(101, 16);
            this.lbDeviceName2.TabIndex = 1;
            this.lbDeviceName2.Text = "DeviceName : ";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(906, 351);
            this.Controls.Add(this.grpBAT2);
            this.Controls.Add(this.grpBAT1);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MainForm";
            this.Text = "Battery Info";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.MainForm_FormClosed);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.grpBAT1.ResumeLayout(false);
            this.grpBAT1.PerformLayout();
            this.grpBAT2.ResumeLayout(false);
            this.grpBAT2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpBAT1;
        private System.Windows.Forms.Label lbCurrentCapacity1;
        private System.Windows.Forms.Label lbDesignedMaxCapacity1;
        private System.Windows.Forms.Label lbFullChargeCapacity1;
        private System.Windows.Forms.Label lbVoltage1;
        private System.Windows.Forms.Label lbDischargeRate1;
        private System.Windows.Forms.Label lbPowerStatus1;
        private System.Windows.Forms.Label lbManufactureName1;
        private System.Windows.Forms.Label lbSerialNumber1;
        private System.Windows.Forms.GroupBox grpBAT2;
        private System.Windows.Forms.Label lbSerialNumber2;
        private System.Windows.Forms.Label lbManufactureName2;
        private System.Windows.Forms.Label lbPowerStatus2;
        private System.Windows.Forms.Label lbDischargeRate2;
        private System.Windows.Forms.Label lbVoltage2;
        private System.Windows.Forms.Label lbFullChargeCapacity2;
        private System.Windows.Forms.Label lbDesignedMaxCapacity2;
        private System.Windows.Forms.Label lbCurrentCapacity2;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label lbDeviceName1;
        private System.Windows.Forms.Label lbDeviceName2;
    }
}

