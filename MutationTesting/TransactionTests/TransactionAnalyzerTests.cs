using TransactionLib;

public class TransactionAnalyzerTests
{
    [Fact]
    public void RejectsUnknownTransactionType()
    {
        var tx = new Transaction
        {
            Amount = 100,
            Kind = TransactionKind.Unknown,
            Timestamp = DateTime.Now
        };

        Assert.StartsWith("Ошибка", TransactionAnalyzer.AnalyzeTransaction(tx));
    }

    [Fact]
    public void RejectsTooManyTransactionsForNonVip()
    {
        var tx = new Transaction
        {
            Amount = 100,
            Kind = TransactionKind.Deposit,
            DailyTransactionCount = 15,
            IsVipClient = false
        };

        Assert.Contains("превышено количество", TransactionAnalyzer.AnalyzeTransaction(tx));
    }

    [Fact]
    public void AllowsVipToTransferLargeExternal()
    {
        var tx = new Transaction
        {
            Amount = 2_000_000,
            Kind = TransactionKind.Transfer,
            IsInternal = false,
            IsVipClient = true
        };

        Assert.Equal("Транзакция допустима.", TransactionAnalyzer.AnalyzeTransaction(tx));
    }

    [Fact]
    public void AppliesCommissionForNonVipCurrentToSaving()
    {
        var tx = new Transaction
        {
            Amount = 1000,
            Kind = TransactionKind.Transfer,
            FromAccountType = "Текущий",
            ToAccountType = "Сберегательный",
            IsInternal = false,
            IsVipClient = false
        };

        Assert.StartsWith("Комиссия", TransactionAnalyzer.AnalyzeTransaction(tx));
    }

    [Fact]
    public void RejectsDailySumExceededForNonVip()
    {
        var tx = new Transaction
        {
            Amount = 300_000,
            Kind = TransactionKind.Transfer,
            DailyTransactionTotal = 1_300_000,
            IsVipClient = false
        };

        Assert.StartsWith("Ограничение: превышена", TransactionAnalyzer.AnalyzeTransaction(tx));
    }

    [Fact]
    public void RejectsLargeAtmTransfer()
    {
        var tx = new Transaction
        {
            Amount = 150_000,
            Kind = TransactionKind.Transfer,
            Channel = "ATM",
            IsInternal = true
        };

        Assert.StartsWith("Ограничение: банкоматы", TransactionAnalyzer.AnalyzeTransaction(tx));
    }

    [Fact]
    public void AllowsVipLargeExternalWithdrawal()
    {
        var tx = new Transaction
        {
            Amount = 500_000,
            Kind = TransactionKind.Withdrawal,
            IsInternal = false,
            IsVipClient = true,
            Channel = "Office"
        };

        Assert.Equal("Транзакция допустима.", TransactionAnalyzer.AnalyzeTransaction(tx));
    }

    [Fact]
    public void RejectsZeroAmount()
    {
        var tx = new Transaction
        {
            Amount = 0,
            Kind = TransactionKind.Unknown,
            IsVipClient = false,
            Channel = "Web",
            Timestamp = DateTime.Now
        };

        Assert.StartsWith("Ошибка", TransactionAnalyzer.AnalyzeTransaction(tx));
    }


    //Новые тесты

    [Fact]
    public void RejectNegativeAmount()
    {
        var tx = new Transaction
        {
            Amount = -100,
            Kind = TransactionKind.Deposit,
            Channel = "Mobile",
            Timestamp = new DateTime(2026, 10, 14)
        };
        Assert.StartsWith("Ошибка", TransactionAnalyzer.AnalyzeTransaction(tx));
    }

    [Fact]
    public void AllowsValidTransactionKind()
    {
        var tx = new Transaction
        {
            Amount = 100,
            Kind = TransactionKind.Deposit,
            Timestamp = new DateTime(2026, 10, 14)
        };
        Assert.Equal("Транзакция допустима.", TransactionAnalyzer.AnalyzeTransaction(tx));
    }

    [Fact]
    public void AllowsExactlyTenTransactionsForNonVip()
    {
        var tx = new Transaction
        {
            Amount = 100,
            Kind = TransactionKind.Deposit,
            DailyTransactionCount = 10,
            IsVipClient = false,
            Timestamp = new DateTime(2026, 10, 14)
        };
        Assert.Equal("Транзакция допустима.", TransactionAnalyzer.AnalyzeTransaction(tx));
    }

    [Fact]
    public void AllowsManyTransactionsForVip()
    {
        var tx = new Transaction
        {
            Amount = 100,
            Kind = TransactionKind.Deposit,
            DailyTransactionCount = 15,
            IsVipClient = true,
            Timestamp = new DateTime(2026, 10, 14)
        };
        Assert.Equal("Транзакция допустима.", TransactionAnalyzer.AnalyzeTransaction(tx));
    }

    [Fact]
    public void AllowsDailySumExactlyAtLimitForNonVip()
    {
        var tx = new Transaction
        {
            Amount = 500_000,
            Kind = TransactionKind.Transfer,
            DailyTransactionTotal = 1_000_000,
            IsVipClient = false,
            Timestamp = new DateTime(2026, 10, 14)
        };
        Assert.Equal("Транзакция допустима.", TransactionAnalyzer.AnalyzeTransaction(tx));
    }

    [Fact]
    public void AllowsDailySumOverLimitForVip()
    {
        var tx = new Transaction
        {
            Amount = 600_000,
            Kind = TransactionKind.Transfer,
            DailyTransactionTotal = 1_000_000,
            IsVipClient = true,
            Timestamp = new DateTime(2026, 10, 14)
        };
        Assert.Equal("Транзакция допустима.", TransactionAnalyzer.AnalyzeTransaction(tx));
    }

    [Fact]
    public void AllowsAtmTransferExactlyAtLimit()
    {
        var tx = new Transaction
        {
            Amount = 100_000,
            Kind = TransactionKind.Transfer,
            Channel = "ATM",
            IsVipClient = false,
            Timestamp = DateTime.Now
        };
        Assert.Equal("Транзакция допустима.", TransactionAnalyzer.AnalyzeTransaction(tx));
    }

    [Fact]
    public void AllowsLargeTransferNotAtm()
    {
        var tx = new Transaction
        {
            Amount = 150_000,
            Kind = TransactionKind.Transfer,
            Channel = "Mobile",
            IsVipClient = false,
            Timestamp = new DateTime(2026, 10, 14)
        };
        Assert.Equal("Транзакция допустима.", TransactionAnalyzer.AnalyzeTransaction(tx));
    }

    [Fact]
    public void AllowsLargeInternalTransferForNonVip()
    {
        var tx = new Transaction
        {
            Amount = 2_000_000,
            Kind = TransactionKind.Transfer,
            IsInternal = true,
            IsVipClient = false,
            Timestamp = new DateTime(2026, 10, 14)
        };
        Assert.Equal("Транзакция допустима.", TransactionAnalyzer.AnalyzeTransaction(tx));
    }

    [Fact]
    public void AllowsLargeExternalTransferExactlyAtLimitForNonVip()
    {
        var tx = new Transaction
        {
            Amount = 1_000_000,
            Kind = TransactionKind.Transfer,
            IsInternal = false,
            IsVipClient = false,
            Timestamp = new DateTime(2026, 10, 14)
        };
        Assert.Equal("Транзакция допустима.", TransactionAnalyzer.AnalyzeTransaction(tx));
    }

    [Fact]
    public void AllowsLargeExternalTransferForVip()
    {
        var tx = new Transaction
        {
            Amount = 2_000_000,
            Kind = TransactionKind.Transfer,
            IsInternal = false,
            IsVipClient = true,
            Timestamp = DateTime.Now
        };
        Assert.Equal("Транзакция допустима.", TransactionAnalyzer.AnalyzeTransaction(tx));
    }

    [Fact]
    public void DoesNotApplyCommissionForSameAccountTypes()
    {
        var tx = new Transaction
        {
            Amount = 1000,
            Kind = TransactionKind.Transfer,
            FromAccountType = "Текущий",
            ToAccountType = "Текущий",
            IsInternal = false,
            IsVipClient = false,
            Timestamp = DateTime.Now
        };
        Assert.Equal("Транзакция допустима.", TransactionAnalyzer.AnalyzeTransaction(tx));
    }

    [Fact]
    public void DoesNotApplyCommissionForInternalDifferentAccountTypes()
    {
        var tx = new Transaction
        {
            Amount = 1000,
            Kind = TransactionKind.Transfer,
            FromAccountType = "Текущий",
            ToAccountType = "Сберегательный",
            IsInternal = true,
            IsVipClient = false,
            Timestamp = new DateTime(2026, 10, 14)
        };
        Assert.Equal("Транзакция допустима.", TransactionAnalyzer.AnalyzeTransaction(tx));
    }

    [Fact]
    public void AllowsOnlineDifferentAccountTransferOnWeekday()
    {
        var tx = new Transaction
        {
            Amount = 1000,
            Kind = TransactionKind.Transfer,
            FromAccountType = "Текущий",
            ToAccountType = "Сберегательный",
            Channel = "Mobile",
            IsInternal = false,
            Timestamp = new DateTime(2026, 10, 14)
        };
        Assert.Equal("Транзакция допустима.", TransactionAnalyzer.AnalyzeTransaction(tx));
    }

    [Fact]
    public void RejectsOnlineDifferentAccountTransferOnWeekendWeb()
    {
        var tx = new Transaction
        {
            Amount = 1000,
            Kind = TransactionKind.Transfer,
            FromAccountType = "Текущий",
            ToAccountType = "Сберегательный",
            Channel = "Web",
            IsInternal = false,
            Timestamp = new DateTime(2026, 10, 17)
        };
        Assert.Equal("Ошибка", TransactionAnalyzer.AnalyzeTransaction(tx));
    }

    [Fact]
    public void RejectsOnlineDifferentAccountTransferOnWeekendMobile()
    {
        var tx = new Transaction
        {
            Amount = 1000,
            Kind = TransactionKind.Transfer,
            FromAccountType = "Текущий",
            ToAccountType = "Сберегательный",
            Channel = "Mobile",
            IsInternal = false,
            Timestamp = new DateTime(2026, 10, 17)
        };
        Assert.Equal("Ошибка", TransactionAnalyzer.AnalyzeTransaction(tx));
    }

    [Fact]
    public void AllowsDepositWithdrawalRulesNotApplied()
    {
        var tx = new Transaction
        {
            Amount = 1000,
            Kind = TransactionKind.Deposit,
            Channel = "Web",
            Timestamp = DateTime.Now
        };
        Assert.Equal("Транзакция допустима.", TransactionAnalyzer.AnalyzeTransaction(tx));
    }

    [Fact]
    public void AllowsWithdrawalMobile()
    {
        var tx = new Transaction
        {
            Amount = 1000,
            Kind = TransactionKind.Withdrawal,
            Channel = "Mobile",
            Timestamp = DateTime.Now
        };
        Assert.Equal("Транзакция допустима.", TransactionAnalyzer.AnalyzeTransaction(tx));
    }

    [Fact]
    public void AllowsLargeInternalWithdrawalForNonVip()
    {
        var tx = new Transaction
        {
            Amount = 300_000,
            Kind = TransactionKind.Withdrawal,
            IsInternal = true,
            IsVipClient = false,
            Channel = "Office",
            Timestamp = DateTime.Now
        };
        Assert.Equal("Транзакция допустима.", TransactionAnalyzer.AnalyzeTransaction(tx));
    }

    [Fact]
    public void AllowsLargeExternalWithdrawalExactlyAtLimitForNonVip()
    {
        var tx = new Transaction
        {
            Amount = 200_000,
            Kind = TransactionKind.Withdrawal,
            IsInternal = false,
            IsVipClient = false,
            Channel = "Office",
            Timestamp = DateTime.Now
        };
        Assert.Equal("Транзакция допустима.", TransactionAnalyzer.AnalyzeTransaction(tx));
    }

    [Fact]
    public void AllowsLargeExternalWithdrawalForVip()
    {
        var tx = new Transaction
        {
            Amount = 300_000,
            Kind = TransactionKind.Withdrawal,
            IsInternal = false,
            IsVipClient = true,
            Channel = "Office",
            Timestamp = DateTime.Now
        };
        Assert.Equal("Транзакция допустима.", TransactionAnalyzer.AnalyzeTransaction(tx));
    }

    [Fact]
    public void RejectsOnlineTransferOnSunday()
    {
        var tx = new Transaction
        {
            Amount = 1000,
            Kind = TransactionKind.Transfer,
            FromAccountType = "Текущий",
            ToAccountType = "Сберегательный",
            Channel = "Mobile",
            IsInternal = false,
            Timestamp = new DateTime(2026, 10, 18)
        };
        Assert.Equal("Ошибка", TransactionAnalyzer.AnalyzeTransaction(tx));
    }
}
