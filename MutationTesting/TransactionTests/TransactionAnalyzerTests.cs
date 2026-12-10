using TransactionLib;

public class TransactionAnalyzerTests
{
    private static readonly DateTime Weekday = new DateTime(2026, 10, 14);
    private static readonly DateTime Saturday = new DateTime(2026, 10, 17);
    private static readonly DateTime Sunday = new DateTime(2026, 10, 18);

    [Fact]
    public void RejectsZeroAmount()
    {
        var tx = new Transaction { Amount = 0, Kind = TransactionKind.Deposit, Timestamp = Weekday };
        Assert.Equal("Ошибка: сумма должна быть положительной.", TransactionAnalyzer.AnalyzeTransaction(tx));
    }

    [Fact]
    public void RejectsNegativeAmount()
    {
        var tx = new Transaction { Amount = -100, Kind = TransactionKind.Deposit, Timestamp = Weekday };
        Assert.Equal("Ошибка: сумма должна быть положительной.", TransactionAnalyzer.AnalyzeTransaction(tx));
    }

    [Fact]
    public void RejectsUnknownTransactionType()
    {
        var tx = new Transaction { Amount = 100, Kind = TransactionKind.Unknown, Timestamp = Weekday };
        Assert.Equal("Ошибка: неизвестный тип транзакции.", TransactionAnalyzer.AnalyzeTransaction(tx));
    }

    [Fact]
    public void RejectsTooManyTransactionsForNonVip()
    {
        var tx = new Transaction { Amount = 100, Kind = TransactionKind.Deposit, DailyTransactionCount = 11, IsVipClient = false, Timestamp = Weekday };
        Assert.Equal("Ограничение: превышено количество операций в день.", TransactionAnalyzer.AnalyzeTransaction(tx));
    }

    [Fact]
    public void AllowsExactlyTenTransactionsForNonVip()
    {
        var tx = new Transaction { Amount = 100, Kind = TransactionKind.Deposit, DailyTransactionCount = 10, IsVipClient = false, Timestamp = Weekday };
        Assert.Equal("Транзакция допустима.", TransactionAnalyzer.AnalyzeTransaction(tx));
    }

    [Fact]
    public void AllowsManyTransactionsForVip()
    {
        var tx = new Transaction { Amount = 100, Kind = TransactionKind.Deposit, DailyTransactionCount = 15, IsVipClient = true, Timestamp = Weekday };
        Assert.Equal("Транзакция допустима.", TransactionAnalyzer.AnalyzeTransaction(tx));
    }

    [Fact]
    public void RejectsDailySumExceededForNonVip()
    {
        var tx = new Transaction { Amount = 500_001, Kind = TransactionKind.Transfer, DailyTransactionTotal = 1_000_000, IsVipClient = false, Timestamp = Weekday };
        Assert.Equal("Ограничение: превышена дневная сумма транзакций.", TransactionAnalyzer.AnalyzeTransaction(tx));
    }

    [Fact]
    public void AllowsDailySumExactlyAtLimitForNonVip()
    {
        var tx = new Transaction { Amount = 500_000, Kind = TransactionKind.Transfer, DailyTransactionTotal = 1_000_000, IsVipClient = false, Timestamp = Weekday };
        Assert.Equal("Транзакция допустима.", TransactionAnalyzer.AnalyzeTransaction(tx));
    }

    [Fact]
    public void AllowsDailySumOverLimitForVip()
    {
        var tx = new Transaction { Amount = 600_000, Kind = TransactionKind.Transfer, DailyTransactionTotal = 1_000_000, IsVipClient = true, Timestamp = Weekday };
        Assert.Equal("Транзакция допустима.", TransactionAnalyzer.AnalyzeTransaction(tx));
    }

    [Fact]
    public void RejectsLargeAtmTransaction()
    {
        var tx = new Transaction { Amount = 100_001, Kind = TransactionKind.Transfer, Channel = "ATM", IsInternal = true, Timestamp = Weekday };
        Assert.Equal("Ограничение: банкоматы не обрабатывают крупные суммы.", TransactionAnalyzer.AnalyzeTransaction(tx));
    }

    [Fact]
    public void AllowsAtmTransactionExactlyAtLimit()
    {
        var tx = new Transaction { Amount = 100_000, Kind = TransactionKind.Transfer, Channel = "ATM", IsInternal = true, Timestamp = Weekday };
        Assert.Equal("Транзакция допустима.", TransactionAnalyzer.AnalyzeTransaction(tx));
    }

    [Fact]
    public void RejectsLargeExternalTransferForNonVip()
    {
        var tx = new Transaction { Amount = 1_000_001, Kind = TransactionKind.Transfer, IsInternal = false, IsVipClient = false, Timestamp = Weekday };
        Assert.Equal("Отклонено: крупные внешние переводы недопустимы.", TransactionAnalyzer.AnalyzeTransaction(tx));
    }

    [Fact]
    public void AllowsLargeExternalTransferExactlyAtLimitForNonVip()
    {
        var tx = new Transaction { Amount = 1_000_000, Kind = TransactionKind.Transfer, IsInternal = false, IsVipClient = false, Timestamp = Weekday };
        Assert.Equal("Транзакция допустима.", TransactionAnalyzer.AnalyzeTransaction(tx));
    }

    [Fact]
    public void AllowsLargeInternalTransferForNonVip()
    {
        var tx = new Transaction { Amount = 1_200_000, Kind = TransactionKind.Transfer, IsInternal = true, IsVipClient = false, Timestamp = Weekday };
        Assert.Equal("Транзакция допустима.", TransactionAnalyzer.AnalyzeTransaction(tx));
    }

    [Fact]
    public void AllowsLargeExternalTransferForVip()
    {
        var tx = new Transaction { Amount = 2_000_000, Kind = TransactionKind.Transfer, IsInternal = false, IsVipClient = true, Timestamp = Weekday };
        Assert.Equal("Транзакция допустима.", TransactionAnalyzer.AnalyzeTransaction(tx));
    }

    [Fact]
    public void AppliesCommissionForNonVipDifferentAccountTypes()
    {
        var tx = new Transaction { Amount = 1000, Kind = TransactionKind.Transfer, FromAccountType = "Текущий", ToAccountType = "Сберегательный", IsInternal = false, IsVipClient = false, Timestamp = Weekday };
        Assert.Equal("Комиссия: 1% за перевод между типами счетов.", TransactionAnalyzer.AnalyzeTransaction(tx));
    }

    [Fact]
    public void DoesNotApplyCommissionForSameAccountTypes()
    {
        var tx = new Transaction { Amount = 1000, Kind = TransactionKind.Transfer, FromAccountType = "Текущий", ToAccountType = "Текущий", IsInternal = false, IsVipClient = false, Timestamp = Weekday };
        Assert.Equal("Транзакция допустима.", TransactionAnalyzer.AnalyzeTransaction(tx));
    }

    [Fact]
    public void DoesNotApplyCommissionForInternalDifferentAccountTypes()
    {
        var tx = new Transaction { Amount = 1000, Kind = TransactionKind.Transfer, FromAccountType = "Текущий", ToAccountType = "Сберегательный", IsInternal = true, IsVipClient = false, Timestamp = Weekday };
        Assert.Equal("Транзакция допустима.", TransactionAnalyzer.AnalyzeTransaction(tx));
    }

    [Fact]
    public void AllowsOnlineDifferentAccountTransferOnWeekdayForVip()
    {
        var tx = new Transaction { Amount = 1000, Kind = TransactionKind.Transfer, FromAccountType = "Текущий", ToAccountType = "Сберегательный", Channel = "Mobile", IsInternal = false, IsVipClient = true, Timestamp = Weekday };
        Assert.Equal("Транзакция допустима.", TransactionAnalyzer.AnalyzeTransaction(tx));
    }

    [Fact]
    public void RejectsOnlineDifferentAccountTransferOnSaturdayWeb()
    {
        var tx = new Transaction { Amount = 1000, Kind = TransactionKind.Transfer, FromAccountType = "Текущий", ToAccountType = "Сберегательный", Channel = "Web", IsInternal = false, IsVipClient = true, Timestamp = Saturday };
        Assert.Equal("Ошибка: в выходные нельзя переводить между разными типами счетов через онлайн-каналы.", TransactionAnalyzer.AnalyzeTransaction(tx));
    }

    [Fact]
    public void RejectsOnlineDifferentAccountTransferOnSundayMobile()
    {
        var tx = new Transaction { Amount = 1000, Kind = TransactionKind.Transfer, FromAccountType = "Текущий", ToAccountType = "Сберегательный", Channel = "Mobile", IsInternal = false, IsVipClient = true, Timestamp = Sunday };
        Assert.Equal("Ошибка: в выходные нельзя переводить между разными типами счетов через онлайн-каналы.", TransactionAnalyzer.AnalyzeTransaction(tx));
    }

    [Fact]
    public void AllowsOfficeDifferentAccountTransferOnWeekend()
    {
        var tx = new Transaction { Amount = 1000, Kind = TransactionKind.Transfer, FromAccountType = "Текущий", ToAccountType = "Сберегательный", Channel = "Office", IsInternal = false, IsVipClient = true, Timestamp = Saturday };
        Assert.Equal("Транзакция допустима.", TransactionAnalyzer.AnalyzeTransaction(tx));
    }

    [Fact]
    public void RejectsWebWithdrawal()
    {
        var tx = new Transaction { Amount = 1000, Kind = TransactionKind.Withdrawal, Channel = "Web", Timestamp = Weekday };
        Assert.Equal("Отклонено: снятие через веб-банкинг запрещено.", TransactionAnalyzer.AnalyzeTransaction(tx));
    }

    [Fact]
    public void RejectsLargeExternalWithdrawalForNonVip()
    {
        var tx = new Transaction { Amount = 200_001, Kind = TransactionKind.Withdrawal, IsInternal = false, IsVipClient = false, Channel = "Office", Timestamp = Weekday };
        Assert.Equal("Ограничение: крупное снятие только для VIP-клиентов.", TransactionAnalyzer.AnalyzeTransaction(tx));
    }

    [Fact]
    public void AllowsLargeExternalWithdrawalExactlyAtLimitForNonVip()
    {
        var tx = new Transaction { Amount = 200_000, Kind = TransactionKind.Withdrawal, IsInternal = false, IsVipClient = false, Channel = "Office", Timestamp = Weekday };
        Assert.Equal("Транзакция допустима.", TransactionAnalyzer.AnalyzeTransaction(tx));
    }

    [Fact]
    public void AllowsLargeInternalWithdrawalForNonVip()
    {
        var tx = new Transaction { Amount = 300_000, Kind = TransactionKind.Withdrawal, IsInternal = true, IsVipClient = false, Channel = "Office", Timestamp = Weekday };
        Assert.Equal("Транзакция допустима.", TransactionAnalyzer.AnalyzeTransaction(tx));
    }

    [Fact]
    public void AllowsLargeExternalWithdrawalForVip()
    {
        var tx = new Transaction { Amount = 500_000, Kind = TransactionKind.Withdrawal, IsInternal = false, IsVipClient = true, Channel = "Office", Timestamp = Weekday };
        Assert.Equal("Транзакция допустима.", TransactionAnalyzer.AnalyzeTransaction(tx));
    }
}
