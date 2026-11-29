using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

using System.Windows.Forms;

namespace IPI201_FIN
{
    public partial class اضافة_موظف : UserControl
    {
        string selectedUserId = "";

        public اضافة_موظف()
        {
            InitializeComponent();

        }

        void catt_data()
        {


        }

        private void اضافة_موظف_Load(object sender, EventArgs e)
        {
            string connString = @"Server =.\zied; Database = HOOSSS; User Id = sa; Password = 123;";

            //Form1 z=new Form1();
            //using (SqlConnection con = new SqlConnection(z.xcccc))
            using (SqlConnection con = new SqlConnection(connString))
            {
                try
                {
                    con.Open();
                    Create_Procedures vv = new Create_Procedures();
                    string query = "SELECT * FROM المستخدمون";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView_user.DataSource = dt;
                    

                }
                catch (Exception ex)
                {
                    MessageBox.Show("خطأ في تحميل البيانات: " + ex.Message);
                }
            }




        }

        private void add_Click(object sender, EventArgs e)
        {
            Insert add_uses = new Insert();
            if (add_uses .InsertUser (txt_naem.Text ,txt_ues.Text ,txt_passwerd .Text,txt_loieg.Text ,txt_number_phon.Text,txt_gmail.Text,txt_aeg.Text  ,txt_gender.Text ))
            {
                      MessageBox.Show("ADD Done");


            }
            else
            {
              MessageBox.Show("Error!!!", "You Can't ADD", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            //Ch_DD = new CheackData();
            //if (!Ch_DD.IsNameExist(name_stu.Text))
            //{
            //    m_add = new Insert();
            //    if (m_add.Insertstu(name_stu.Text, phone_stu.Text, Gender_guid))
            //    {
            //        MessageBox.Show("ADD Done");
            //        name_stu.Clear();
            //        phone_stu.Clear();

            //    }
            //    else
            //    {
            //        MessageBox.Show("Error!!!", "You Can't ADD", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    }
            //}
            //else
            //{
            //    MessageBox.Show("Error!!!", "The name Is exist !", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}

        }

        private void dataGridView_user_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {

                DataGridViewRow row = dataGridView_user.Rows[e.RowIndex];
                txt_naem.Text = row.Cells["الاسم_الكامل"].Value?.ToString();
                txt_ues.Text = row.Cells["اسم_الدخول"].Value?.ToString();
                txt_passwerd.Text = row.Cells["كلمة_المرور"].Value?.ToString();
                txt_aeg.Text = row.Cells["العمر"].Value?.ToString();
                txt_gender.Text = row.Cells["الجنس"].Value?.ToString();
                txt_gmail.Text = row.Cells["البريد_الإلكتروني"].Value?.ToString();
                txt_loieg.Text = row.Cells["الصلاحية"].Value?.ToString();
                txt_number_phon.Text = row.Cells["رقم_الجوال"].Value?.ToString();

                selectedUserId = row.Cells["رقم_المستخدم"].Value?.ToString();

            }
        }

        private void delete_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(selectedUserId))
            {
                MessageBox.Show("الرجاء اختيار مستخدم من الجدول أولاً!", "تنبيه",MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("هل أنت متأكد من حذف هذا المستخدم؟\nلا يمكن التراجع عن هذه العملية!","تأكيد الحذف", MessageBoxButtons.YesNo,MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    string connectionString = @"Server =.\zied; Database = HOOSSS; User Id = sa; Password = 123;";


                    //Form1 z=new Form1();
                    //using (SqlConnection con = new SqlConnection(z.xcccc))
                    string query = "DELETE FROM [المستخدمون] WHERE [رقم_المستخدم] = @Id";

                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@Id", selectedUserId);

                            con.Open();
                            int rows = cmd.ExecuteNonQuery();

                            if (rows > 0)
                            {
                                MessageBox.Show("تم حذف المستخدم بنجاح ✅", "نجاح",MessageBoxButtons.OK, MessageBoxIcon.Information);

                                // تفريغ الحقول بعد الحذف
                                //txtFullName.Clear();
                                //txtUserName.Clear();
                                //txtPassword.Clear();
                                //txtRole.Clear();
                                selectedUserId = "";

                            }
                            else
                            {
                                MessageBox.Show("لم يتم العثور على المستخدم!", "خطأ",
                                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("حدث خطأ أثناء الحذف: " + ex.Message, "خطأ",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
