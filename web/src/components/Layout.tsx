import { Link, NavLink, Outlet } from 'react-router-dom';
import { useAuth } from '../auth/AuthContext';

export function Layout() {
  const { user, logout } = useAuth();

  return (
    <div className="app-shell">
      <header className="topbar">
        <Link to="/" className="brand">
          SocialScale
        </Link>
        <nav>
          <NavLink to="/">Feed</NavLink>
          <NavLink to="/explore">Explore</NavLink>
          <NavLink to="/create">Create</NavLink>
          {user && <NavLink to={`/u/${user.username}`}>Profile</NavLink>}
        </nav>
        <div className="topbar-actions">
          {user && <span className="muted">@{user.username}</span>}
          <button type="button" className="ghost" onClick={logout}>
            Log out
          </button>
        </div>
      </header>
      <main className="content">
        <Outlet />
      </main>
    </div>
  );
}
