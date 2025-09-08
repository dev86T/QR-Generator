using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;
using System.Drawing;
using System.IO;

namespace Frontend
{
    public partial class Form1 : Form
    {
        private readonly HttpClient httpClient;

        public Form1()
        {
            InitializeComponent();
            httpClient = new HttpClient { BaseAddress = new Uri("http://localhost:5112/") };
            generateButton.Click += buttonGenerate;
        }

        private void GenerateButton(object? sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private async void buttonGenerate(object sender, EventArgs e)
        {
            try
            {
                var url = URLTextBox.Text.Trim();

                if (string.IsNullOrEmpty(url))
                {
                    MessageBox.Show("Please enter a URL first!", "Warning");
                    return;
                }

                var request = new
                {
                    QRString = url,
                    QRBox = true,
                };

                var json = JsonSerializer.Serialize(request);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await httpClient.PostAsync("api/QRCode/Generate", content);

                if (response.IsSuccessStatusCode)
                {
                    // Читаем байты изображения напрямую
                    var imageBytes = await response.Content.ReadAsByteArrayAsync();

                    using (var ms = new MemoryStream(imageBytes))
                    {
                        QRBox.Image = Image.FromStream(ms);
                    }

                    labelServerOutput.Text = "QR Code generated successfully!";
                }
                else
                {
                    labelServerOutput.Text = $"Error: {response.StatusCode}";
                    QRBox.Image = null;

                    // Попробуем прочитать текст ошибки
                    var errorText = await response.Content.ReadAsStringAsync();
                    if (!string.IsNullOrEmpty(errorText))
                    {
                        MessageBox.Show($"Server error: {errorText}", "Error");
                    }
                }
            }
            catch (Exception ex)
            {
                labelServerOutput.Text = "Connection error";
                QRBox.Image = null;
                MessageBox.Show($"Error: {ex.Message}", "Error");
            }
        }
    }
}