import { Link } from 'react-router-dom';
import type { Post } from '../types';

interface Props {
  post: Post;
  onToggleLike: (post: Post) => void;
}

export function PostCard({ post, onToggleLike }: Props) {
  return (
    <article className="post-card">
      <header className="post-header">
        <Link to={`/u/${post.author.username}`}>@{post.author.username}</Link>
        <span className="muted">{new Date(post.createdAt).toLocaleString()}</span>
      </header>
      <img src={post.imageUrl} alt={post.caption || 'Post image'} className="post-image" />
      <div className="post-body">
        <button type="button" className={post.likedByMe ? 'liked' : 'ghost'} onClick={() => onToggleLike(post)}>
          {post.likedByMe ? 'Unlike' : 'Like'} · {post.likeCount}
        </button>
        {post.caption && (
          <p>
            <strong>@{post.author.username}</strong> {post.caption}
          </p>
        )}
      </div>
    </article>
  );
}
