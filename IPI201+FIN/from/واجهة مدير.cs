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
           // string connString = @"Server =.\" + t + "; Database = HOOSSS; User Id = sa; Password = 123;";
            string connString = @"Server =.\zied; Database = HOOSSS; User Id = sa; Password = 123;";

            using (SqlConnection con = new SqlConnection(connString))
            {
                try
                {
                    con.Open();
                    Create_Procedures vv = new Create_Procedures();


                       string PR_GetAllUsers = @"
            
                    SELECT رقم_المستخدم, الاسم_الكامل, اسم_الدخول, الصلاحية, 
                           رقم_الجوال, البريد_الإلكتروني, العمر, الجنس, هل_نشط 
                    FROM المستخدمون')
          ";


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
