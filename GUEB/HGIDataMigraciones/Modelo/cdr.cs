namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("cdr")]
    public partial class cdr
    {
        public DateTime? calldate { get; set; }

        [StringLength(80)]
        public string clid { get; set; }

        [StringLength(80)]
        public string src { get; set; }

        [StringLength(80)]
        public string dst { get; set; }

        [StringLength(80)]
        public string dcontext { get; set; }

        [StringLength(80)]
        public string channel { get; set; }

        [StringLength(80)]
        public string dstchannel { get; set; }

        [StringLength(80)]
        public string lastapp { get; set; }

        [StringLength(80)]
        public string lastdata { get; set; }

        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int duration { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int billsec { get; set; }

        [StringLength(45)]
        public string disposition { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int amaflags { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(20)]
        public string accountcode { get; set; }

        [Key]
        [Column(Order = 4)]
        [StringLength(255)]
        public string userfield { get; set; }

        [Key]
        [Column(Order = 5)]
        [StringLength(32)]
        public string uniqueid { get; set; }
    }
}
