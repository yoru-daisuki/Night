namespace Night.Models.Media;

public interface IMedia
{
    /// <summary>
    /// メディアのURL
    /// </summary>
    public string SourceLink { get; set; }

    /// <summary>
    /// メディアの代替テキスト
    /// </summary>
    public string AlternateText { get; set; }

    /// <summary>
    /// メディアのサイズ
    /// </summary>
    public long DataSize { get; }
}
