namespace Night.Models.Media;

public class Image : IMedia
{
    private string mSourceLink;
    private string mAlternateText;


    public string SourceLink { 
        get => mSourceLink; 
        set => mSourceLink = value; 
    }
    
    public string AlternateText { 
        get => mAlternateText; 
        set => mAlternateText = value; 
    }

    public long DataSize => throw new NotImplementedException();


    public Image() {
        mSourceLink = string.Empty;
        mAlternateText = string.Empty;
    }
}
