using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;


namespace IPI201_FIN
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void panelTop_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Form2_Load_1(object sender, EventArgs e)
        {





        }

        private void btn_view_Click(object sender, EventArgs e)
        {
            //panel_show_food.Controls.Clear();
            //Sandousha = new سندوشيات(show_all);
            //panel_show_food.Controls.Add(Sandousha);

            panelMain.Controls.Clear();
            اضافة_موظف g = new اضافة_موظف();
            panelMain .Controls.Add(g); 
                 
        }

        private void lbl_icon_user_Click(object sender, EventArgs e)
        {

        }

        private void btn_schedule_Click(object sender, EventArgs e)
        {
            // string connString = @"Server =.\" + t + "; Database = HOOSSS; User Id = sa; Password = 123;";
            string connString = @"Server =.\zied; Database = HOOSSS; User Id = sa; Password = 123;";

            using (SqlConnection con = new SqlConnection(connString))
            {
                try
                {
                    con.Open();
                    string query = "SELECT * FROM المواعيد";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;

                }
                catch (Exception ex)
                {
                    MessageBox.Show("خطأ في تحميل البيانات: " + ex.Message);
                }
            }

        }

        private void btn_leave_requests_Click(object sender, EventArgs e)
        {
            // string connString = @"Server =.\" + t + "; Database = HOOSSS; User Id = sa; Password = 123;";
            string connString = @"Server =.\zied; Database = HOOSSS; User Id = sa; Password = 123;";

            using (SqlConnection con = new SqlConnection(connString))
            {
                try
                {
                    con.Open();
                    string query = "SELECT * FROM المستخدمون";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;

                }
                catch (Exception ex)
                {
                    MessageBox.Show("خطأ في تحميل البيانات: " + ex.Message);
                }
            }

        }

        private void btn_appointments_Click(object sender, EventArgs e)
        {
            // string connString = @"Server =.\" + t + "; Database = HOOSSS; User Id = sa; Password = 123;";
            string connString = @"Server =.\zied; Database = HOOSSS; User Id = sa; Password = 123;";

            using (SqlConnection con = new SqlConnection(connString))
            {
                try
                {
                    con.Open();
                    string query = "SELECT * FROM المستخدمون";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;

                }
                catch (Exception ex)
                {
                    MessageBox.Show("خطأ في تحميل البيانات: " + ex.Message);
                }
            }

        }

        private void btn_view_2_Click(object sender, EventArgs e)
        {
            // string connString = @"Server =.\" + t + "; Database = HOOSSS; User Id = sa; Password = 123;";
            string connString = @"Server =.\zied; Database = HOOSSS; User Id = sa; Password = 123;";

            using (SqlConnection con = new SqlConnection(connString))
            {
                try
                {
                    con.Open();
                    string query = "SELECT * FROM المستخدمون";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;

                    //if (dataGridView1.Columns.Count > 0)
                    //{
                    //    dataGridView1.Columns["ID"].Visible = false;
                    //    dataGridView1.Columns["Name"].HeaderText = "الاسم";
                    //    dataGridView1.Columns["Phone"].HeaderText = "رقم الهاتف";
                    //}
                }
                catch (Exception ex)
                {
                    MessageBox.Show("خطأ في تحميل البيانات: " + ex.Message);
                }
            }

        }
    }
}
