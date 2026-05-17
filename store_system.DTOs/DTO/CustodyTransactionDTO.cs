using System;
using System.Collections.Generic;

namespace store_system.DTOs.DTO;

public partial class CustodyTransactionDTO
{
    public long Id { get; set; }

    public long CustodyId { get; set; }

    public string? TransactionType { get; set; }

    public decimal Amount { get; set; }

    public string? Notes { get; set; }

    public DateTime? CreatedAt { get; set; }

    
}
