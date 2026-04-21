using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace CRUD_App
{
    
    public partial class Form1 : Form
    {
        List<Product> productList = new List<Product>();

        public Form1()
        {
            InitializeComponent();
            SeedInitialData();
            UpdateListBox();
        }

        private void SeedInitialData()
        {
            productList.Add(new Product { Id = "01", Name = "Full Cream Milk", Price = "21.00" });
            productList.Add(new Product { Id = "02", Name = "Low Fat Milk", Price = "22.50" });
            productList.Add(new Product { Id = "03", Name = "Strawberry Yogurt", Price = "38.00" });
            productList.Add(new Product { Id = "04", Name = "Plain Greek Yogurt", Price = "45.00" });
            productList.Add(new Product { Id = "05", Name = "Mature Cheddar Cheese", Price = "75.00" });
            productList.Add(new Product { Id = "06", Name = "Salted Butter", Price = "85.00" });
            productList.Add(new Product { Id = "07", Name = "Fresh Cream", Price = "28.00" });
            productList.Add(new Product { Id = "08", Name = "Cottage Cheese", Price = "32.00" });
            productList.Add(new Product { Id = "09", Name = "Maas", Price = "35.00" });
            productList.Add(new Product { Id = "10", Name = "Gouda Cheese Slices", Price = "42.00" });
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Product p = new Product { Id = txtId.Text, Name = txtName.Text, Price = txtPrice.Text };
            productList.Add(p);
            UpdateListBox();
            ClearInputs();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (lstProducts.SelectedIndex >= 0)
            {
                Product p = productList[lstProducts.SelectedIndex];
                p.Id = txtId.Text;
                p.Name = txtName.Text;
                p.Price = txtPrice.Text;
                UpdateListBox();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lstProducts.SelectedIndex >= 0)
            {
                productList.RemoveAt(lstProducts.SelectedIndex);
                UpdateListBox();
                ClearInputs();
            }
        }

        private void UpdateListBox()
        {
            lstProducts.Items.Clear();
            foreach (var p in productList)
            {
                lstProducts.Items.Add(p);
            }
        }

        private void ClearInputs()
        {
            txtId.Clear();
            txtName.Clear();
            txtPrice.Clear();
        }

        private void lstProducts_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstProducts.SelectedIndex >= 0)
            {
                Product selected = productList[lstProducts.SelectedIndex];
                txtId.Text = selected.Id;
                txtName.Text = selected.Name;
                txtPrice.Text = selected.Price;
            }
        }

        
        private void label1_Click(object sender, EventArgs e)
        {
        }
    }

  
    public class Product
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Price { get; set; }

        public override string ToString()
        {
            return $"[{Id}] {Name} - R{Price}";
        }
    }
}