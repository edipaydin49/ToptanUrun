namespace SporTotoAsistan.Core;

/// <summary>
/// Tam Sistem ve Garantili (eksik) Sistem kolon uretimi.
///
/// Bir mac icin "Signs" o macta isaretlenen sonuc kumesidir (bos olmayan alt kumesi {"1","X","2"}).
///   - Tek isaret (banko): sadece 1 secenek -> butun kolonlarda sabittir.
///   - Cift/uclu isaret: 2 veya 3 secenek -> "hedge edilmis" (belirsiz/surprizli) mac.
///
/// TAM SISTEM: her macin isaretli secenekleri uzerinden kartezyen carpim, yani butun
///   kombinasyonlar. Gercek sonuclar HER macta isaretlenen secenekler icinde kaldiginda
///   (hicbir macta tamamen disinda kalinmadiginda), tam eslesen kolon daima kumenin
///   icindedir -> N/N (tam) tutturma garanti edilir.
///
/// N-k GARANTI (orn. 15 mactan "14 Garanti", k=1): sadece cift/uclu isaretli maclarin
///   olusturdugu alt uzayda RADIUS=k olan bir "kapsama kodu" (covering code) hesaplanir.
///   Banko (tek isaretli) maclar butun kolonlarda sabittir ve garantinin dogal olarak
///   disindadir: bir banko yanlis ciktiginda TUM kolonlar o maci kaybeder, hicbir sistem
///   bunu telafi edemez - bu sistem kisitlamasi degil, matematiksel bir zorunluluktur.
///
///   Garanti: gercek sonuclar HER macta isaretli secenekler icinde kaldigi surece
///   (yani hicbir macta - banko dahil - tamamen disinda kalinmadigi surece), uretilen
///   kolonlardan EN AZ BIRI cift/uclu maclarin en fazla k tanesinde "yanlis secenegi"
///   secmis olur; yani o kolon toplamda en az (N-k) dogru tutturur.
///
///   Bu garanti, uretimden BAGIMSIZ olarak VerifyGuarantee() ile bruteforce/analitik
///   olarak yeniden dogrulanir. Dogrulama basarisiz olursa fonksiyon SESSIZCE yanlis
///   sonuc dondurmek yerine hata firlatir (gercek para ile bahis kararini etkileyen bir
///   hesaplama oldugu icin "yanlis ama sessiz" kabul edilemez).
/// </summary>
public record MatchSelection(string MatchId, List<string> Signs);

public record GuaranteeLevel(int MissAllowed, int GuaranteedMinCorrect, string Label);

public record VerificationResult(bool Ok, long? WorstCoverDistance, long CheckedPoints, string Method);

public record SystemResult(
    List<List<string>> Columns,
    int ColumnCount,
    int TotalMatches,
    int HedgedMatchCount,
    long HedgeSpaceSize,
    int MissAllowed,
    int GuaranteedMinCorrect,
    VerificationResult Verification);

public static class SystemGenerator
{
    private static readonly string[] ValidSigns = { "1", "X", "2" };

    public const int MaxMatches = 60;
    public const int MaxFullSystemColumns = 200_000;
    public const int MaxReducedHedgeSpace = 1024;

    private static void ValidateSelections(IReadOnlyList<MatchSelection> selections)
    {
        if (selections is null || selections.Count == 0)
        {
            throw new ArgumentException("En az bir mac secimi gereklidir.");
        }
        if (selections.Count > MaxMatches)
        {
            throw new ArgumentException($"En fazla {MaxMatches} mac desteklenir.");
        }

        for (var idx = 0; idx < selections.Count; idx++)
        {
            var signs = selections[idx].Signs;
            if (signs is null || signs.Count == 0)
            {
                throw new ArgumentException($"{idx + 1}. mac icin en az bir isaret (1/X/2) secilmelidir.");
            }
            if (signs.Distinct().Count() != signs.Count)
            {
                throw new ArgumentException($"{idx + 1}. macta tekrarlanan isaret var.");
            }
            foreach (var s in signs)
            {
                if (!ValidSigns.Contains(s))
                {
                    throw new ArgumentException($"{idx + 1}. macta gecersiz isaret: \"{s}\". Sadece 1, X, 2 kullanilabilir.");
                }
            }
        }
    }

    public static long FullSystemColumnCount(IReadOnlyList<MatchSelection> selections)
    {
        ValidateSelections(selections);
        return selections.Aggregate(1L, (acc, sel) => acc * sel.Signs.Count);
    }

    private static List<List<string>> CartesianProduct(IReadOnlyList<IReadOnlyList<string>> arrays)
    {
        var result = new List<List<string>> { new() };
        foreach (var arr in arrays)
        {
            var next = new List<List<string>>(result.Count * Math.Max(arr.Count, 1));
            foreach (var prefix in result)
            {
                foreach (var v in arr)
                {
                    var copy = new List<string>(prefix) { v };
                    next.Add(copy);
                }
            }
            result = next;
        }
        return result;
    }

    public static List<List<string>> GenerateFullSystem(IReadOnlyList<MatchSelection> selections)
    {
        ValidateSelections(selections);
        var expectedCount = selections.Aggregate(1L, (acc, sel) => acc * sel.Signs.Count);
        if (expectedCount > MaxFullSystemColumns)
        {
            throw new ArgumentException(
                $"Tam sistem kolon sayisi cok fazla ({expectedCount}, sinir {MaxFullSystemColumns}). " +
                "Lutfen mac sayisini veya cift/uclu isaretli mac sayisini azaltin.");
        }

        var perMatchOptions = selections.Select(s => (IReadOnlyList<string>)s.Signs).ToList();
        return CartesianProduct(perMatchOptions);
    }

    private static int HammingDistance(IReadOnlyList<string> a, IReadOnlyList<string> b)
    {
        var d = 0;
        for (var i = 0; i < a.Count; i++)
        {
            if (a[i] != b[i]) d++;
        }
        return d;
    }

    /// <summary>
    /// missAllowed = 0 -&gt; Tam Sistem (N/N garanti)
    /// missAllowed = 1 -&gt; N-1 Garanti (orn. 15 mactan "14 Garanti")
    /// missAllowed = 2 -&gt; N-2 Garanti ("13 Garanti")
    /// missAllowed = 3 -&gt; N-3 Garanti ("12 Garanti")
    /// </summary>
    public static SystemResult GenerateGuaranteedSystem(IReadOnlyList<MatchSelection> selections, int missAllowed)
    {
        ValidateSelections(selections);
        if (missAllowed < 0)
        {
            throw new ArgumentException("missAllowed negatif olmayan bir tam sayi olmalidir.");
        }

        var hedgedIdx = new List<int>();
        var bankoIdx = new List<int>();
        for (var i = 0; i < selections.Count; i++)
        {
            (selections[i].Signs.Count > 1 ? hedgedIdx : bankoIdx).Add(i);
        }

        List<List<string>> columns;
        if (hedgedIdx.Count == 0 || missAllowed == 0)
        {
            columns = GenerateFullSystem(selections);
        }
        else if (missAllowed >= hedgedIdx.Count)
        {
            // Kayip payi, cift/uclu mac sayisina esit veya fazla: tek kolon her noktayi kapsar
            // (iki kolon arasindaki en fazla uzaklik = hedgedIdx.Count <= missAllowed).
            columns = new List<List<string>> { selections.Select(s => s.Signs[0]).ToList() };
        }
        else
        {
            var hedgeSpaceSize = hedgedIdx.Aggregate(1L, (acc, i) => acc * selections[i].Signs.Count);
            if (hedgeSpaceSize > MaxReducedHedgeSpace)
            {
                throw new ArgumentException(
                    $"Cift/uclu isaretli maclarin olusturdugu kombinasyon uzayi bu hesaplama icin cok buyuk " +
                    $"({hedgeSpaceSize}, sinir {MaxReducedHedgeSpace}). Lutfen birden fazla isaretli mac " +
                    "sayisini azaltin ya da daha yuksek bir kayip payi (ornegin 13/12 Garanti) secin.");
            }
            columns = BuildCoveringColumns(selections, hedgedIdx, bankoIdx, missAllowed);
        }

        return FinalizeGuaranteedResult(selections, hedgedIdx, missAllowed, columns);
    }

    private static List<List<string>> BuildCoveringColumns(
        IReadOnlyList<MatchSelection> selections, List<int> hedgedIdx, List<int> bankoIdx, int missAllowed)
    {
        var hedgeOptions = hedgedIdx.Select(i => (IReadOnlyList<string>)selections[i].Signs).ToList();
        var hedgePoints = CartesianProduct(hedgeOptions);
        var n = hedgePoints.Count;
        var covered = new bool[n];
        var remaining = n;
        var chosenHedgeColumns = new List<List<string>>();

        while (remaining > 0)
        {
            var bestIdx = -1;
            List<int>? bestCovers = null;
            for (var c = 0; c < n; c++)
            {
                var covers = new List<int>();
                for (var p = 0; p < n; p++)
                {
                    if (!covered[p] && HammingDistance(hedgePoints[c], hedgePoints[p]) <= missAllowed)
                    {
                        covers.Add(p);
                    }
                }
                if (bestCovers is null || covers.Count > bestCovers.Count)
                {
                    bestIdx = c;
                    bestCovers = covers;
                }
            }
            chosenHedgeColumns.Add(hedgePoints[bestIdx]);
            foreach (var p in bestCovers!) covered[p] = true;
            remaining -= bestCovers.Count;
        }

        var result = new List<List<string>>();
        foreach (var hedgeChoice in chosenHedgeColumns)
        {
            var full = new string[selections.Count];
            for (var k = 0; k < hedgedIdx.Count; k++) full[hedgedIdx[k]] = hedgeChoice[k];
            foreach (var idx in bankoIdx) full[idx] = selections[idx].Signs[0];
            result.Add(full.ToList());
        }
        return result;
    }

    private static SystemResult FinalizeGuaranteedResult(
        IReadOnlyList<MatchSelection> selections, List<int> hedgedIdx, int missAllowed, List<List<string>> columns)
    {
        var verification = VerifyGuarantee(selections, hedgedIdx, missAllowed, columns);
        if (!verification.Ok)
        {
            // Bu asla gerceklesmemelidir. Gerceklesirse hesaplamada bir hata var demektir;
            // kullaniciya gercek parayla ilgili YANLIS bir garanti sunmaktansa hata firlatmak
            // her zaman daha guvenlidir.
            throw new InvalidOperationException(
                "Ic dogrulama basarisiz: uretilen sistem garanti kosulunu karsilamiyor. Bu bir hesaplama hatasidir " +
                "(kullanici girdisi degil) - lutfen bu durumu bildirin ve sonuclari kullanmayin.");
        }

        var hedgeSpaceSize = hedgedIdx.Aggregate(1L, (acc, i) => acc * selections[i].Signs.Count);
        return new SystemResult(
            Columns: columns,
            ColumnCount: columns.Count,
            TotalMatches: selections.Count,
            HedgedMatchCount: hedgedIdx.Count,
            HedgeSpaceSize: hedgeSpaceSize,
            MissAllowed: missAllowed,
            GuaranteedMinCorrect: selections.Count - missAllowed,
            Verification: verification);
    }

    /// <summary>
    /// Uretimden bagimsiz dogrulama. Kucuk/orta buyuklukteki (&lt;=1024 kombinasyon) azaltilmis
    /// sistemlerde noktasal bruteforce yapar; tam sistem (missAllowed=0) ve "tek kolon her
    /// seyi kapsar" (missAllowed&gt;=hedgedIdx.Count) durumlarinda buyuk girdilerde de guvenli
    /// kalan analitik kisayollari kullanir.
    /// </summary>
    public static VerificationResult VerifyGuarantee(
        IReadOnlyList<MatchSelection> selections, IReadOnlyList<int> hedgedIdx, int missAllowed,
        IReadOnlyList<List<string>> columns)
    {
        var hedgeSpaceSize = hedgedIdx.Aggregate(1L, (acc, i) => acc * selections[i].Signs.Count);

        if (hedgedIdx.Count == 0)
        {
            return new VerificationResult(columns.Count >= 1, 0, 1, "analitik-banko");
        }

        if (missAllowed >= hedgedIdx.Count)
        {
            // Herhangi iki nokta arasindaki Hamming mesafesi en fazla hedgedIdx.Count olabilir,
            // bu da missAllowed'dan kucuk esittir - enumerasyona gerek yok (buyuk uzaylarda guvenli).
            return new VerificationResult(columns.Count >= 1, hedgedIdx.Count, hedgeSpaceSize, "analitik-tek-kolon");
        }

        if (missAllowed == 0)
        {
            var ok = columns.Count == hedgeSpaceSize;
            return new VerificationResult(ok, ok ? 0 : null, hedgeSpaceSize, "esitlik-tam-sistem");
        }

        var hedgeOptions = hedgedIdx.Select(i => (IReadOnlyList<string>)selections[i].Signs).ToList();
        var hedgePoints = CartesianProduct(hedgeOptions);
        var hedgeColumns = columns.Select(col => hedgedIdx.Select(i => col[i]).ToList()).ToList();

        long worstCoverDistance = 0;
        foreach (var point in hedgePoints)
        {
            var minDist = int.MaxValue;
            foreach (var col in hedgeColumns)
            {
                var d = HammingDistance(col, point);
                if (d < minDist) minDist = d;
                if (minDist == 0) break;
            }
            if (minDist > worstCoverDistance) worstCoverDistance = minDist;
            if (minDist > missAllowed)
            {
                return new VerificationResult(false, minDist, hedgePoints.Count, "bruteforce");
            }
        }
        return new VerificationResult(true, worstCoverDistance, hedgePoints.Count, "bruteforce");
    }

    /// <summary>N mac icin standart "15 / 14 Garanti / 13 Garanti / 12 Garanti" seviyelerini genellestirir.</summary>
    public static List<GuaranteeLevel> GuaranteeLevels(int totalMatches)
    {
        var levels = new List<GuaranteeLevel>();
        for (var miss = 0; miss <= 3; miss++)
        {
            var guaranteedMin = totalMatches - miss;
            if (guaranteedMin <= 0) break;
            levels.Add(new GuaranteeLevel(
                miss,
                guaranteedMin,
                miss == 0 ? $"Tam Sistem ({totalMatches}/{totalMatches})" : $"{guaranteedMin} Garanti"));
        }
        return levels;
    }
}
