using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net;
using System.Net.Sockets;   

namespace ClientBTL
{
    public partial class frmClient : Form
    {
        TcpClient client;
        NetworkStream stream;

        byte[] dataRcv = new byte[1024 * 100];
        public frmClient()
        {
            InitializeComponent();
        }

        private void frmClient_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Add("HTML");

            comboBox1.Items.Add("XML");

            comboBox1.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                client = new TcpClient("127.0.0.1", 8080);

                stream = client.GetStream();

                string type = comboBox1.Text;

                string data = type + "|" + textBox1.Text;

                byte[] dataSend = Encoding.UTF8.GetBytes(data);

                stream.Write(dataSend, 0, dataSend.Length);

                int len = stream.Read(dataRcv, 0, dataRcv.Length);

                string result = Encoding.UTF8.GetString(dataRcv, 0, len);

                richTextBox1.Text = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }



        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
