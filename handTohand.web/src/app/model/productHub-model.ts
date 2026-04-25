export class ReplyDto {
  id: number;
  commentId: number;
  userId: string;
  userName: string;
  content: string;
  createdAt: string;
}

export class CommentDto {
  id: number;
  productId: number;
  userId: string;
  userName: string;
  content: string;
  createdAt: string;
  likesCount: number;
  dislikesCount: number;
  userReaction: boolean | null;   // true=Like, false=Dislike, null=لا شيء
  replies: ReplyDto[];
  showReplies?: boolean;          // حالة واجهة المستخدم فقط
}

export class RatingStats {
  averageStars: number;
  totalRatings: number;
  userStars: number;
}
