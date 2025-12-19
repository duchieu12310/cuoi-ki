using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApplication1222.Models;

namespace WebApplication1222.Controllers
{
    [RoutePrefix("api/ThongTinThoiTiet")]
    public class ThongTinThoiTietController : ApiController
    {
        DBTTEntities db = new DBTTEntities();

        // a) GET toàn bộ dữ liệu
        [HttpGet]
        [Route("")]
        public IHttpActionResult GetAll()
        {
            return Ok(db.ThoiTietTrongNgays.ToList());
        }

        // b) POST – Thêm
        [HttpPost]
        [Route("")]
        public IHttpActionResult Them(ThoiTietTrongNgay x)
        {
            if (db.ThoiTietTrongNgays
                  .Any(t => t.Gio == x.Gio && t.MaKhuVuc == x.MaKhuVuc))
                return BadRequest("Trùng khóa");

            db.ThoiTietTrongNgays.Add(x);
            db.SaveChanges();
            return Ok(x);
        }

        // c) DELETE – Xóa
        [HttpDelete]
        [Route("")]
        public IHttpActionResult Xoa(DateTime gio, string maKhuVuc)
        {
            var tt = db.ThoiTietTrongNgays
                       .FirstOrDefault(t => t.Gio == gio && t.MaKhuVuc == maKhuVuc);

            if (tt == null) return NotFound();

            db.ThoiTietTrongNgays.Remove(tt);
            db.SaveChanges();
            return Ok();
        }
    }

}
