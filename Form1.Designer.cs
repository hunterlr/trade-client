namespace trade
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
        /// 设计器支持所需的方法 - 不要
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.resulttb = new System.Windows.Forms.TextBox();
            this.clearbtn = new System.Windows.Forms.Button();
            this.shbtn = new System.Windows.Forms.Button();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.checkBox2 = new System.Windows.Forms.CheckBox();
            this.timelb = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.valuetb = new System.Windows.Forms.TextBox();
            this.comtimetb = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.buymemtb = new System.Windows.Forms.TextBox();
            this.newpriceLB = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.groupTime = new System.Windows.Forms.GroupBox();
            this.groupTime.SuspendLayout();
            this.SuspendLayout();
            // 
            // resulttb
            // 
            this.resulttb.BackColor = System.Drawing.SystemColors.ControlLightLight;
            resources.ApplyResources(this.resulttb, "resulttb");
            this.resulttb.Name = "resulttb";
            this.resulttb.ReadOnly = true;
            // 
            // clearbtn
            // 
            resources.ApplyResources(this.clearbtn, "clearbtn");
            this.clearbtn.Name = "clearbtn";
            this.clearbtn.UseVisualStyleBackColor = true;
            this.clearbtn.Click += new System.EventHandler(this.clearbtn_Click);
            // 
            // shbtn
            // 
            resources.ApplyResources(this.shbtn, "shbtn");
            this.shbtn.Name = "shbtn";
            this.shbtn.UseVisualStyleBackColor = true;
            this.shbtn.Click += new System.EventHandler(this.shbtn_Click);
            // 
            // checkBox1
            // 
            resources.ApplyResources(this.checkBox1, "checkBox1");
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // checkBox2
            // 
            resources.ApplyResources(this.checkBox2, "checkBox2");
            this.checkBox2.Name = "checkBox2";
            this.checkBox2.UseVisualStyleBackColor = true;
            this.checkBox2.CheckedChanged += new System.EventHandler(this.checkBox2_CheckedChanged);
            // 
            // timelb
            // 
            resources.ApplyResources(this.timelb, "timelb");
            this.timelb.Name = "timelb";
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            resources.ApplyResources(this.comboBox1, "comboBox1");
            this.comboBox1.Name = "comboBox1";
            // 
            // valuetb
            // 
            resources.ApplyResources(this.valuetb, "valuetb");
            this.valuetb.Name = "valuetb";
            // 
            // comtimetb
            // 
            resources.ApplyResources(this.comtimetb, "comtimetb");
            this.comtimetb.Name = "comtimetb";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // buymemtb
            // 
            resources.ApplyResources(this.buymemtb, "buymemtb");
            this.buymemtb.Name = "buymemtb";
            // 
            // newpriceLB
            // 
            resources.ApplyResources(this.newpriceLB, "newpriceLB");
            this.newpriceLB.Name = "newpriceLB";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // groupTime
            // 
            this.groupTime.Controls.Add(this.label3);
            this.groupTime.Controls.Add(this.newpriceLB);
            this.groupTime.Controls.Add(this.buymemtb);
            this.groupTime.Controls.Add(this.label1);
            this.groupTime.Controls.Add(this.comtimetb);
            this.groupTime.Controls.Add(this.valuetb);
            this.groupTime.Controls.Add(this.comboBox1);
            this.groupTime.Controls.Add(this.label4);
            resources.ApplyResources(this.groupTime, "groupTime");
            this.groupTime.Name = "groupTime";
            this.groupTime.TabStop = false;
            // 
            // Form1
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.groupTime);
            this.Controls.Add(this.timelb);
            this.Controls.Add(this.checkBox2);
            this.Controls.Add(this.checkBox1);
            this.Controls.Add(this.shbtn);
            this.Controls.Add(this.clearbtn);
            this.Controls.Add(this.resulttb);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form1_FormClosed);
            this.Shown += new System.EventHandler(this.Form1_Shown);
            this.groupTime.ResumeLayout(false);
            this.groupTime.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox resulttb;
        private System.Windows.Forms.Button clearbtn;
        private System.Windows.Forms.Button shbtn;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.CheckBox checkBox2;
        private System.Windows.Forms.Label timelb;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.TextBox valuetb;
        private System.Windows.Forms.TextBox comtimetb;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox buymemtb;
        private System.Windows.Forms.Label newpriceLB;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox groupTime;
    }
}

