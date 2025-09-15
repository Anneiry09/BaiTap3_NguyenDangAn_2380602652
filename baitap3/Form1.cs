using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace baitap3
{
    public partial class lblThongtin : Form
    {
        public lblThongtin()
        {
            InitializeComponent();
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            //xuat thong thong tin nguoi dung nhap vao  
            //string gt;
            //if (radioNam.Checked)
            //    gt = "Nam";
            //else
            //    gt = "Nữ";
            //string st = "";
            //if (BoxThethao.Checked)
            //    st += BoxThethao.Text + " ";
            //if (BoxPhimanh.Checked)
            //    st += BoxPhimanh.Text + " ";
            //if (BoxDulich.Checked)
            //    st += BoxDulich.Text + " ";
            ////ten message box
            //MessageBox.Show("Họ Tên: " + txtHoTen.Text + "\n" + "Ngày Sinh: " + dateTimePicker1.Value.ToShortDateString() + "\n" + "Giới Tính: " + gt + "\n" + "Sở Thích: " + st);

        }

        private void groupThongTin_Enter(object sender, EventArgs e)
        {
            //xuat thong thong tin nguoi dung nhap vao  
            string gt;
            if (radioNam.Checked)
                gt = "Nam";
            else
                gt = "Nữ";
            string st = "";
            if (BoxThethao.Checked)
                st += BoxThethao.Text + " ";
            if (BoxPhimanh.Checked)
                st += BoxPhimanh.Text + " ";
            if (BoxDulich.Checked)
                st += BoxDulich.Text + " ";
            //ten message box

            MessageBox.Show(this, "Họ Tên: " + txtHoTen.Text + "\n" + "Ngày Sinh: " + dateTimePicker1.Value.ToShortDateString() + "\n" + "Giới Tính: " + gt + "\n" + "Sở Thích: " + st, "Thông tin cá nhân",
                 MessageBoxButtons.OK, MessageBoxIcon.Information);
            //MessageBox.Show("Họ Tên: " + txtHoTen.Text + "\n" + "Ngày Sinh: " + dateTimePicker1.Value.ToShortDateString() + "\n" + "Giới Tính: " + gt + "\n" + "Sở Thích: " + st);
        }
    }
}
