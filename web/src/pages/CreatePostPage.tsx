import { useState, type FormEvent } from 'react';
import { useNavigate } from 'react-router-dom';
import { createPost } from '../api/endpoints';

export function CreatePostPage() {
  const navigate = useNavigate();
  const [caption, setCaption] = useState('');
  const [image, setImage] = useState<File | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [busy, setBusy] = useState(false);

  async function handleSubmit(event: FormEvent) {
    event.preventDefault();
    if (!image) {
      setError('Choose an image.');
      return;
    }
    setBusy(true);
    setError(null);
    try {
      await createPost(caption, image);
      navigate('/');
    } catch {
      setError('Could not create post. Is MinIO running?');
    } finally {
      setBusy(false);
    }
  }

  return (
    <div className="panel">
      <h2>Create post</h2>
      <form className="stack" onSubmit={handleSubmit}>
        {error && <p className="error">{error}</p>}
        <label>
          Image
          <input
            type="file"
            accept="image/png,image/jpeg,image/webp,image/gif"
            onChange={(e) => setImage(e.target.files?.[0] ?? null)}
            required
          />
        </label>
        <label>
          Caption
          <textarea value={caption} onChange={(e) => setCaption(e.target.value)} rows={3} />
        </label>
        <button type="submit" disabled={busy}>
          {busy ? 'Uploading…' : 'Share'}
        </button>
      </form>
    </div>
  );
}
