export interface UserSummary {
  id: string;
  username: string;
  displayName: string;
  avatarUrl?: string | null;
}

export interface UserProfile extends UserSummary {
  bio?: string | null;
  followerCount: number;
  followingCount: number;
  postCount: number;
  isFollowing: boolean;
  isFriend: boolean;
  isSelf: boolean;
}

export interface AuthResponse {
  accessToken: string;
  expiresAt: string;
  user: UserSummary;
}

export interface Post {
  id: string;
  caption: string;
  imageUrl: string;
  createdAt: string;
  author: UserSummary;
  likeCount: number;
  likedByMe: boolean;
}

export interface PagedResult<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
}
