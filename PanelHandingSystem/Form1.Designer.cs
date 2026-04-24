namespace PanelHandingSystem
{
    partial class Form1
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.richTextBox_LogRecord = new System.Windows.Forms.RichTextBox();
            this.btnConnectScan1 = new System.Windows.Forms.Button();
            this.btnStartScan1 = new System.Windows.Forms.Button();
            this.btnConnectPLC = new System.Windows.Forms.Button();
            this.btnWriteCoil = new System.Windows.Forms.Button();
            this.btnWriteData = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // richTextBox_LogRecord
            // 
            this.richTextBox_LogRecord.BackColor = System.Drawing.SystemColors.InfoText;
            this.richTextBox_LogRecord.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.richTextBox_LogRecord.Font = new System.Drawing.Font("宋体", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.richTextBox_LogRecord.ForeColor = System.Drawing.SystemColors.Window;
            this.richTextBox_LogRecord.Location = new System.Drawing.Point(0, 463);
            this.richTextBox_LogRecord.Name = "richTextBox_LogRecord";
            this.richTextBox_LogRecord.Size = new System.Drawing.Size(1410, 246);
            this.richTextBox_LogRecord.TabIndex = 1;
            this.richTextBox_LogRecord.Text = "";
            // 
            // btnConnectScan1
            // 
            this.btnConnectScan1.Location = new System.Drawing.Point(10, 77);
            this.btnConnectScan1.Name = "btnConnectScan1";
            this.btnConnectScan1.Size = new System.Drawing.Size(137, 47);
            this.btnConnectScan1.TabIndex = 2;
            this.btnConnectScan1.Text = "连接一号扫码枪";
            this.btnConnectScan1.UseVisualStyleBackColor = true;
            this.btnConnectScan1.Click += new System.EventHandler(this.btnConnectScan1_Click);
            // 
            // btnStartScan1
            // 
            this.btnStartScan1.Location = new System.Drawing.Point(203, 77);
            this.btnStartScan1.Name = "btnStartScan1";
            this.btnStartScan1.Size = new System.Drawing.Size(128, 47);
            this.btnStartScan1.TabIndex = 3;
            this.btnStartScan1.Text = "触发一号扫码枪";
            this.btnStartScan1.UseVisualStyleBackColor = true;
            this.btnStartScan1.Click += new System.EventHandler(this.btnStartScan1_Click);
            // 
            // btnConnectPLC
            // 
            this.btnConnectPLC.Location = new System.Drawing.Point(781, 77);
            this.btnConnectPLC.Name = "btnConnectPLC";
            this.btnConnectPLC.Size = new System.Drawing.Size(136, 47);
            this.btnConnectPLC.TabIndex = 4;
            this.btnConnectPLC.Text = "连接 PLC";
            this.btnConnectPLC.UseVisualStyleBackColor = true;
            this.btnConnectPLC.Click += new System.EventHandler(this.btnConnectPLC_Click);
            // 
            // btnWriteCoil
            // 
            this.btnWriteCoil.Location = new System.Drawing.Point(957, 77);
            this.btnWriteCoil.Name = "btnWriteCoil";
            this.btnWriteCoil.Size = new System.Drawing.Size(136, 47);
            this.btnWriteCoil.TabIndex = 4;
            this.btnWriteCoil.Text = "测示写开关";
            this.btnWriteCoil.UseVisualStyleBackColor = true;
            this.btnWriteCoil.Click += new System.EventHandler(this.btnWriteCoil_Click);
            // 
            // btnWriteData
            // 
            this.btnWriteData.Location = new System.Drawing.Point(1126, 77);
            this.btnWriteData.Name = "btnWriteData";
            this.btnWriteData.Size = new System.Drawing.Size(136, 47);
            this.btnWriteData.TabIndex = 4;
            this.btnWriteData.Text = "测示写尺寸";
            this.btnWriteData.UseVisualStyleBackColor = true;
            this.btnWriteData.Click += new System.EventHandler(this.btnWriteData_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1410, 709);
            this.Controls.Add(this.btnWriteData);
            this.Controls.Add(this.btnWriteCoil);
            this.Controls.Add(this.btnConnectPLC);
            this.Controls.Add(this.btnStartScan1);
            this.Controls.Add(this.btnConnectScan1);
            this.Controls.Add(this.richTextBox_LogRecord);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.RichTextBox richTextBox_LogRecord;
        private System.Windows.Forms.Button btnConnectScan1;
        private System.Windows.Forms.Button btnStartScan1;
        private System.Windows.Forms.Button btnConnectPLC;
        private System.Windows.Forms.Button btnWriteCoil;
        private System.Windows.Forms.Button btnWriteData;
    }
}

