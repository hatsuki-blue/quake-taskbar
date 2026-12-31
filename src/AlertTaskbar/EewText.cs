using AlertTaskbar.Core;

namespace AlertTaskbar;

/// <summary>緊急地震速報の内容を、帯とポップアップで同じ言い回しにするための文章。</summary>
internal static class EewText
{
    public const string Credit = "情報源: 気象庁（P2P地震情報・Wolfx Project も経由）";

    public static readonly Color Forecast = Color.FromArgb(0xB4, 0x53, 0x09);

    public static string Title(EewStatus eew) =>
        (eew.IsDrill ? "【訓練】" : "") + (eew.Report.IsWarning ? "緊急地震速報（警報）" : "緊急地震速報（予報）");

    public static Color HeaderColor(EewStatus eew) => eew.Report.IsWarning ? Palette.Eew : Forecast;

    /// <summary>予想震度の代わりに出す、警報のバッジ。</summary>
    public static readonly StripBadge WarningBadge = new("警報", Palette.Eew, Color.White);

    /// <summary>震源の説明。規模は警報の内容に含まれないので、予報の内容を見せるときだけ添える。</summary>
    public static string Source(EewStatus eew) =>
        !eew.IsDetailed && !eew.Report.IsAssumed && eew.Report.Hypocenter.Name.Length > 0 ? eew.Report.Hypocenter.Name
        : eew.Report.SourceText + (eew.Report.IsUnreliable ? "（精度は低い）" : "");

    /// <summary>どこへの、だれの発表か。区域への発表を、現在地そのものへの予想と受け取られないようにする。</summary>
    public static string Caption(EewStatus eew, EewArea local) =>
        $"{(eew.IsDrill ? "訓練の内容" : eew.IsDetailed ? "気象庁の予報" : "気象庁の警報")}（{local.Name}）";

    public static string Headline(EewStatus eew, EewArea local) => eew.IsDetailed ? $"予想震度 {local.ScaleText}" : "強い揺れが予想されています";

    /// <summary>
    /// 帯の「到達」の欄。現在地の区域に予想が出ていなければ null。
    /// 気象庁が発表する時刻は、区域の中で最も早い地点のものなので、現在地に届く時刻と受け取られない言い方にする。
    /// 「強い揺れに警戒」は警報の言葉なので、予報しか出ていない区域には使わない。
    /// </summary>
    public static (string Caption, string Value)? Side(EewStatus eew, ArrivalForecast arrival) => arrival.Kind switch
    {
        ArrivalKind.None => null,
        _ when !eew.IsDetailed => ("強い揺れに", "警戒"),
        ArrivalKind.Expected => ("最も早い所で", $"あと{arrival.Seconds}秒"),
        ArrivalKind.Arrived => ("到達予想時刻を", "経過"),
        ArrivalKind.Soon => ("揺れの到達", "まもなく"),
        _ => eew.Local is { IsWarned: true } ? ("強い揺れに", "警戒") : ("到達予想時刻", "不明"),
    };

    /// <summary>登録地点の区域に予想が出ているときの、とるべき行動。</summary>
    public static string Advice(EewStatus eew) =>
        eew.IsLocalStrong ? "頭を守り、丈夫な机の下など安全な場所へ"
        : eew.Report.IsWarning ? "現在地は警報の対象外ですが、念のため注意してください"
        : "強い揺れの予想ではありませんが、念のため注意してください";

    /// <summary>警報が出ているのに、対象の区域が分からないか。このときに、現在地は対象外だと伝えてはいけない。</summary>
    public static bool IsTargetUnknown(EewReport report, AreaCatalog catalog) =>
        report.IsWarning && !report.Areas.Any(a => a.IsWarned && catalog.IsKnownArea(a.Name));

    /// <summary>登録地点の区域に予想が出ていないことの説明。まだ発表されていないだけの場合と区別する。</summary>
    public static string NoLocalForecast(EewReport report, QuakeMonitor monitor) =>
        monitor.Home is null ? "現在地が登録されていないため、対象かどうか分かりません"
        : IsTargetUnknown(report, monitor.Catalog) ? "現在地が警報の対象かどうかは、まだ分かっていません"
        : report.IsWarning ? "登録した現在地は警報の対象に入っていません"
        : report.Areas.Count == 0 && report.MaxScale >= 40 ? "各地の予想震度は、まだ発表されていません"
        : "登録した現在地に震度4以上の予想は出ていません";

    public static string Sentence(EewStatus eew, ArrivalForecast arrival) => arrival.Kind switch
    {
        ArrivalKind.None => "",
        _ when !eew.IsDetailed => "強い揺れに警戒してください",
        ArrivalKind.Expected => $"最も早い所で 約{arrival.Seconds}秒後に到達",
        ArrivalKind.Arrived => "到達予想時刻を過ぎました",
        ArrivalKind.Soon => "まもなく揺れが到達します",
        _ => eew.Local is { IsWarned: true } ? "強い揺れに警戒してください" : "到達予想時刻は不明です",
    };
}
