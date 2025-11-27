using Night.Models.Media;

namespace Night.Models;


public class Post {
    
    // 投稿のID
    public int postID;

    // 投稿したユーザーのID
    public string userID;

    // 投稿したユーザー
    public string userName;
    

    // タイトル
    public string title;

    // メッセージ
    public string message;

    // メディア
    public List<IMedia> mediaList;

    // 関連付けられたタグ
    public List<string> tags;


    // いいね
    public bool isLike;

    // いいね数
    public int likeCount;


    // BAN
    public bool isBan;

    // 不審スコア
    public int distrustScore;


    // 投稿へのアクション制限
    public ActionLock actionLock;

    // 投稿の権限
    public Privilege privilege;


    // 投稿日時
    public DateTime postedTime;
    
    // 削除日時 
    public DateTime deletedTime;


    public enum ActionLock{
        None = 0,
        NoDownload = 1 << 0,
        NoShare = 1 << 1,
        NoLike = 1 << 2,
        NoReply = 1 << 3,
    }

    public enum Privilege {
        Public = 0,
        UserOnly = 1 << 0,
        Friends = 1 << 1,
        BestFriends = 1 << 2,
    }


    public Post() {
        postID = 0;
        userID = string.Empty; 
        userName = string.Empty;
        title = string.Empty;
        message = string.Empty;
        mediaList = [];
        tags = [];
        isLike = false;
        likeCount = 0;
        isBan = false;
        distrustScore = 0;
        actionLock = ActionLock.None;
        privilege = Privilege.Public;
        postedTime = new DateTime();
        deletedTime = new DateTime();
    }
}
