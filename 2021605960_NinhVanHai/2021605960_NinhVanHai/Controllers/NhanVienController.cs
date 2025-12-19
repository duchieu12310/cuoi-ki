using _2021605960_NinhVanHai.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace _2021605960_NinhVanHai.Controllers
{
    public class NhanVienController : ApiController
    {
        QLNVEntities dt = new QLNVEntities();
        
        public List<NhanVien> GetAllNhanViens()
        {
            return dt.NhanViens.ToList();
        }

        public IHttpActionResult Post(NhanVien x)
        {
            if(GetAllNhanViens().Any(y => y.MaNV == x.MaNV)) 
            {
                return BadRequest();
            }
            dt.NhanViens.Add(x);
            dt.SaveChanges();
            return Ok(x);
        }

        public IHttpActionResult Put(NhanVien x)
        {
            NhanVien nv = dt.NhanViens.FirstOrDefault(z => z.MaNV == x.MaNV);
            if (nv == null)
            {
                return NotFound();
            }
            nv.HoTen = x.HoTen;
            nv.TrinhDo = x.TrinhDo;
            nv.Luong = x.Luong;
            dt.SaveChanges();
            return Ok();
        }

        public IHttpActionResult Delete(string ma)
        {
            NhanVien nv = dt.NhanViens.FirstOrDefault(z => z.MaNV == ma);
            if (nv == null)
            {
                return NotFound();
            }
            dt.NhanViens.Remove(nv);
            dt.SaveChanges();
            return Ok();
        }

        public NhanVien GetSearch(string ma)
        {
            return dt.NhanViens.FirstOrDefault(x => x.MaNV ==  ma);
        }
    }
}
