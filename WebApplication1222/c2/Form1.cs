using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Windows.Forms;

namespace c2
{
    public partial class Form1 : Form
    {
        HttpClient client = new HttpClient()
        {
            BaseAddress = new Uri("http://localhost:8888/api/")
        };

        public Form1()
        {
            InitializeComponent();
        }

        // ================== HIỂN THỊ ==================
        private async void HienThi_Click(object sender, EventArgs e)
        {
            var res = await client.GetAsync("ThongTinThoiTiet");
            if (res.IsSuccessStatusCode)
            {
                dgvThoiTiet.DataSource =
                    await res.Content.ReadAsAsync<List<ThoiTietTrongNgay>>();
            }
            else
            {
                MessageBox.Show("Không lấy được dữ liệu");
            }
        }

        // ================== THÊM ==================
        private async void Them_Click(object sender, EventArgs e)
        {
            ThoiTietTrongNgay x = new ThoiTietTrongNgay()
            {
                Gio = DateTime.Parse(txtGio.Text),
                MaKhuVuc = txtMaKhuVuc.Text,
                NhietDo = decimal.Parse(txtNhietDo.Text),
                DoAm = decimal.Parse(txtDoAm.Text)
            };

            var res = await client.PostAsJsonAsync("ThongTinThoiTiet", x);
            if (res.IsSuccessStatusCode)
            {
                MessageBox.Show("Thêm thành công");
                HienThi_Click(null, null);
            }
            else
            {
                MessageBox.Show("Thêm thất bại (trùng khóa?)");
            }
        }

        // ================== XÓA ==================
        private async void Xoa_Click(object sender, EventArgs e)
        {
            string url = $"ThongTinThoiTiet?gio={txtGio.Text}&maKhuVuc={txtMaKhuVuc.Text}";
            var res = await client.DeleteAsync(url);

            if (res.IsSuccessStatusCode)
            {
                MessageBox.Show("Xóa thành công");
                HienThi_Click(null, null);
            }
            else
            {
                MessageBox.Show("Không xóa được");
            }
        }

        
    }
}
