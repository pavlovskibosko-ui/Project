import { useState } from "react";
import { Navigate } from "react-router-dom";
import { useAuth } from "../context/AuthContext";
import { useQuery } from "../hooks/useQuery";
import { api } from "../services/api";
import type { Role, User } from "../models/types";
import { Heading, Status, ErrorBox, Empty, Loading } from "../components/UI";
export function UsersPage() {
  const session = useAuth().session!,
    token = session.accessToken,
    admin = session.user.role === "Admin";
  const { data, error, loading, refresh } = useQuery(
    (s) => (admin ? api.users(token, s) : Promise.resolve([])),
    token,
  );
  const [actionError, setActionError] = useState(""),
    [busy, setBusy] = useState("");
  if (!admin) return <Navigate to="/" replace />;
  async function change(user: User, role: Role) {
    if (
      role === user.role ||
      !window.confirm(
        "Change " +
          user.email +
          " to " +
          role +
          "? Their current session will expire.",
      )
    )
      return;
    setBusy(user.id);
    setActionError("");
    try {
      await api.role(token, user.id, role);
      refresh();
    } catch (e) {
      setActionError((e as Error).message);
    } finally {
      setBusy("");
    }
  }
  return (
    <>
      <Heading
        title="Users & roles"
        description="Manage who can modify the shared device inventory."
      />
      <ErrorBox message={error || actionError} />
      <section className="panel">
        <h2>Access levels</h2>
        <div className="detail-grid">
          <div>
            <strong>Admin</strong>
            <small>Manage devices, records and user roles.</small>
          </div>
          <div>
            <strong>User</strong>
            <small>Read-only access to inventory and history.</small>
          </div>
        </div>
      </section>
      <section className="panel">
        <div className="section-head">
          <h2>Registered users</h2>
          <small>{data?.length ?? 0} accounts</small>
        </div>
        {loading && !data ? (
          <Loading />
        ) : data?.length ? (
          <div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th>Email</th>
                  <th>Role</th>
                  <th>Change access</th>
                </tr>
              </thead>
              <tbody>
                {data.map((u) => (
                  <tr key={u.id}>
                    <td>
                      {u.email}
                      {u.id === session.user.id && " (you)"}
                    </td>
                    <td>
                      <Status value={u.role} />
                    </td>
                    <td>
                      <select
                        aria-label={"Role for " + u.email}
                        disabled={u.id === session.user.id || busy === u.id}
                        value={u.role}
                        onChange={(e) => change(u, e.target.value as Role)}
                      >
                        <option>Admin</option>
                        <option>User</option>
                      </select>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        ) : (
          <Empty message="No users." />
        )}
      </section>
    </>
  );
}
