namespace HovSedhep22.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Transactions
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Transactions()
        {
            Orders = new HashSet<Orders>();
        }

        [Key]
        public int TransactionID { get; set; }

        public int TableID { get; set; }

        [Required]
        [StringLength(100)]
        public string CustomerName { get; set; }

        public DateTime? TransactionDate { get; set; }

        [StringLength(20)]
        public string Status { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Orders> Orders { get; set; }

        public virtual RestaurantTables RestaurantTables { get; set; }
    }
}
