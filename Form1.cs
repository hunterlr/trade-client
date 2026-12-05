using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.Media;
using System.IO;
using System.Xml;
using System.Collections;
//关闭登录
using WebSocketSharp;
using System.Threading;
using Newtonsoft.Json;

namespace trade
{
    public partial class Form1 : Form
    {

        //static string ptname;
        // static int baseAddress;

        SimulateButton[] sb;

        Invoker invoker;

        string soundfile = "\\sound.wav";

        Form2 dwform;

        bool flag = false;

        int istest = 0;

        int issecond = 0;
        int time = 0;


        public Form1()
        {
            InitializeComponent();
            InitializeConfig();
            //关闭登录
            InitializeWS();

            BackgroundWorker bgWorker = new BackgroundWorker();
            bgWorker.DoWork += new DoWorkEventHandler(bgWorker_DoWork);
            bgWorker.RunWorkerAsync("ping");
        }


        //初始化下拉菜单
        private void InitializeConfig()
        {

            
            //test 0:没有日志，1：监控后一直记录（去重）；2：关闭自动下单后，写入数组内数据
            try 
            {
                string xmlpath = Directory.GetCurrentDirectory() + "\\config.xml";

                DataSet xmlds = new DataSet();
                xmlds.ReadXml(xmlpath);
                comboBox1.DisplayMember = "name";
                comboBox1.ValueMember = "value";
                comboBox1.DataSource = xmlds.Tables["pt"];
                comboBox1.SelectedIndex = 0;


                DataTable dt = xmlds.Tables["button"];
                int col = dt.Rows.Count;
                sb = new SimulateButton[col];

                for (int i = 0; i < col; i++)
                {
                    SimulateButton b = new SimulateButton();
                    b.PointX = int.Parse(dt.Rows[i]["pointx"].ToString());
                    b.PointY = int.Parse(dt.Rows[i]["pointy"].ToString());
                    b.Distance = int.Parse(dt.Rows[i]["distance"].ToString());
                    sb[i] = b;
                }

                DataTable test = xmlds.Tables["Test"];
                istest = test == null?0:int.Parse(test.Rows[0]["test"].ToString());

                
                DataTable app = xmlds.Tables["App"];
                if (app != null)
                {
                    issecond = int.Parse(app.Rows[0]["second"].ToString());
                    time = int.Parse(app.Rows[0]["time"].ToString());
                }



            }
            catch(Exception ex)
            {
                MessageBox.Show("can not find config file!");
                Application.Exit();
            }
            

        }


        private void InitializeWS()
        {
            //重复登录
            //Global.ws.Send("{\"type\":\"loginuid\",\"uid\":\"" + Global.uid + "\"}");

            //关闭登录
            Global.ws.OnMessage += (sender, e) =>
            {
                //e.Data
                WSRequest wsr = JsonConvert.DeserializeObject<WSRequest>(e.Data);
                switch (wsr.action)
                {
                    case "exit":
                        Global.isclose = true;
                        MessageBox.Show(wsr.msg);
                        System.Environment.Exit(0);
                        break;
                    default:
                        break;
                }
                //MessageBox.Show(e.Data);
            };

        }


        public void bgWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            //关闭登录
            while (true)
            {
                Global.ws.Send("{\"type\":\"ping\"}");
                Thread.Sleep(10000);
            }
            
        }


        //msg 0 显示价格，1成功标识，2成功后弹框，3,4时间
        public void UpdateTxtMethod(string str)
        {
            string[] msg = str.Split('|');
           
            newpriceLB.Text = msg[0];

         
            timelb.Text = msg[4];
            if (msg[1] != "")
            {
                SoundPlay();
                resulttb.SelectionStart = resulttb.Text.Length;
                resulttb.AppendText(msg[1] + "\r\n");
                resulttb.ScrollToCaret();

                //关闭登陆
                string pmsg = "{\"type\":\"orderref\",\"uid\":\"" + Global.uid + "\",\"orderstring\":\"" + msg[1] + "\"}";
                Global.ws.Send(pmsg);


                

                //string url = Global.url + "postmsg";
                //string postdata = "name=" + Global.uid + "&orderstring=" + msg[1];
                //string request = Httppost.request(url, postdata);

            }

            if (msg[2] != "")
            {
                MessageBox.Show(msg[2]);
                checkBox1.Checked = false;
            }

            if (msg[3] != "")
            {
                checkBox2.Checked = false;
            }


        }





        public void AsynUpdateTxtMethod(string msg)
        {
            if (this.InvokeRequired)
            {

                this.BeginInvoke(new Invoker.CallbackFunc(UpdateTxtMethod), msg);


            }
            else
            {
                UpdateTxtMethod(msg);
            }
        }


        private void clearbtn_Click(object sender, EventArgs e)
        {
            resulttb.Text = "";
        }

        private void shbtn_Click(object sender, EventArgs e)
        {
            Tabttb();
        }

        private void Tabttb()
        {
            if (flag)
            {
                flag = !flag;
                shbtn.Text = "show";
                dwform.Close();
            }
            else
            {
                dwform = new Form2(sb);
                flag = !flag;
                shbtn.Text = "hide";
                dwform.Show();
            }
        }

        private void Form1_Shown(object sender, EventArgs e)
        {
            Tabttb();
        }

        private void SoundPlay()
        {
            string soundfileall = Directory.GetCurrentDirectory() + soundfile;
            if (File.Exists(soundfileall))
            {
                SoundPlayer player = new SoundPlayer();
                player.SoundLocation = soundfileall;
                player.Play();
            }
        }


        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

                if (((CheckBox)sender).Checked == true)
                {

                    //if (bg.IsBusy)
                    //    return;
                    comboBox1.Enabled = false;
                    buymemtb.Enabled = false;

                    comtimetb.Enabled = false;
                    valuetb.Enabled = false;



                    checkBox2.Enabled = true;

                    try
                    {
                        string ptname = comboBox1.SelectedValue.ToString();
                        int baseAddress = Convert.ToInt32(buymemtb.Text, 16);
                        int comtime = Convert.ToInt32(comtimetb.Text);
                        double value = Convert.ToDouble(valuetb.Text);


                        invoker = new Invoker(ptname, baseAddress, comtime, value, sb, istest, issecond, time, AsynUpdateTxtMethod);
                        invoker.DoThread();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("please refill these configurations");
                        ((CheckBox)sender).Checked = false;
                    }



                }
                else
                {
                    comboBox1.Enabled = true;
                    buymemtb.Enabled = true;
                    comtimetb.Enabled = true;
                    valuetb.Enabled = true;

                    checkBox2.Checked = false;
                    checkBox2.Enabled = false;

                    if (invoker != null)
                    {
                        invoker.Stop();

                    }
                }
            

            
            
        }


        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            Global.isauto = ((CheckBox)sender).Checked;
            if (!((CheckBox)sender).Checked)
            {
                Global.flag = true;
            }
            else
            {
                //string urlext = "postimage";
                //string postdata = "imagetype=clickauto&uid=" + Global.uid + "&image=" + GetScreen.getScreen();
                //BackgroundPost bgPost = new BackgroundPost(urlext, postdata);
                //bgPost.DoPost();
            }
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            System.Environment.Exit(0);
        }



    }

    class WSRequest
    {
        public string action { get; set; }
        public string status { get; set; }
        public string msg { get; set; }

    }

}
