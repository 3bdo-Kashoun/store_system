using System;
using System.Collections.Generic;

namespace store_system.Moldes.Models;

public partial class SystemLog
{
    public long Id { get; set; }

    public long? StoreId { get; set; }

    public long? UserId { get; set; }

    public string? Action { get; set; }

    public string? TableName { get; set; }

    public long? RecordId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Store? Store { get; set; }

    public virtual User? User { get; set; }
}
