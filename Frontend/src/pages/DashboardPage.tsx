import { Link } from "react-router-dom";
import { useAuth } from "../context/AuthContext";
import { useQuery } from "../hooks/useQuery";
import { api } from "../services/api";
import {
  Heading,
  ErrorBox,
  Empty,
  Loading,
  formatDate,
  formatKind,
} from "../components/UI";
export function DashboardPage() {
  const token = useAuth().session!.accessToken;
  const { data, error, loading, refresh } = useQuery(
    (s) => api.dashboard(token, s),
    token,
  );
  const stats = data
    ? [
        ["Total devices", data.total, "All devices", "▤"],
        ["Up to date", data.updated, "Software current", "✓"],
        ["Pending updates", data.pending, "Action needed", "↻"],
        [
          "Diagnostic alerts",
          data.diagnosticsWarning + data.diagnosticsFailed,
          "Latest result per device",
          "⌁",
        ],
      ]
    : [];
  return (
    <>
      <Heading
        title="Dashboard"
        description="Monitor your inventory, update status and recent activity."
        action={
          <Link className="primary" to="/devices">
            View devices
          </Link>
        }
      />
      <ErrorBox message={error} />
      {loading && !data ? (
        <Loading />
      ) : data ? (
        <>
          <div className="stat-grid">
            {stats.map(([label, value, desc, icon]) => (
              <article className="stat-card" key={label}>
                <div className="stat-top">
                  <span>{label}</span>
                  <span className="stat-icon" aria-hidden="true">
                    {icon}
                  </span>
                </div>
                <strong>{value}</strong>
                <small>{desc}</small>
              </article>
            ))}
          </div>
          <div className="dash-grid">
            <section className="panel update-overview">
              <h2>Update overview</h2>
              <p className="muted">Current software status</p>
              <div className="progress-track">
                <div
                  style={{
                    width:
                      (data.total ? (data.updated / data.total) * 100 : 0) +
                      "%",
                  }}
                />
              </div>
              <div className="split">
                <span>
                  <i className="legend updated" />
                  Updated
                </span>
                <b>{data.updated}</b>
              </div>
              <div className="split">
                <span>
                  <i className="legend pending" />
                  Pending
                </span>
                <b>{data.pending}</b>
              </div>
              <div className="split border-top">
                <span>Warnings / failed diagnostics</span>
                <b>
                  {data.diagnosticsWarning} / {data.diagnosticsFailed}
                </b>
              </div>
            </section>
            <section className="panel">
              <div className="section-head">
                <h2>Recent activity</h2>
                <Link to="/activity">View all</Link>
              </div>
              {data.recentActivity.length ? (
                data.recentActivity.map((a) => (
                  <div className="activity-line" key={a.id}>
                    <span className="activity-icon">◷</span>
                    <div>
                      <strong>{a.subject}</strong>
                      <small>
                        {formatKind(a.kind)} · {a.actor}
                      </small>
                    </div>
                    <small>{formatDate(a.occurredAtUtc)}</small>
                  </div>
                ))
              ) : (
                <Empty message="No activity recorded yet." />
              )}
            </section>
          </div>
        </>
      ) : error ? (
        <button onClick={refresh}>Retry</button>
      ) : null}
    </>
  );
}
