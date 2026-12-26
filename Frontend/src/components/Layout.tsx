import { NavLink, Outlet } from "react-router-dom";
import { useAuth } from "../context/AuthContext";
const links = [
  ["/", "Dashboard", "▦"],
  ["/devices", "Devices", "▤"],
  ["/updates", "Software updates", "↻"],
  ["/diagnostics", "Diagnostics", "⌁"],
  ["/activity", "Activity log", "◷"],
  ["/users", "Users & roles", "♙"],
];
export function Layout() {
  const { session, logout } = useAuth();
  const user = session!.user;
  const name = user.email.split("@")[0];
  return (
    <div className="workspace">
      <aside className="sidebar">
        <NavLink to="/" className="brand">
          <span className="brand-mark">T</span>
          <span>
            TechManager<small>Device inventory</small>
          </span>
        </NavLink>
        <nav aria-label="Main navigation">
          {links
            .filter((l) => l[0] !== "/users" || user.role === "Admin")
            .map(([path, label, icon]) => (
              <NavLink
                key={path}
                to={path}
                end={path === "/"}
                className={({ isActive }) =>
                  "nav-link" + (isActive ? " active" : "")
                }
              >
                <span aria-hidden="true">{icon}</span>
                {label}
              </NavLink>
            ))}
        </nav>
        <div className="account">
          <div className="avatar">{name.slice(0, 1).toUpperCase()}</div>
          <div className="account-info">
            <strong>{name}</strong>
            <small>{user.role}</small>
          </div>
          <button
            className="logout"
            onClick={logout}
            title="Sign out"
            aria-label="Sign out"
          >
            ↪
          </button>
        </div>
      </aside>
      <main className="main">
        <Outlet />
      </main>
    </div>
  );
}
