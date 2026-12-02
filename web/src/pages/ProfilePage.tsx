import { useEffect, useState } from 'react';
import { useParams } from 'react-router-dom';
import { followUser, getProfile, getUserPosts, unfollowUser } from '../api/endpoints';
import type { Post, UserProfile } from '../types';

export function ProfilePage() {
  const { username = '' } = useParams();
  const [profile, setProfile] = useState<UserProfile | null>(null);
  const [posts, setPosts] = useState<Post[]>([]);
  const [error, setError] = useState<string | null>(null);
  const [busy, setBusy] = useState(false);

  useEffect(() => {
    let active = true;
    (async () => {
      try {
        const [profileData, postsData] = await Promise.all([
          getProfile(username),
          getUserPosts(username),
        ]);
        if (!active) return;
        setProfile(profileData);
        setPosts(postsData.items);
      } catch {
        if (active) setError('User not found.');
      }
    })();
    return () => {
      active = false;
    };
  }, [username]);

  async function toggleFollow() {
    if (!profile || profile.isSelf) return;
    setBusy(true);
    try {
      if (profile.isFollowing) {
        await unfollowUser(profile.id);
        setProfile({
          ...profile,
          isFollowing: false,
          isFriend: false,
          followerCount: Math.max(0, profile.followerCount - 1),
        });
      } else {
        await followUser(profile.id);
        setProfile({
          ...profile,
          isFollowing: true,
          followerCount: profile.followerCount + 1,
        });
      }
    } finally {
      setBusy(false);
    }
  }

  if (error) return <p className="error">{error}</p>;
  if (!profile) return <p className="muted">Loading profile…</p>;

  return (
    <div className="panel">
      <div className="profile-header">
        <div>
          <h2>@{profile.username}</h2>
          <p>{profile.displayName}</p>
          {profile.bio && <p className="muted">{profile.bio}</p>}
          <p className="stats">
            <span>{profile.postCount} posts</span>
            <span>{profile.followerCount} followers</span>
            <span>{profile.followingCount} following</span>
            {profile.isFriend && <span className="badge">Friends</span>}
          </p>
        </div>
        {!profile.isSelf && (
          <button type="button" onClick={toggleFollow} disabled={busy}>
            {profile.isFollowing ? 'Unfollow' : 'Follow'}
          </button>
        )}
      </div>
      <div className="post-grid">
        {posts.map((post) => (
          <img key={post.id} src={post.imageUrl} alt={post.caption || 'Post'} />
        ))}
      </div>
      {posts.length === 0 && <p className="muted">No posts yet.</p>}
    </div>
  );
}
