namespace IPI201_FIN
{
    partial class عيادات
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.timer_clinic_animation = new System.Windows.Forms.Timer(this.components);
            this.goldLine = new System.Windows.Forms.Panel();
            this.lbl_clinic_doctor_spec = new System.Windows.Forms.Label();
            this.lbl_clinic_doctor_name = new System.Windows.Forms.Label();
            this.lbl_clinic_doctor_icon = new System.Windows.Forms.Label();
            this.sep2 = new System.Windows.Forms.Panel();
            this.lbl_clinic_day = new System.Windows.Forms.Label();
            this.lbl_clinic_date = new System.Windows.Forms.Label();
            this.lbl_clinic_date_icon = new System.Windows.Forms.Label();
            this.sep1 = new System.Windows.Forms.Panel();
            this.lbl_clinic_page_subtitle = new System.Windows.Forms.Label();
            this.lbl_clinic_page_title = new System.Windows.Forms.Label();
            this.lbl_clinic_subtitle = new System.Windows.Forms.Label();
            this.lbl_clinic_title = new System.Windows.Forms.Label();
            this.lbl_clinic_logo_icon = new System.Windows.Forms.Label();
            this.pnl_clinic_header = new System.Windows.Forms.Panel();
            this.lbl_clinic_caduceus = new System.Windows.Forms.Label();
            this.btn_clinic_view_list = new System.Windows.Forms.Button();
            this.btn_clinic_delete = new System.Windows.Forms.Button();
            this.btn_clinic_edit = new System.Windows.Forms.Button();
            this.btn_clinic_add = new System.Windows.Forms.Button();
            this.lbl_clinic_sidebar_title = new System.Windows.Forms.Label();
            this.lbl_clinic_sidebar_icon = new System.Windows.Forms.Label();
            this.pnl_clinic_sidebar = new System.Windows.Forms.Panel();
            this.pnl_clinic_records = new System.Windows.Forms.Panel();
            this.topLine2 = new System.Windows.Forms.Panel();
            this.lbl_clinic_records_icon = new System.Windows.Forms.Label();
            this.lbl_clinic_records_title = new System.Windows.Forms.Label();
            this.lbl_clinic_no_data_icon = new System.Windows.Forms.Label();
            this.lbl_clinic_no_data = new System.Windows.Forms.Label();
            this.pnl_clinic_patient_info = new System.Windows.Forms.Panel();
            this.topLine = new System.Windows.Forms.Panel();
            this.lbl_clinic_patient_info_icon = new System.Windows.Forms.Label();
            this.lbl_clinic_patient_info_title = new System.Windows.Forms.Label();
            this.lbl_clinic_patient_name_lbl = new System.Windows.Forms.Label();
            this.txt_clinic_patient_name = new System.Windows.Forms.TextBox();
            this.lbl_clinic_patient_visit_lbl = new System.Windows.Forms.Label();
            this.dtp_clinic_visit_date = new System.Windows.Forms.DateTimePicker();
            this.lbl_clinic_patient_age_lbl = new System.Windows.Forms.Label();
            this.txt_clinic_patient_age = new System.Windows.Forms.TextBox();
            this.lbl_clinic_patient_gender_lbl = new System.Windows.Forms.Label();
            this.cmb_clinic_patient_gender = new System.Windows.Forms.ComboBox();
            this.lbl_clinic_diagnosis_lbl = new System.Windows.Forms.Label();
            this.txt_clinic_diagnosis = new System.Windows.Forms.TextBox();
            this.pnl_clinic_content = new System.Windows.Forms.Panel();
            this.pnl_clinic_header.SuspendLayout();
            this.pnl_clinic_sidebar.SuspendLayout();
            this.pnl_clinic_records.SuspendLayout();
            this.pnl_clinic_patient_info.SuspendLayout();
            this.pnl_clinic_content.SuspendLayout();
            this.SuspendLayout();
            // 
            // timer_clinic_animation
            // 
            this.timer_clinic_animation.Interval = 50;
            // 
            // goldLine
            // 
            this.goldLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(175)))), ((int)(((byte)(55)))));
            this.goldLine.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.goldLine.Location = new System.Drawing.Point(0, 127);
            this.goldLine.Name = "goldLine";
            this.goldLine.Size = new System.Drawing.Size(778, 2);
            this.goldLine.TabIndex = 14;
            // 
            // lbl_clinic_doctor_spec
            // 
            this.lbl_clinic_doctor_spec.AutoSize = true;
            this.lbl_clinic_doctor_spec.BackColor = System.Drawing.Color.Transparent;
            this.lbl_clinic_doctor_spec.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lbl_clinic_doctor_spec.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(160)))), ((int)(((byte)(180)))));
            this.lbl_clinic_doctor_spec.Location = new System.Drawing.Point(671, 65);
            this.lbl_clinic_doctor_spec.Name = "lbl_clinic_doctor_spec";
            this.lbl_clinic_doctor_spec.Size = new System.Drawing.Size(52, 13);
            this.lbl_clinic_doctor_spec.TabIndex = 13;
            this.lbl_clinic_doctor_spec.Text = "طبيب عام";
            // 
            // lbl_clinic_doctor_name
            // 
            this.lbl_clinic_doctor_name.AutoSize = true;
            this.lbl_clinic_doctor_name.BackColor = System.Drawing.Color.Transparent;
            this.lbl_clinic_doctor_name.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lbl_clinic_doctor_name.ForeColor = System.Drawing.Color.White;
            this.lbl_clinic_doctor_name.Location = new System.Drawing.Point(668, 33);
            this.lbl_clinic_doctor_name.Name = "lbl_clinic_doctor_name";
            this.lbl_clinic_doctor_name.Size = new System.Drawing.Size(94, 20);
            this.lbl_clinic_doctor_name.TabIndex = 12;
            this.lbl_clinic_doctor_name.Text = "د. أحمد محمد";
            // 
            // lbl_clinic_doctor_icon
            // 
            this.lbl_clinic_doctor_icon.BackColor = System.Drawing.Color.Transparent;
            this.lbl_clinic_doctor_icon.Font = new System.Drawing.Font("Segoe UI", 20F);
            this.lbl_clinic_doctor_icon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(175)))), ((int)(((byte)(55)))));
            this.lbl_clinic_doctor_icon.Location = new System.Drawing.Point(618, 35);
            this.lbl_clinic_doctor_icon.Name = "lbl_clinic_doctor_icon";
            this.lbl_clinic_doctor_icon.Size = new System.Drawing.Size(45, 45);
            this.lbl_clinic_doctor_icon.TabIndex = 11;
            this.lbl_clinic_doctor_icon.Text = "👤";
            this.lbl_clinic_doctor_icon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // sep2
            // 
            this.sep2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(60)))), ((int)(((byte)(80)))));
            this.sep2.Location = new System.Drawing.Point(593, 28);
            this.sep2.Name = "sep2";
            this.sep2.Size = new System.Drawing.Size(1, 60);
            this.sep2.TabIndex = 10;
            // 
            // lbl_clinic_day
            // 
            this.lbl_clinic_day.AutoSize = true;
            this.lbl_clinic_day.BackColor = System.Drawing.Color.Transparent;
            this.lbl_clinic_day.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lbl_clinic_day.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(160)))), ((int)(((byte)(180)))));
            this.lbl_clinic_day.Location = new System.Drawing.Point(476, 65);
            this.lbl_clinic_day.Name = "lbl_clinic_day";
            this.lbl_clinic_day.Size = new System.Drawing.Size(37, 13);
            this.lbl_clinic_day.TabIndex = 9;
            this.lbl_clinic_day.Text = "السبت";
            // 
            // lbl_clinic_date
            // 
            this.lbl_clinic_date.AutoSize = true;
            this.lbl_clinic_date.BackColor = System.Drawing.Color.Transparent;
            this.lbl_clinic_date.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lbl_clinic_date.ForeColor = System.Drawing.Color.White;
            this.lbl_clinic_date.Location = new System.Drawing.Point(473, 33);
            this.lbl_clinic_date.Name = "lbl_clinic_date";
            this.lbl_clinic_date.Size = new System.Drawing.Size(93, 20);
            this.lbl_clinic_date.TabIndex = 8;
            this.lbl_clinic_date.Text = "2025-09-27";
            // 
            // lbl_clinic_date_icon
            // 
            this.lbl_clinic_date_icon.BackColor = System.Drawing.Color.Transparent;
            this.lbl_clinic_date_icon.Font = new System.Drawing.Font("Segoe UI", 18F);
            this.lbl_clinic_date_icon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(200)))), ((int)(((byte)(230)))));
            this.lbl_clinic_date_icon.Location = new System.Drawing.Point(428, 35);
            this.lbl_clinic_date_icon.Name = "lbl_clinic_date_icon";
            this.lbl_clinic_date_icon.Size = new System.Drawing.Size(40, 40);
            this.lbl_clinic_date_icon.TabIndex = 7;
            this.lbl_clinic_date_icon.Text = "📅";
            this.lbl_clinic_date_icon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // sep1
            // 
            this.sep1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(60)))), ((int)(((byte)(80)))));
            this.sep1.Location = new System.Drawing.Point(403, 28);
            this.sep1.Name = "sep1";
            this.sep1.Size = new System.Drawing.Size(1, 60);
            this.sep1.TabIndex = 6;
            // 
            // lbl_clinic_page_subtitle
            // 
            this.lbl_clinic_page_subtitle.AutoSize = true;
            this.lbl_clinic_page_subtitle.BackColor = System.Drawing.Color.Transparent;
            this.lbl_clinic_page_subtitle.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lbl_clinic_page_subtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(160)))), ((int)(((byte)(180)))));
            this.lbl_clinic_page_subtitle.Location = new System.Drawing.Point(263, 67);
            this.lbl_clinic_page_subtitle.Name = "lbl_clinic_page_subtitle";
            this.lbl_clinic_page_subtitle.Size = new System.Drawing.Size(112, 13);
            this.lbl_clinic_page_subtitle.TabIndex = 5;
            this.lbl_clinic_page_subtitle.Text = "Doctor Consultation";
            // 
            // lbl_clinic_page_title
            // 
            this.lbl_clinic_page_title.AutoSize = true;
            this.lbl_clinic_page_title.BackColor = System.Drawing.Color.Transparent;
            this.lbl_clinic_page_title.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lbl_clinic_page_title.ForeColor = System.Drawing.Color.White;
            this.lbl_clinic_page_title.Location = new System.Drawing.Point(260, 33);
            this.lbl_clinic_page_title.Name = "lbl_clinic_page_title";
            this.lbl_clinic_page_title.Size = new System.Drawing.Size(114, 25);
            this.lbl_clinic_page_title.TabIndex = 4;
            this.lbl_clinic_page_title.Text = "عيادة الدكتور";
            // 
            // lbl_clinic_subtitle
            // 
            this.lbl_clinic_subtitle.AutoSize = true;
            this.lbl_clinic_subtitle.BackColor = System.Drawing.Color.Transparent;
            this.lbl_clinic_subtitle.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lbl_clinic_subtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(160)))), ((int)(((byte)(180)))));
            this.lbl_clinic_subtitle.Location = new System.Drawing.Point(115, 70);
            this.lbl_clinic_subtitle.Name = "lbl_clinic_subtitle";
            this.lbl_clinic_subtitle.Size = new System.Drawing.Size(130, 13);
            this.lbl_clinic_subtitle.TabIndex = 2;
            this.lbl_clinic_subtitle.Text = "Medical Clinics Complex";
            // 
            // lbl_clinic_title
            // 
            this.lbl_clinic_title.AutoSize = true;
            this.lbl_clinic_title.BackColor = System.Drawing.Color.Transparent;
            this.lbl_clinic_title.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lbl_clinic_title.ForeColor = System.Drawing.Color.White;
            this.lbl_clinic_title.Location = new System.Drawing.Point(112, 33);
            this.lbl_clinic_title.Name = "lbl_clinic_title";
            this.lbl_clinic_title.Size = new System.Drawing.Size(104, 37);
            this.lbl_clinic_title.TabIndex = 1;
            this.lbl_clinic_title.Text = "CLINIC";
            // 
            // lbl_clinic_logo_icon
            // 
            this.lbl_clinic_logo_icon.BackColor = System.Drawing.Color.Transparent;
            this.lbl_clinic_logo_icon.Font = new System.Drawing.Font("Segoe UI", 32F);
            this.lbl_clinic_logo_icon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(175)))), ((int)(((byte)(55)))));
            this.lbl_clinic_logo_icon.Location = new System.Drawing.Point(36, 28);
            this.lbl_clinic_logo_icon.Name = "lbl_clinic_logo_icon";
            this.lbl_clinic_logo_icon.Size = new System.Drawing.Size(70, 60);
            this.lbl_clinic_logo_icon.TabIndex = 0;
            this.lbl_clinic_logo_icon.Text = "⚕";
            this.lbl_clinic_logo_icon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnl_clinic_header
            // 
            this.pnl_clinic_header.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(18)))), ((int)(((byte)(28)))));
            this.pnl_clinic_header.Controls.Add(this.lbl_clinic_logo_icon);
            this.pnl_clinic_header.Controls.Add(this.lbl_clinic_title);
            this.pnl_clinic_header.Controls.Add(this.lbl_clinic_subtitle);
            this.pnl_clinic_header.Controls.Add(this.lbl_clinic_page_title);
            this.pnl_clinic_header.Controls.Add(this.lbl_clinic_page_subtitle);
            this.pnl_clinic_header.Controls.Add(this.sep1);
            this.pnl_clinic_header.Controls.Add(this.lbl_clinic_date_icon);
            this.pnl_clinic_header.Controls.Add(this.lbl_clinic_date);
            this.pnl_clinic_header.Controls.Add(this.lbl_clinic_day);
            this.pnl_clinic_header.Controls.Add(this.sep2);
            this.pnl_clinic_header.Controls.Add(this.lbl_clinic_doctor_icon);
            this.pnl_clinic_header.Controls.Add(this.lbl_clinic_doctor_name);
            this.pnl_clinic_header.Controls.Add(this.lbl_clinic_doctor_spec);
            this.pnl_clinic_header.Controls.Add(this.goldLine);
            this.pnl_clinic_header.Location = new System.Drawing.Point(9, 0);
            this.pnl_clinic_header.Name = "pnl_clinic_header";
            this.pnl_clinic_header.Size = new System.Drawing.Size(778, 129);
            this.pnl_clinic_header.TabIndex = 0;
            this.pnl_clinic_header.Paint += new System.Windows.Forms.PaintEventHandler(this.pnl_clinic_header_Paint_1);
            // 
            // lbl_clinic_caduceus
            // 
            this.lbl_clinic_caduceus.BackColor = System.Drawing.Color.Transparent;
            this.lbl_clinic_caduceus.Font = new System.Drawing.Font("Segoe UI", 70F);
            this.lbl_clinic_caduceus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(212)))), ((int)(((byte)(175)))), ((int)(((byte)(55)))));
            this.lbl_clinic_caduceus.Location = new System.Drawing.Point(55, 353);
            this.lbl_clinic_caduceus.Name = "lbl_clinic_caduceus";
            this.lbl_clinic_caduceus.Size = new System.Drawing.Size(155, 162);
            this.lbl_clinic_caduceus.TabIndex = 6;
            this.lbl_clinic_caduceus.Text = "⚕";
            this.lbl_clinic_caduceus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_clinic_view_list
            // 
            this.btn_clinic_view_list.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(30)))), ((int)(((byte)(45)))));
            this.btn_clinic_view_list.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_clinic_view_list.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(200)))), ((int)(((byte)(230)))));
            this.btn_clinic_view_list.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_clinic_view_list.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btn_clinic_view_list.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(200)))), ((int)(((byte)(230)))));
            this.btn_clinic_view_list.Location = new System.Drawing.Point(55, 290);
            this.btn_clinic_view_list.Name = "btn_clinic_view_list";
            this.btn_clinic_view_list.Padding = new System.Windows.Forms.Padding(0, 0, 15, 0);
            this.btn_clinic_view_list.Size = new System.Drawing.Size(155, 60);
            this.btn_clinic_view_list.TabIndex = 5;
            this.btn_clinic_view_list.Text = "🔍   عرض قائمة";
            this.btn_clinic_view_list.UseVisualStyleBackColor = false;
            // 
            // btn_clinic_delete
            // 
            this.btn_clinic_delete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(30)))), ((int)(((byte)(45)))));
            this.btn_clinic_delete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_clinic_delete.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(200)))), ((int)(((byte)(230)))));
            this.btn_clinic_delete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_clinic_delete.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btn_clinic_delete.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(200)))), ((int)(((byte)(230)))));
            this.btn_clinic_delete.Location = new System.Drawing.Point(55, 220);
            this.btn_clinic_delete.Name = "btn_clinic_delete";
            this.btn_clinic_delete.Padding = new System.Windows.Forms.Padding(0, 0, 15, 0);
            this.btn_clinic_delete.Size = new System.Drawing.Size(155, 60);
            this.btn_clinic_delete.TabIndex = 4;
            this.btn_clinic_delete.Text = "🗑   حذف";
            this.btn_clinic_delete.UseVisualStyleBackColor = false;
            // 
            // btn_clinic_edit
            // 
            this.btn_clinic_edit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(30)))), ((int)(((byte)(45)))));
            this.btn_clinic_edit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_clinic_edit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(200)))), ((int)(((byte)(230)))));
            this.btn_clinic_edit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_clinic_edit.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btn_clinic_edit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(200)))), ((int)(((byte)(230)))));
            this.btn_clinic_edit.Location = new System.Drawing.Point(55, 150);
            this.btn_clinic_edit.Name = "btn_clinic_edit";
            this.btn_clinic_edit.Padding = new System.Windows.Forms.Padding(0, 0, 15, 0);
            this.btn_clinic_edit.Size = new System.Drawing.Size(155, 60);
            this.btn_clinic_edit.TabIndex = 3;
            this.btn_clinic_edit.Text = "🔄   تعديل";
            this.btn_clinic_edit.UseVisualStyleBackColor = false;
            // 
            // btn_clinic_add
            // 
            this.btn_clinic_add.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(175)))), ((int)(((byte)(55)))));
            this.btn_clinic_add.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_clinic_add.FlatAppearance.BorderSize = 0;
            this.btn_clinic_add.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_clinic_add.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btn_clinic_add.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(20)))), ((int)(((byte)(0)))));
            this.btn_clinic_add.Location = new System.Drawing.Point(55, 84);
            this.btn_clinic_add.Name = "btn_clinic_add";
            this.btn_clinic_add.Padding = new System.Windows.Forms.Padding(0, 0, 15, 0);
            this.btn_clinic_add.Size = new System.Drawing.Size(155, 60);
            this.btn_clinic_add.TabIndex = 2;
            this.btn_clinic_add.Text = "👤   إضافة";
            this.btn_clinic_add.UseVisualStyleBackColor = false;
            this.btn_clinic_add.Click += new System.EventHandler(this.btn_clinic_add_Click);
            // 
            // lbl_clinic_sidebar_title
            // 
            this.lbl_clinic_sidebar_title.AutoSize = true;
            this.lbl_clinic_sidebar_title.BackColor = System.Drawing.Color.Transparent;
            this.lbl_clinic_sidebar_title.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lbl_clinic_sidebar_title.ForeColor = System.Drawing.Color.White;
            this.lbl_clinic_sidebar_title.Location = new System.Drawing.Point(75, 22);
            this.lbl_clinic_sidebar_title.Name = "lbl_clinic_sidebar_title";
            this.lbl_clinic_sidebar_title.Size = new System.Drawing.Size(80, 25);
            this.lbl_clinic_sidebar_title.TabIndex = 1;
            this.lbl_clinic_sidebar_title.Text = "الإجراءات";
            // 
            // lbl_clinic_sidebar_icon
            // 
            this.lbl_clinic_sidebar_icon.BackColor = System.Drawing.Color.Transparent;
            this.lbl_clinic_sidebar_icon.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.lbl_clinic_sidebar_icon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(200)))), ((int)(((byte)(230)))));
            this.lbl_clinic_sidebar_icon.Location = new System.Drawing.Point(175, 20);
            this.lbl_clinic_sidebar_icon.Name = "lbl_clinic_sidebar_icon";
            this.lbl_clinic_sidebar_icon.Size = new System.Drawing.Size(40, 35);
            this.lbl_clinic_sidebar_icon.TabIndex = 0;
            this.lbl_clinic_sidebar_icon.Text = "▦";
            this.lbl_clinic_sidebar_icon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnl_clinic_sidebar
            // 
            this.pnl_clinic_sidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(18)))), ((int)(((byte)(28)))));
            this.pnl_clinic_sidebar.Controls.Add(this.lbl_clinic_sidebar_icon);
            this.pnl_clinic_sidebar.Controls.Add(this.lbl_clinic_sidebar_title);
            this.pnl_clinic_sidebar.Controls.Add(this.btn_clinic_add);
            this.pnl_clinic_sidebar.Controls.Add(this.btn_clinic_edit);
            this.pnl_clinic_sidebar.Controls.Add(this.btn_clinic_delete);
            this.pnl_clinic_sidebar.Controls.Add(this.btn_clinic_view_list);
            this.pnl_clinic_sidebar.Controls.Add(this.lbl_clinic_caduceus);
            this.pnl_clinic_sidebar.Location = new System.Drawing.Point(0, 0);
            this.pnl_clinic_sidebar.Name = "pnl_clinic_sidebar";
            this.pnl_clinic_sidebar.Size = new System.Drawing.Size(214, 630);
            this.pnl_clinic_sidebar.TabIndex = 1;
            // 
            // pnl_clinic_records
            // 
            this.pnl_clinic_records.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(22)))), ((int)(((byte)(34)))));
            this.pnl_clinic_records.Controls.Add(this.topLine2);
            this.pnl_clinic_records.Controls.Add(this.lbl_clinic_records_icon);
            this.pnl_clinic_records.Controls.Add(this.lbl_clinic_records_title);
            this.pnl_clinic_records.Controls.Add(this.lbl_clinic_no_data_icon);
            this.pnl_clinic_records.Controls.Add(this.lbl_clinic_no_data);
            this.pnl_clinic_records.Location = new System.Drawing.Point(9, 391);
            this.pnl_clinic_records.Name = "pnl_clinic_records";
            this.pnl_clinic_records.Size = new System.Drawing.Size(778, 239);
            this.pnl_clinic_records.TabIndex = 13;
            this.pnl_clinic_records.Paint += new System.Windows.Forms.PaintEventHandler(this.pnl_clinic_records_Paint);
            // 
            // topLine2
            // 
            this.topLine2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(200)))), ((int)(((byte)(230)))));
            this.topLine2.Dock = System.Windows.Forms.DockStyle.Top;
            this.topLine2.Location = new System.Drawing.Point(0, 0);
            this.topLine2.Name = "topLine2";
            this.topLine2.Size = new System.Drawing.Size(778, 2);
            this.topLine2.TabIndex = 0;
            // 
            // lbl_clinic_records_icon
            // 
            this.lbl_clinic_records_icon.BackColor = System.Drawing.Color.Transparent;
            this.lbl_clinic_records_icon.Font = new System.Drawing.Font("Segoe UI", 18F);
            this.lbl_clinic_records_icon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(200)))), ((int)(((byte)(230)))));
            this.lbl_clinic_records_icon.Location = new System.Drawing.Point(723, 20);
            this.lbl_clinic_records_icon.Name = "lbl_clinic_records_icon";
            this.lbl_clinic_records_icon.Size = new System.Drawing.Size(40, 35);
            this.lbl_clinic_records_icon.TabIndex = 1;
            this.lbl_clinic_records_icon.Text = "📋";
            this.lbl_clinic_records_icon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_clinic_records_title
            // 
            this.lbl_clinic_records_title.AutoSize = true;
            this.lbl_clinic_records_title.BackColor = System.Drawing.Color.Transparent;
            this.lbl_clinic_records_title.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lbl_clinic_records_title.ForeColor = System.Drawing.Color.White;
            this.lbl_clinic_records_title.Location = new System.Drawing.Point(566, 20);
            this.lbl_clinic_records_title.Name = "lbl_clinic_records_title";
            this.lbl_clinic_records_title.Size = new System.Drawing.Size(120, 25);
            this.lbl_clinic_records_title.TabIndex = 2;
            this.lbl_clinic_records_title.Text = "سجل المريض";
            // 
            // lbl_clinic_no_data_icon
            // 
            this.lbl_clinic_no_data_icon.BackColor = System.Drawing.Color.Transparent;
            this.lbl_clinic_no_data_icon.Font = new System.Drawing.Font("Segoe UI", 40F);
            this.lbl_clinic_no_data_icon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(90)))), ((int)(((byte)(120)))));
            this.lbl_clinic_no_data_icon.Location = new System.Drawing.Point(361, 44);
            this.lbl_clinic_no_data_icon.Name = "lbl_clinic_no_data_icon";
            this.lbl_clinic_no_data_icon.Size = new System.Drawing.Size(80, 80);
            this.lbl_clinic_no_data_icon.TabIndex = 15;
            this.lbl_clinic_no_data_icon.Text = "🔍";
            this.lbl_clinic_no_data_icon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_clinic_no_data
            // 
            this.lbl_clinic_no_data.AutoSize = true;
            this.lbl_clinic_no_data.BackColor = System.Drawing.Color.Transparent;
            this.lbl_clinic_no_data.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lbl_clinic_no_data.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(140)))), ((int)(((byte)(180)))));
            this.lbl_clinic_no_data.Location = new System.Drawing.Point(320, 136);
            this.lbl_clinic_no_data.Name = "lbl_clinic_no_data";
            this.lbl_clinic_no_data.Size = new System.Drawing.Size(147, 21);
            this.lbl_clinic_no_data.TabIndex = 16;
            this.lbl_clinic_no_data.Text = "لا توجد بيانات لعرضها";
            // 
            // pnl_clinic_patient_info
            // 
            this.pnl_clinic_patient_info.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(22)))), ((int)(((byte)(34)))));
            this.pnl_clinic_patient_info.Controls.Add(this.topLine);
            this.pnl_clinic_patient_info.Controls.Add(this.lbl_clinic_patient_info_icon);
            this.pnl_clinic_patient_info.Controls.Add(this.lbl_clinic_patient_info_title);
            this.pnl_clinic_patient_info.Controls.Add(this.lbl_clinic_patient_name_lbl);
            this.pnl_clinic_patient_info.Controls.Add(this.txt_clinic_patient_name);
            this.pnl_clinic_patient_info.Controls.Add(this.lbl_clinic_patient_visit_lbl);
            this.pnl_clinic_patient_info.Controls.Add(this.dtp_clinic_visit_date);
            this.pnl_clinic_patient_info.Controls.Add(this.lbl_clinic_patient_age_lbl);
            this.pnl_clinic_patient_info.Controls.Add(this.txt_clinic_patient_age);
            this.pnl_clinic_patient_info.Controls.Add(this.lbl_clinic_patient_gender_lbl);
            this.pnl_clinic_patient_info.Controls.Add(this.cmb_clinic_patient_gender);
            this.pnl_clinic_patient_info.Controls.Add(this.lbl_clinic_diagnosis_lbl);
            this.pnl_clinic_patient_info.Controls.Add(this.txt_clinic_diagnosis);
            this.pnl_clinic_patient_info.Location = new System.Drawing.Point(9, 135);
            this.pnl_clinic_patient_info.Name = "pnl_clinic_patient_info";
            this.pnl_clinic_patient_info.Size = new System.Drawing.Size(778, 250);
            this.pnl_clinic_patient_info.TabIndex = 7;
            // 
            // topLine
            // 
            this.topLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(200)))), ((int)(((byte)(230)))));
            this.topLine.Dock = System.Windows.Forms.DockStyle.Top;
            this.topLine.Location = new System.Drawing.Point(0, 0);
            this.topLine.Name = "topLine";
            this.topLine.Size = new System.Drawing.Size(778, 2);
            this.topLine.TabIndex = 0;
            // 
            // lbl_clinic_patient_info_icon
            // 
            this.lbl_clinic_patient_info_icon.BackColor = System.Drawing.Color.Transparent;
            this.lbl_clinic_patient_info_icon.Font = new System.Drawing.Font("Segoe UI", 18F);
            this.lbl_clinic_patient_info_icon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(200)))), ((int)(((byte)(230)))));
            this.lbl_clinic_patient_info_icon.Location = new System.Drawing.Point(771, 22);
            this.lbl_clinic_patient_info_icon.Name = "lbl_clinic_patient_info_icon";
            this.lbl_clinic_patient_info_icon.Size = new System.Drawing.Size(40, 35);
            this.lbl_clinic_patient_info_icon.TabIndex = 1;
            this.lbl_clinic_patient_info_icon.Text = "👤";
            this.lbl_clinic_patient_info_icon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_clinic_patient_info_title
            // 
            this.lbl_clinic_patient_info_title.AutoSize = true;
            this.lbl_clinic_patient_info_title.BackColor = System.Drawing.Color.Transparent;
            this.lbl_clinic_patient_info_title.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lbl_clinic_patient_info_title.ForeColor = System.Drawing.Color.White;
            this.lbl_clinic_patient_info_title.Location = new System.Drawing.Point(606, 22);
            this.lbl_clinic_patient_info_title.Name = "lbl_clinic_patient_info_title";
            this.lbl_clinic_patient_info_title.Size = new System.Drawing.Size(125, 25);
            this.lbl_clinic_patient_info_title.TabIndex = 2;
            this.lbl_clinic_patient_info_title.Text = "بيانات المريض";
            // 
            // lbl_clinic_patient_name_lbl
            // 
            this.lbl_clinic_patient_name_lbl.AutoSize = true;
            this.lbl_clinic_patient_name_lbl.BackColor = System.Drawing.Color.Transparent;
            this.lbl_clinic_patient_name_lbl.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_clinic_patient_name_lbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(200)))), ((int)(((byte)(230)))));
            this.lbl_clinic_patient_name_lbl.Location = new System.Drawing.Point(691, 75);
            this.lbl_clinic_patient_name_lbl.Name = "lbl_clinic_patient_name_lbl";
            this.lbl_clinic_patient_name_lbl.Size = new System.Drawing.Size(85, 19);
            this.lbl_clinic_patient_name_lbl.TabIndex = 3;
            this.lbl_clinic_patient_name_lbl.Text = "اسم المريض";
            // 
            // txt_clinic_patient_name
            // 
            this.txt_clinic_patient_name.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(30)))), ((int)(((byte)(45)))));
            this.txt_clinic_patient_name.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_clinic_patient_name.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txt_clinic_patient_name.ForeColor = System.Drawing.Color.White;
            this.txt_clinic_patient_name.Location = new System.Drawing.Point(361, 70);
            this.txt_clinic_patient_name.Name = "txt_clinic_patient_name";
            this.txt_clinic_patient_name.Size = new System.Drawing.Size(320, 27);
            this.txt_clinic_patient_name.TabIndex = 8;
            this.txt_clinic_patient_name.Text = "أدخل اسم المريض ...";
            this.txt_clinic_patient_name.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lbl_clinic_patient_visit_lbl
            // 
            this.lbl_clinic_patient_visit_lbl.AutoSize = true;
            this.lbl_clinic_patient_visit_lbl.BackColor = System.Drawing.Color.Transparent;
            this.lbl_clinic_patient_visit_lbl.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_clinic_patient_visit_lbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(200)))), ((int)(((byte)(230)))));
            this.lbl_clinic_patient_visit_lbl.Location = new System.Drawing.Point(691, 125);
            this.lbl_clinic_patient_visit_lbl.Name = "lbl_clinic_patient_visit_lbl";
            this.lbl_clinic_patient_visit_lbl.Size = new System.Drawing.Size(91, 19);
            this.lbl_clinic_patient_visit_lbl.TabIndex = 9;
            this.lbl_clinic_patient_visit_lbl.Text = "تاريخ المراجعة";
            // 
            // dtp_clinic_visit_date
            // 
            this.dtp_clinic_visit_date.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.dtp_clinic_visit_date.Location = new System.Drawing.Point(361, 120);
            this.dtp_clinic_visit_date.Name = "dtp_clinic_visit_date";
            this.dtp_clinic_visit_date.Size = new System.Drawing.Size(320, 27);
            this.dtp_clinic_visit_date.TabIndex = 9;
            // 
            // lbl_clinic_patient_age_lbl
            // 
            this.lbl_clinic_patient_age_lbl.AutoSize = true;
            this.lbl_clinic_patient_age_lbl.BackColor = System.Drawing.Color.Transparent;
            this.lbl_clinic_patient_age_lbl.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_clinic_patient_age_lbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(200)))), ((int)(((byte)(230)))));
            this.lbl_clinic_patient_age_lbl.Location = new System.Drawing.Point(281, 75);
            this.lbl_clinic_patient_age_lbl.Name = "lbl_clinic_patient_age_lbl";
            this.lbl_clinic_patient_age_lbl.Size = new System.Drawing.Size(40, 19);
            this.lbl_clinic_patient_age_lbl.TabIndex = 10;
            this.lbl_clinic_patient_age_lbl.Text = "العمر";
            // 
            // txt_clinic_patient_age
            // 
            this.txt_clinic_patient_age.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(30)))), ((int)(((byte)(45)))));
            this.txt_clinic_patient_age.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_clinic_patient_age.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txt_clinic_patient_age.ForeColor = System.Drawing.Color.White;
            this.txt_clinic_patient_age.Location = new System.Drawing.Point(52, 75);
            this.txt_clinic_patient_age.Name = "txt_clinic_patient_age";
            this.txt_clinic_patient_age.Size = new System.Drawing.Size(223, 27);
            this.txt_clinic_patient_age.TabIndex = 10;
            this.txt_clinic_patient_age.Text = "أدخل العمر...";
            this.txt_clinic_patient_age.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lbl_clinic_patient_gender_lbl
            // 
            this.lbl_clinic_patient_gender_lbl.AutoSize = true;
            this.lbl_clinic_patient_gender_lbl.BackColor = System.Drawing.Color.Transparent;
            this.lbl_clinic_patient_gender_lbl.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_clinic_patient_gender_lbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(200)))), ((int)(((byte)(230)))));
            this.lbl_clinic_patient_gender_lbl.Location = new System.Drawing.Point(281, 125);
            this.lbl_clinic_patient_gender_lbl.Name = "lbl_clinic_patient_gender_lbl";
            this.lbl_clinic_patient_gender_lbl.Size = new System.Drawing.Size(47, 19);
            this.lbl_clinic_patient_gender_lbl.TabIndex = 11;
            this.lbl_clinic_patient_gender_lbl.Text = "الجنس";
            // 
            // cmb_clinic_patient_gender
            // 
            this.cmb_clinic_patient_gender.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(30)))), ((int)(((byte)(45)))));
            this.cmb_clinic_patient_gender.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmb_clinic_patient_gender.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cmb_clinic_patient_gender.ForeColor = System.Drawing.Color.White;
            this.cmb_clinic_patient_gender.FormattingEnabled = true;
            this.cmb_clinic_patient_gender.Items.AddRange(new object[] {
            "ذكر",
            "أنثى"});
            this.cmb_clinic_patient_gender.Location = new System.Drawing.Point(81, 120);
            this.cmb_clinic_patient_gender.Name = "cmb_clinic_patient_gender";
            this.cmb_clinic_patient_gender.Size = new System.Drawing.Size(195, 28);
            this.cmb_clinic_patient_gender.TabIndex = 11;
            // 
            // lbl_clinic_diagnosis_lbl
            // 
            this.lbl_clinic_diagnosis_lbl.AutoSize = true;
            this.lbl_clinic_diagnosis_lbl.BackColor = System.Drawing.Color.Transparent;
            this.lbl_clinic_diagnosis_lbl.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_clinic_diagnosis_lbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(200)))), ((int)(((byte)(230)))));
            this.lbl_clinic_diagnosis_lbl.Location = new System.Drawing.Point(691, 175);
            this.lbl_clinic_diagnosis_lbl.Name = "lbl_clinic_diagnosis_lbl";
            this.lbl_clinic_diagnosis_lbl.Size = new System.Drawing.Size(67, 19);
            this.lbl_clinic_diagnosis_lbl.TabIndex = 12;
            this.lbl_clinic_diagnosis_lbl.Text = "التشخيص";
            // 
            // txt_clinic_diagnosis
            // 
            this.txt_clinic_diagnosis.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(30)))), ((int)(((byte)(45)))));
            this.txt_clinic_diagnosis.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_clinic_diagnosis.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txt_clinic_diagnosis.ForeColor = System.Drawing.Color.White;
            this.txt_clinic_diagnosis.Location = new System.Drawing.Point(81, 165);
            this.txt_clinic_diagnosis.Multiline = true;
            this.txt_clinic_diagnosis.Name = "txt_clinic_diagnosis";
            this.txt_clinic_diagnosis.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txt_clinic_diagnosis.Size = new System.Drawing.Size(600, 70);
            this.txt_clinic_diagnosis.TabIndex = 12;
            this.txt_clinic_diagnosis.Text = "أدخل التشخيص ...";
            this.txt_clinic_diagnosis.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // pnl_clinic_content
            // 
            this.pnl_clinic_content.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(12)))), ((int)(((byte)(20)))));
            this.pnl_clinic_content.Controls.Add(this.pnl_clinic_header);
            this.pnl_clinic_content.Controls.Add(this.pnl_clinic_patient_info);
            this.pnl_clinic_content.Controls.Add(this.pnl_clinic_records);
            this.pnl_clinic_content.Location = new System.Drawing.Point(0, 0);
            this.pnl_clinic_content.Name = "pnl_clinic_content";
            this.pnl_clinic_content.Size = new System.Drawing.Size(1003, 681);
            this.pnl_clinic_content.TabIndex = 6;
            this.pnl_clinic_content.Paint += new System.Windows.Forms.PaintEventHandler(this.pnl_clinic_content_Paint);
            // 
            // عيادات
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(12)))), ((int)(((byte)(20)))));
            this.ClientSize = new System.Drawing.Size(1005, 638);
            this.Controls.Add(this.pnl_clinic_sidebar);
            this.Controls.Add(this.pnl_clinic_content);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "عيادات";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "عيادة الدكتور";
            this.Load += new System.EventHandler(this.Form6_Load);
            this.pnl_clinic_header.ResumeLayout(false);
            this.pnl_clinic_header.PerformLayout();
            this.pnl_clinic_sidebar.ResumeLayout(false);
            this.pnl_clinic_sidebar.PerformLayout();
            this.pnl_clinic_records.ResumeLayout(false);
            this.pnl_clinic_records.PerformLayout();
            this.pnl_clinic_patient_info.ResumeLayout(false);
            this.pnl_clinic_patient_info.PerformLayout();
            this.pnl_clinic_content.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Timer timer_clinic_animation;
        private System.Windows.Forms.Panel goldLine;
        private System.Windows.Forms.Label lbl_clinic_doctor_spec;
        private System.Windows.Forms.Label lbl_clinic_doctor_name;
        private System.Windows.Forms.Label lbl_clinic_doctor_icon;
        private System.Windows.Forms.Panel sep2;
        private System.Windows.Forms.Label lbl_clinic_day;
        private System.Windows.Forms.Label lbl_clinic_date;
        private System.Windows.Forms.Label lbl_clinic_date_icon;
        private System.Windows.Forms.Panel sep1;
        private System.Windows.Forms.Label lbl_clinic_page_subtitle;
        private System.Windows.Forms.Label lbl_clinic_page_title;
        private System.Windows.Forms.Label lbl_clinic_subtitle;
        private System.Windows.Forms.Label lbl_clinic_title;
        private System.Windows.Forms.Label lbl_clinic_logo_icon;
        private System.Windows.Forms.Panel pnl_clinic_header;
        private System.Windows.Forms.Label lbl_clinic_caduceus;
        private System.Windows.Forms.Button btn_clinic_view_list;
        private System.Windows.Forms.Button btn_clinic_delete;
        private System.Windows.Forms.Button btn_clinic_edit;
        private System.Windows.Forms.Button btn_clinic_add;
        private System.Windows.Forms.Label lbl_clinic_sidebar_title;
        private System.Windows.Forms.Label lbl_clinic_sidebar_icon;
        private System.Windows.Forms.Panel pnl_clinic_sidebar;
        private System.Windows.Forms.Panel pnl_clinic_records;
        private System.Windows.Forms.Panel topLine2;
        private System.Windows.Forms.Label lbl_clinic_records_icon;
        private System.Windows.Forms.Label lbl_clinic_records_title;
        private System.Windows.Forms.Label lbl_clinic_no_data_icon;
        private System.Windows.Forms.Label lbl_clinic_no_data;
        private System.Windows.Forms.Panel pnl_clinic_patient_info;
        private System.Windows.Forms.Panel topLine;
        private System.Windows.Forms.Label lbl_clinic_patient_info_icon;
        private System.Windows.Forms.Label lbl_clinic_patient_info_title;
        private System.Windows.Forms.Label lbl_clinic_patient_name_lbl;
        private System.Windows.Forms.TextBox txt_clinic_patient_name;
        private System.Windows.Forms.Label lbl_clinic_patient_visit_lbl;
        private System.Windows.Forms.DateTimePicker dtp_clinic_visit_date;
        private System.Windows.Forms.Label lbl_clinic_patient_age_lbl;
        private System.Windows.Forms.TextBox txt_clinic_patient_age;
        private System.Windows.Forms.Label lbl_clinic_patient_gender_lbl;
        private System.Windows.Forms.ComboBox cmb_clinic_patient_gender;
        private System.Windows.Forms.Label lbl_clinic_diagnosis_lbl;
        private System.Windows.Forms.TextBox txt_clinic_diagnosis;
        private System.Windows.Forms.Panel pnl_clinic_content;
    }
}