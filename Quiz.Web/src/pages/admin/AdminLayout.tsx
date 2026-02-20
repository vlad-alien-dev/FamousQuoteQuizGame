import { Link, Outlet } from "react-router-dom";

export default function AdminLayout() {
  return (
    <div style={{ maxWidth: 1100, margin: "30px auto", fontFamily: "system-ui" }}>
      <div style={{ display: "flex", justifyContent: "space-between", alignItems: "center" }}>
        <h2>Admin</h2>
        <Link to="/">Back to Quiz</Link>
      </div>

      <div style={{ display: "flex", gap: 12, marginBottom: 16 }}>
        <Link to="/admin/users">Users</Link>
        <Link to="/admin/quotes">Quotes</Link>
        <Link to="/admin/attempts">Attempts</Link>
      </div>

      <Outlet />
    </div>
  );
}