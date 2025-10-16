using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace _01_sync_client
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private TextBlock GetMessageTextBox()
        {
            return MessageTextBox;
        }

        private void SendButton_Click(object sender, RoutedEventArgs e, TextBlock messageTextBox)
        {
            string ip = IpTextBox.Text.Trim();
            if (!int.TryParse(PortTextBox.Text.Trim(), out int port))
            {
                MessageBox.Show("Некоректний порт.");
                return;
            }

            string message = MessageTextBox.Text.Trim();
            if (string.IsNullOrEmpty(message))
            {
                MessageBox.Show("Введіть повідомлення.");
                return;
            }

            try
            {
                UdpClient client = new UdpClient();
                IPEndPoint serverEndPoint = new IPEndPoint(IPAddress.Parse(ip), port);

                byte[] data = Encoding.Unicode.GetBytes(message);
                client.Send(data, data.Length, serverEndPoint);

                DialogListBox.Items.Add($"🧑 Ви: {message}");

                IPEndPoint remoteIp = null;
                byte[] responseData = client.Receive(ref remoteIp);
                string response = Encoding.Unicode.GetString(responseData);

                DialogListBox.Items.Add($"🤖 Говорун: {response}");
                messageTextBox.Text = " ";
                client.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка: " + ex.Message);
            }
        }
    }
}
