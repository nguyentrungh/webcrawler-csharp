using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;   
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using HtmlAgilityPack;
using System.Xml;
using System.Xml.Linq;
using System.Linq;

namespace ServerBTL
{
    public partial class frmServer : Form
    {
        TcpListener server;
        TcpClient client;
        NetworkStream stream;

        byte[] dataRcv = new byte[1024];
        

        public frmServer()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                server = new TcpListener(IPAddress.Any, 8080);
                server.Start();
                label1.Text = "Server Running";
                listBox1.Items.Add("Server đang chạy...");
                Thread th = new Thread(receivedData);
                th.IsBackground = true;
                th.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        void receivedData()
        {
            while (true)
            {
                try
                {
                    client = server.AcceptTcpClient();
                    stream = client.GetStream();
                    int len = stream.Read(dataRcv, 0, dataRcv.Length);
                    string data = Encoding.UTF8.GetString(dataRcv, 0, len);
                    string[] arr = data.Split('|');
                    string type = arr[0];
                    string url = arr[1];
                    Invoke((MethodInvoker)delegate
                    {
                        listBox1.Items.Add("Client gửi: " + url);
                    });
                    string result = "";
                    if (type == "HTML")
                    {
                        result = crawlHTML(url);
                    }
                    else
                    {
                        result = crawlXML(url);
                    }

                    byte[] dataSend = Encoding.UTF8.GetBytes(result);
                    stream.Write(dataSend, 0, dataSend.Length);
                }
                catch
                {

                }
            }
        }

        string crawlHTML(string url)
        {
            try
            {
                HttpWebRequest request =
                    (HttpWebRequest)WebRequest.Create(url);

                request.UserAgent = "Mozilla/5.0";

                HttpWebResponse response =
                    (HttpWebResponse)request.GetResponse();

                StreamReader sr =
                    new StreamReader(response.GetResponseStream(),
                    Encoding.UTF8);

                string html = sr.ReadToEnd();

                HtmlAgilityPack.HtmlDocument doc =
                    new HtmlAgilityPack.HtmlDocument();

                doc.LoadHtml(html);

                var titleNode =
                    doc.DocumentNode.SelectSingleNode("//title");

                string title = "";

                if (titleNode != null)
                {
                    title = titleNode.InnerText;
                }

                // BODY MỚI
                var pNodes = doc.DocumentNode.SelectNodes("//p");

                string body = "";

                if (pNodes != null)
                {
                    int count = 0;

                    foreach (var p in pNodes)
                    {
                        string text = p.InnerText.Trim();

                        text = text.Replace("\n", "");
                        text = text.Replace("\r", "");

                        if (text.Length > 50)
                        {
                            body += text + "\r\n\r\n";

                            count++;
                        }

                        if (count >= 10)
                        {
                            break;
                        }
                    }
                }

                return "TITLE:\n" + title +
                       "\n\nBODY:\n" + body;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        string crawlXML(string url)
        {
            try
            {
                XDocument doc = XDocument.Load(url);

                var items = doc.Descendants("item");

                string result = "";

                int count = 0;

                foreach (var item in items)
                {
                    string title = "";

                    string description = "";

                    string link = "";

                    var titleNode = item.Element("title");

                    var descNode = item.Element("description");

                    var linkNode = item.Element("link");

                    if (titleNode != null)
                    {
                        title = titleNode.Value;
                    }
                    if (title.Length > 100)
                    {
                        title = title.Substring(0, 100) + "...";
                    }

                    if (descNode != null)
                    {
                        description = descNode.Value;

                        HtmlAgilityPack.HtmlDocument htmlDoc =
                            new HtmlAgilityPack.HtmlDocument();

                        htmlDoc.LoadHtml(description);

                        description =
                            htmlDoc.DocumentNode.InnerText.Trim();
                    }

                    if (description.Length > 300)
                    {
                        description =
                            description.Substring(0, 300) + "...";
                    }

                    if (linkNode != null)
                    {
                        link = linkNode.Value;
                    }

                    result +=
     "TITLE: " + title +
     "\r\n\r\n" +

     "DESCRIPTION:\r\n" + description +
     "\r\n\r\n" +

     "LINK:\r\n" + link +
     "\r\n\r\n----------------------\r\n\r\n";

                    count++;

                    if (count >= 5)
                    {
                        break;
                    }
                }

                return result;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }



        string crawlData(string url)
        {
            try
            {
                WebClient wc = new WebClient();

                wc.Encoding = Encoding.UTF8;

                string html = wc.DownloadString(url);

                return html;
            }
            catch
            {
                return "Lỗi crawl dữ liệu";
            }
        }



    }
}
