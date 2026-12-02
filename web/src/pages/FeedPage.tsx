import { useEffect, useState } from 'react';
import { getFeed, likePost, unlikePost } from '../api/endpoints';
import { PostCard } from '../components/PostCard';
import type { Post } from '../types';

export function FeedPage() {
  const [posts, setPosts] = useState<Post[]>([]);
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    let active = true;
    (async () => {
      try {
        const result = await getFeed();
        if (active) setPosts(result.items);
      } catch {
        if (active) setError('Failed to load feed.');
      } finally {
        if (active) setLoading(false);
      }
    })();
    return () => {
      active = false;
    };
  }, []);

  async function handleToggleLike(post: Post) {
    const liked = post.likedByMe;
    setPosts((current) =>
      current.map((p) =>
        p.id === post.id
          ? { ...p, likedByMe: !liked, likeCount: p.likeCount + (liked ? -1 : 1) }
          : p,
      ),
    );
    try {
      if (liked) await unlikePost(post.id);
      else await likePost(post.id);
    } catch {
      setPosts((current) => current.map((p) => (p.id === post.id ? post : p)));
    }
  }

  if (loading) return <p className="muted">Loading feed…</p>;
  if (error) return <p className="error">{error}</p>;
  if (posts.length === 0) {
    return <p className="muted">No posts yet. Follow people or create your first post.</p>;
  }

  return (
    <div className="feed">
      {posts.map((post) => (
        <PostCard key={post.id} post={post} onToggleLike={handleToggleLike} />
      ))}
    </div>
  );
}
