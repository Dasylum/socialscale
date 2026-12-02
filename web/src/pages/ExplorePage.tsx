import { useState, type FormEvent } from 'react';
import { Link } from 'react-router-dom';
import { searchUsers } from '../api/endpoints';
import type { UserSummary } from '../types';

export function ExplorePage() {
  const [query, setQuery] = useState('');
  const [results, setResults] = useState<UserSummary[]>([]);
  const [error, setError] = useState<string | null>(null);
  const [busy, setBusy] = useState(false);

  async function handleSearch(event: FormEvent) {
    event.preventDefault();
    setBusy(true);
    setError(null);
    try {
      setResults(await searchUsers(query));
    } catch {
      setError('Search failed.');
    } finally {
      setBusy(false);
    }
  }

  return (
    <div className="panel">
      <h2>Explore people</h2>
      <form className="search-row" onSubmit={handleSearch}>
        <input
          value={query}
          onChange={(e) => setQuery(e.target.value)}
          placeholder="Search by username"
          required
        />
        <button type="submit" disabled={busy}>
          {busy ? 'Searching…' : 'Search'}
        </button>
      </form>
      {error && <p className="error">{error}</p>}
      <ul className="user-list">
        {results.map((user) => (
          <li key={user.id}>
            <Link to={`/u/${user.username}`}>
              <strong>@{user.username}</strong> · {user.displayName}
            </Link>
          </li>
        ))}
      </ul>
    </div>
  );
}
