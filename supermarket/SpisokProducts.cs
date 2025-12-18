using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SupermarketApp
{
    public partial class SpisokProducts : Form
    {
        private string connectionString = @"Server=DESKTOP-99SEGKB\SQLEXPRESS;Database=supermarket;Integrated Security=True;";


        public SpisokProducts()
        {
            InitializeComponent();
            LoadProducts();
        }

        private void LoadProducts()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT id, name, price FROM products";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    comboBoxProducts.Items.Clear();
                    while (reader.Read())
                    {
                        string name = reader["name"].ToString();
                        decimal price = Convert.ToDecimal(reader["price"]);
                        int id = Convert.ToInt32(reader["id"]);
                        comboBoxProducts.Items.Add(new ProductItem { Id = id, Name = name, Price = price });
                    }
                    reader.Close();
                    if (comboBoxProducts.Items.Count > 0)
                        comboBoxProducts.SelectedIndex = 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки товаров: " + ex.Message);
                }
            }
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            if (comboBoxProducts.SelectedItem != null)
            {
                listBoxCart.Items.Add(comboBoxProducts.SelectedItem);
            }
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            listBoxCart.Items.Clear();
            textBoxTotal.Text = "";
        }

        private void buttonCalculate_Click(object sender, EventArgs e)
        {
            decimal total = 0;
            foreach (ProductItem item in listBoxCart.Items)
            {
                total += item.Price;
            }
            textBoxTotal.Text = total.ToString("F2") + " руб.";
        }
    }

    // Вспомогательный класс для хранения данных о товаре
    public class ProductItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }

        public override string ToString()
        {
            return $"{Name} — {Price:F2} руб.";
        }
    }
}