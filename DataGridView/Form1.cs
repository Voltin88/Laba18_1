//DataGridView

using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace DataGridView
{
    public partial class Form1 : Form
    {
        private BindingSource bindingSource;
        private DataTable dataTable;

        public Form1()
        {
            InitializeComponent();
            InitializeDataBinding();
        }

        private void InitializeDataBinding()
        {
            dataTable = new DataTable("Books");
            dataTable.Columns.Add("ID", typeof(int));
            dataTable.Columns.Add("Title", typeof(string));
            dataTable.Columns.Add("Author", typeof(string));
            dataTable.Columns.Add("Year", typeof(int));
            dataTable.Columns.Add("Price", typeof(decimal));

            dataTable.PrimaryKey = new DataColumn[] { dataTable.Columns["ID"] };

            dataTable.Rows.Add(1, "Капитанская дочка", "Александр Пушкин", 1836, 450.00m);
            dataTable.Rows.Add(2, "Война и мир", "Лев Толстой", 1869, 1200.00m);
            dataTable.Rows.Add(3, "Преступление и наказание", "Фёдор Достоевский", 1866, 650.00m);
            dataTable.Rows.Add(4, "Мёртвые души", "Николай Гоголь", 1842, 500.00m);
            dataTable.Rows.Add(5, "Анна Каренина", "Лев Толстой", 1877, 750.00m);

            bindingSource = new BindingSource();
            bindingSource.DataSource = dataTable;

            dataGridView1.DataSource = bindingSource;

            ConfigureColumns();
        }

        private void ConfigureColumns()
        {
            dataGridView1.Columns["ID"].HeaderText = "ИД";
            dataGridView1.Columns["ID"].Width = 50;
            dataGridView1.Columns["ID"].ReadOnly = true;

            dataGridView1.Columns["Title"].HeaderText = "Название книги";
            dataGridView1.Columns["Title"].Width = 200;

            dataGridView1.Columns["Author"].HeaderText = "Автор";
            dataGridView1.Columns["Author"].Width = 150;

            dataGridView1.Columns["Year"].HeaderText = "Год издания";
            dataGridView1.Columns["Year"].Width = 90;

            dataGridView1.Columns["Price"].HeaderText = "Цена";
            dataGridView1.Columns["Price"].Width = 90;
            dataGridView1.Columns["Price"].DefaultCellStyle.Format = "C2"; 
        }

        private void btnApplyFilter_Click(object sender, EventArgs e)
        {
            string authorFilter = txtAuthorFilter.Text.Trim();
            string yearFilter = txtYearFilter.Text.Trim();

            List<string> expressions = new List<string>();

            if (!string.IsNullOrEmpty(authorFilter))
            {
                expressions.Add($"Author LIKE '%{authorFilter}%'");
            }

            if (!string.IsNullOrEmpty(yearFilter))
            {
                if (int.TryParse(yearFilter, out int year))
                {
                    expressions.Add($"Year = {year}");
                }
                else
                {
                    MessageBox.Show("Пожалуйста, введите корректный числовой год!", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            if (expressions.Count > 0)
            {
                bindingSource.Filter = string.Join(" AND ", expressions);
            }
            else
            {
                bindingSource.Filter = null; 
            }
        }

        private void btnClearFilter_Click(object sender, EventArgs e)
        {
            txtAuthorFilter.Clear();
            txtYearFilter.Clear();
            bindingSource.Filter = null; 
        }

        private void btnSortByTitle_Click(object sender, EventArgs e)
        {
            if (bindingSource.Sort == "Title ASC")
                bindingSource.Sort = "Title DESC";
            else
                bindingSource.Sort = "Title ASC";
        }

        private void btnSortByPrice_Click(object sender, EventArgs e)
        {
            if (bindingSource.Sort == "Price ASC")
                bindingSource.Sort = "Price DESC";
            else
                bindingSource.Sort = "Price ASC";
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}