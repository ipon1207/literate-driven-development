using System.Net;
using CsCheck;
using Lending.Api.Features.Catalog;
using Lending.Api.Features.Loans;
using Lending.Api.Features.Maintenance;
using Lending.Api.Features.Members;
using Lending.Api.Features.Reservations;
using Lending.Domain.Catalog;

namespace Lending.Api.Tests.Features;

/// <summary>でたらめな順番で使っても、単純な手本と同じ結果になることを確かめる。</summary>
/// <remarks>失敗すると、失敗する最短に近い操作の列と seed が表示される。</remarks>
public sealed class RandomUseTests(LendingApp app) : IClassFixture<LendingApp>
{
    // 1人3件までの上限に届くよう、備品は1点多くする
    private const int Items = 4;
    private const int People = 3;
    private static readonly DateOnly Start = new(2026, 4, 1);

    public enum Act
    {
        Borrow,
        Return,
        Extend,
        Reserve,
        Cancel,
        StartRepair,
        CompleteRepair,
        NextWeek,
    }

    private static readonly Gen<(Act Act, int Equipment, int Member)> Steps = Gen.Select(
        Gen.Frequency(
            (5, Gen.Const(Act.Borrow)), (3, Gen.Const(Act.Return)), (2, Gen.Const(Act.Extend)), (4, Gen.Const(Act.Reserve)),
            (1, Gen.Const(Act.Cancel)), (1, Gen.Const(Act.StartRepair)), (1, Gen.Const(Act.CompleteRepair)), (1, Gen.Const(Act.NextWeek))),
        Gen.Int[0, Items - 1],
        Gen.Int[0, People - 1]);

    [Fact]
    public Task どんな順番で使っても手本と同じ結果になる() => Steps.Array[1, 25].SampleAsync(async steps =>
    {
        var office = await Office.Open(app);
        var model = new Model();
        foreach (var step in steps)
        {
            var expected = model.Do(step.Act, step.Equipment, step.Member);
            Assert.Equal(expected, IsAccepted(await office.Do(step.Act, step.Equipment, step.Member)));
            Assert.Equal(Enumerable.Range(0, Items).Select(model.AvailabilityOf), await office.Availabilities());
            Assert.Equal(Enumerable.Range(0, Items).Select(model.LoanOf), await office.Loans());
        }
    }, iter: 60, threads: 1);

    [Fact]
    public Task 同時に使っても二重に貸したり壊れた応答を返したりしない() => Steps.Array[4, 12].Array[1, 3].SampleAsync(async rounds =>
    {
        var office = await Office.Open(app);
        foreach (var round in rounds)
        {
            var results = await Task.WhenAll(round
                .Where(step => step.Act != Act.NextWeek)
                .Select(step => office.Do(step.Act, step.Equipment, step.Member)));
            foreach (var result in results)
            {
                // 受け付けたか、理由を添えて断ったかのどちらか。500 は返さない
                IsAccepted(result);
            }

            await office.AssertConsistent();
        }
    }, iter: 60, threads: 1);

    private static bool IsAccepted(HttpStatusCode? status) => status switch
    {
        HttpStatusCode.OK or HttpStatusCode.Created or HttpStatusCode.NoContent => true,
        null or HttpStatusCode.Conflict => false,
        _ => throw new InvalidOperationException($"想定外の応答です: {status}"),
    };

    /// <summary>1つの部屋に置いた台帳のように、業務のルールを素朴に書いた手本。</summary>
    private sealed class Model
    {
        private readonly List<int>[] _queues = [.. Enumerable.Range(0, Items).Select(_ => new List<int>())];
        private readonly (int Member, int DueDay, bool IsExtended)?[] _loans = new (int, int, bool)?[Items];
        private readonly bool[] _repairing = new bool[Items];
        private int _day;

        public EquipmentAvailability AvailabilityOf(int item) =>
            _repairing[item] ? EquipmentAvailability.UnderRepair
            : _loans[item] is not null ? EquipmentAvailability.OnLoan
            : _queues[item].Count > 0 ? EquipmentAvailability.Held
            : EquipmentAvailability.Available;

        public (DateOnly DueOn, bool CanExtend)? LoanOf(int item) => _loans[item] is { } loan
            ? (Start.AddDays(loan.DueDay), !loan.IsExtended && loan.DueDay >= _day && _queues[item].Count == 0)
            : null;

        public bool Do(Act act, int item, int member)
        {
            var queue = _queues[item];
            switch (act)
            {
                case Act.Borrow:
                    var mine = _loans.Where(loan => loan?.Member == member).ToArray();
                    if (_repairing[item] || _loans[item] is not null || (queue.Count > 0 && queue[0] != member)
                        || mine.Length >= 3 || mine.Any(loan => loan!.Value.DueDay < _day))
                    {
                        return false;
                    }

                    queue.Remove(member);
                    _loans[item] = (member, _day + 14, false);
                    return true;
                case Act.Return:
                    var wasOnLoan = _loans[item] is not null;
                    _loans[item] = null;
                    return wasOnLoan;
                case Act.Extend:
                    if (LoanOf(item) is not { CanExtend: true })
                    {
                        return false;
                    }

                    var loan = _loans[item]!.Value;
                    _loans[item] = (loan.Member, loan.DueDay + 7, true);
                    return true;
                case Act.Reserve:
                    if (AvailabilityOf(item) == EquipmentAvailability.Available
                        || _loans[item]?.Member == member || queue.Contains(member))
                    {
                        return false;
                    }

                    queue.Add(member);
                    return true;
                case Act.Cancel:
                    return queue.Remove(member);
                case Act.StartRepair:
                    if (_repairing[item] || _loans[item] is not null)
                    {
                        return false;
                    }

                    return _repairing[item] = true;
                case Act.CompleteRepair:
                    var wasRepairing = _repairing[item];
                    _repairing[item] = false;
                    return wasRepairing;
                default:
                    _day += 7;
                    return true;
            }
        }
    }

    /// <summary>API を通して使う、本物の貸出窓口。試行ごとに備品と利用者を新しく登録する。</summary>
    private sealed class Office(LendingApp app, Guid[] equipment, Guid[] members)
    {
        private DateOnly _today = Start;

        public static async Task<Office> Open(LendingApp app)
        {
            app.TodayIs(Start);
            var category = await app.Post<CategoryResponse>("/categories", new { name = "映像機器" });
            var (equipment, members) = (new Guid[Items], new Guid[People]);
            for (var i = 0; i < Items; i++)
            {
                equipment[i] = (await app.Post<EquipmentResponse>("/equipment", new { name = "カメラ", categoryId = category.Id })).Id;
            }

            for (var i = 0; i < People; i++)
            {
                members[i] = (await app.Post<MemberResponse>("/members", new { name = "佐藤" })).Id;
            }

            return new Office(app, equipment, members);
        }

        /// <returns>API の応答。対象の記録がなく、送りようがなければ <see langword="null"/>。</returns>
        public async Task<HttpStatusCode?> Do(Act act, int item, int member)
        {
            var (equipmentId, memberId) = (equipment[item], members[member]);
            switch (act)
            {
                case Act.Borrow:
                    return await app.StatusOfPost("/loans", new { equipmentId, memberId });
                case Act.Reserve:
                    return await app.StatusOfPost("/reservations", new { equipmentId, memberId });
                case Act.StartRepair:
                    return await app.StatusOfPost("/repairs", new { equipmentId, symptom = "映らない" });
                case Act.Return or Act.Extend:
                    var loan = (await app.FindOpenLoans()).SingleOrDefault(row => row.EquipmentId == equipmentId);
                    return loan is null ? null
                        : await app.StatusOfPost($"/loans/{loan.Id}/{(act == Act.Return ? "return" : "extension")}");
                case Act.Cancel:
                    var waiting = (await app.FindWaiting())
                        .SingleOrDefault(row => row.EquipmentId == equipmentId && row.MemberId == memberId);
                    return waiting is null ? null : await app.StatusOfPost($"/reservations/{waiting.Id}/cancellation");
                case Act.CompleteRepair:
                    var repair = (await app.FindOpenRepairs()).SingleOrDefault(row => row.EquipmentId == equipmentId);
                    return repair is null ? null : await app.StatusOfPost($"/repairs/{repair.Id}/completion");
                default:
                    app.TodayIs(_today = _today.AddDays(7));
                    return HttpStatusCode.OK;
            }
        }

        public async Task<IEnumerable<EquipmentAvailability>> Availabilities()
        {
            var rows = (await app.Get<EquipmentResponse[]>("/equipment")).ToDictionary(row => row.Id, row => row.Availability);
            return equipment.Select(id => rows[id]).ToArray();
        }

        /// <returns>備品ごとの、一覧に載っている未返却の貸出。</returns>
        public async Task<IEnumerable<(DateOnly DueOn, bool CanExtend)?>> Loans()
        {
            var owners = (await app.FindOpenLoans()).ToDictionary(loan => loan.Id, loan => loan.EquipmentId);
            var rows = (await app.Get<LoanResponse[]>("/loans"))
                .Where(row => owners.ContainsKey(row.Id))
                .ToDictionary(row => owners[row.Id], row => (row.DueOn, row.CanExtend));
            return equipment.Select(id => rows.TryGetValue(id, out var row) ? row : ((DateOnly, bool)?)null).ToArray();
        }

        public async Task AssertConsistent()
        {
            var loans = (await app.FindOpenLoans()).Where(loan => equipment.Contains(loan.EquipmentId)).ToArray();
            var waiting = (await app.FindWaiting()).Where(row => equipment.Contains(row.EquipmentId)).ToArray();
            var repairs = (await app.FindOpenRepairs()).Select(repair => repair.EquipmentId).ToArray();

            Assert.Distinct(loans.Select(loan => loan.EquipmentId));
            Assert.DoesNotContain(loans, loan => repairs.Contains(loan.EquipmentId));
            Assert.DoesNotContain(loans, loan => waiting.Any(row =>
                row.EquipmentId == loan.EquipmentId && row.MemberId == loan.MemberId));
        }
    }
}
