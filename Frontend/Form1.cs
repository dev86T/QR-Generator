using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;

namespace Frontend
{
    public partial class Form1 : Form
    {
        private readonly HttpClient httpClient;
        public Form1()
        {
            InitializeComponent();
            httpClient = new HttpClient { BaseAddress = new Uri("http://localhost:5218/") };
        }
        
       }
}
