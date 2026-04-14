using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace T1Shop.Models
{
    [Table("DoanhThuDichVu")]
    public class DoanhThuDichVu
    {
        [Key]
        [Column("MaDT")]
        public int MaDT { get; set; }

        [Column("MaSP")]
        public int MaSP { get; set; }

        [Column("SoTien", TypeName = "decimal(18,2)")]
        public decimal? SoTien { get; set; }

        [Column("NgayThu")]
        public DateTime? NgayThu { get; set; }

        [ForeignKey("MaSP")]
        public virtual SanPham? MaSPNavigation { get; set; }
    }
}
