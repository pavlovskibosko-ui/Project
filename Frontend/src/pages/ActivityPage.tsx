import { useState } from "react";
import { useAuth } from "../context/AuthContext";
import { useQuery } from "../hooks/useQuery";
import { api } from "../services/api";
import {
  Heading,
  Field,
  ErrorBox,
  Empty,
  Loading,
  formatDate,
  formatKind,
} from "../components/UI";
export function ActivityPage() {
  const token = useAuth().session!.accessToken;
  const { data, error, loading, refresh } = useQuery(
    (s) => api.activity(token, s),
    token,
  );
  const [search, setSearch] = useState(""),
    [kind, setKind] = useState("");
  const rows =
    data?.filter(
      (x) =>
        (!kind || x.kind === kind) &&
        [x.actor, x.subject, x.detail].some((v) =>
          v.toLowerCase().includes(search.toLowerCase()),
        ),
    ) ?? [];
  return (
    <>
      <Heading
        title="Activity log"
        description="Review the latest 200 inventory and role changes."
        action={
          <button className="secondary" onClick={refresh}>
            Refresh
          </button>
        }
      />
      <ErrorBox message={error} />
      <section className="panel">
        <div className="filters compact">
          <Field label="Search">
            <input
              placeholder="User, device or event"
              value={search}
              onChange={(e) => setSearch(e.target.value)}
            />
          </Field>
          <Field label="Activity type">
            <select value={kind} onChange={(e) => setKind(e.target.value)}>
              <option value="">All activities</option>
              {Array.from(new Set(data?.map((x) => x.kind))).map((x) => (
                <option key={x} value={x}>
                  {formatKind(x)}
                </option>
              ))}
            </select>
          </Field>
        </div>
        {loading && !data ? (
          <Loading />
        ) : rows.length ? (
          <div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th>Time</th>
                  <th>Activity</th>
                  <th>Subject</th>
                  <th>User</th>
                  <th>Details</th>
                </tr>
              </thead>
              <tbody>
                {rows.map((x) => (
                  <tr key={x.id}>
                    <td>{formatDate(x.occurredAtUtc)}</td>
                    <td>{formatKind(x.kind)}</td>
                    <td>
                      <strong>{x.subject}</strong>
                    </td>
                    <td>{x.actor}</td>
                    <td>{x.detail}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        ) : (
          <Empty message="No matching activities." />
        )}
      </section>
    </>
  );
}
