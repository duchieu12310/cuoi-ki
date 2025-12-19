using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2021605960_NinhVanHai_Goi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            Display();
        }

        public void Display()
        {
            dgvNhanVien.DataSource = GetAllNhanViens().ToList();
        }

        public List<NhanVien> GetAllNhanViens()
        {
            HttpClient client = new HttpClient()
            {
                BaseAddress = new Uri("http://localhost:8888/api/")
            };
            var reponse = client.GetAsync("NhanVien").Result;
            return reponse.IsSuccessStatusCode ? reponse.Content.ReadAsAsync<List<NhanVien>>().Result : null;
        }

        private void dgvNhanVien_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            int index = e.RowIndex;
            if(index >= 0)
            {
                txtMaNV.Text = dgvNhanVien.Rows[index].Cells[0].Value.ToString();
                txtHoTen.Text = dgvNhanVien.Rows[index].Cells[1].Value.ToString();
                txtTrinhDo.Text = dgvNhanVien.Rows[index].Cells[2].Value.ToString();
                txtLuong.Text = dgvNhanVien.Rows[index].Cells[3].Value.ToString();

            }
        }

        public NhanVien GetNhanVien()
        {
            return new NhanVien() { MaNV = txtMaNV.Text, HoTen = txtHoTen.Text, TrinhDo = txtTrinhDo.Text, Luong = decimal.Parse(txtLuong.Text) };
        }
        public bool Add(NhanVien x)
        {
            HttpClient client = new HttpClient()
            {
                BaseAddress = new Uri("http://localhost:8888/api/")
            };
            var reponse = client.PostAsJsonAsync("NhanVien", x).Result;
            return reponse.IsSuccessStatusCode;
        }

        public bool Edit(NhanVien x)
        {
            HttpClient client = new HttpClient()
            {
                BaseAddress = new Uri("http://localhost:8888/api/")
            };
            var reponse = client.PutAsJsonAsync("NhanVien", x).Result;
            return reponse.IsSuccessStatusCode;
        }

        public bool Delete(string ma)
        {
            HttpClient client = new HttpClient()
            {
                BaseAddress = new Uri("http://localhost:8888/api/")
            };
            var reponse = client.DeleteAsync("NhanVien?ma=" + ma ).Result;
            return reponse.IsSuccessStatusCode;
        }

        public NhanVien Search(string ma)
        {
            HttpClient client = new HttpClient()
            {
                BaseAddress = new Uri("http://localhost:8888/api/")
            };
            var reponse = client.GetAsync("NhanVien?ma=" + ma).Result;
            return reponse.IsSuccessStatusCode ? reponse.Content.ReadAsAsync<NhanVien>().Result : null;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(!Add(GetNhanVien()))
            {
                MessageBox.Show("Không thêm được nhân viên");
                return;
            }
            Display();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (!Edit(GetNhanVien()))
            {
                MessageBox.Show("Không sua được nhân viên");
                return;
            }
            Display();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Ban co chac chan xoa khong!", "Thong Bao", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
            {
                return;
            }
            if (!Delete(txtMaNV.Text))
            {
                MessageBox.Show("Không xoa được nhân viên");
                return;
            }
            Display();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            List<NhanVien> li = new List<NhanVien>();
            li.Add(Search(txtMaNV.Text));

            dgvNhanVien.DataSource = li.ToList();
            if(Search(txtMaNV.Text) == null)
            {
                MessageBox.Show("Khong tim thay nhan vien!");
                Display();
            }
        }
    }
}
