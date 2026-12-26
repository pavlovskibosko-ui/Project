import { useState, type FormEvent } from "react";
import { Link, useSearchParams } from "react-router-dom";
import { useAuth } from "../context/AuthContext";
import { useQuery } from "../hooks/useQuery";
import { api } from "../services/api";
import {
  statuses,
  results,
  type Update,
  type Diagnostic,
  type Device,
} from "../models/types";
import { validateHistory } from "../models/validation";
import {
  Heading,
  Field,
  ErrorBox,
  Status,
  Empty,
  Loading,
  formatDate,
} from "../components/UI";
function nowLocal() {
  const d = new Date();
  d.setMinutes(d.getMinutes() - d.getTimezoneOffset());
  return d.toISOString().slice(0, 16);
}
function HistoryForm({
  kind,
  devices,
  selected,
  onClose,
  onSave,
}: {
  kind: "updates" | "diagnostics";
  devices: Device[];
  selected: string;
  onClose: () => void;
  onSave: () => void;
}) {
  const token = useAuth().session!.accessToken;
  const updates = kind === "updates";
  const [id, setId] = useState(selected || ""),
    [date, setDate] = useState(nowLocal),
    [version, setVersion] = useState(""),
    [result, setResult] = useState(updates ? "Updated" : "OK"),
    [detail, setDetail] = useState(""),
    [error, setError] = useState(""),
    [busy, setBusy] = useState(false);
  async function submit(e: FormEvent) {
    e.preventDefault();
    const errors = validateHistory(
      kind,
      Number(id),
      date,
      result,
      version,
      detail,
    );
    if (errors.length) {
      setError(errors.join(" "));
      return;
    }
    setError("");
    setBusy(true);
    try {
      const time = new Date(date).toISOString();
      await api.recordHistory(
        token,
        kind,
        Number(id),
        updates
          ? { version, updateDate: time, status: result, description: detail }
          : { diagnosticDate: time, result, details: detail },
      );
      onSave();
    } catch (e) {
      setError((e as Error).message);
    } finally {
      setBusy(false);
    }
  }
  return (
    <section className="panel editor">
      <div className="section-head">
        <h2>{updates ? "Record software update" : "Record diagnostic"}</h2>
        <button className="secondary" onClick={onClose} disabled={busy}>
          Close
        </button>
      </div>
      <ErrorBox message={error} />
      <form onSubmit={submit} noValidate>
        <div className="form-grid">
          <Field label="Device">
            <select value={id} onChange={(e) => setId(e.target.value)}>
              <option value="">Select a device</option>
              {devices.map((x) => (
                <option key={x.id} value={x.id}>
                  {x.name}
                </option>
              ))}
            </select>
          </Field>
          <Field label="Date and time">
            <input
              type="datetime-local"
              value={date}
              onChange={(e) => setDate(e.target.value)}
            />
          </Field>
          {updates && (
            <Field label="Version">
              <input
                value={version}
                onChange={(e) => setVersion(e.target.value)}
                maxLength={50}
              />
            </Field>
          )}
          <Field label={updates ? "Status" : "Result"}>
            <select value={result} onChange={(e) => setResult(e.target.value)}>
              {(updates ? statuses : results).map((x) => (
                <option key={x}>{x}</option>
              ))}
            </select>
          </Field>
        </div>
        <Field label={updates ? "Description" : "Details"}>
          <textarea
            rows={3}
            maxLength={updates ? 500 : 1000}
            value={detail}
            onChange={(e) => setDetail(e.target.value)}
          />
        </Field>
        <div className="actions">
          <button className="primary" disabled={busy}>
            {busy ? "Saving…" : "Save record"}
          </button>
          <button
            className="secondary"
            type="button"
            onClick={onClose}
            disabled={busy}
          >
            Cancel
          </button>
        </div>
      </form>
    </section>
  );
}
export function HistoryPage({ kind }: { kind: "updates" | "diagnostics" }) {
  const { session } = useAuth(),
    token = session!.accessToken,
    admin = session!.user.role === "Admin";
  const [params, setParams] = useSearchParams(),
    device = params.get("device") || "";
  const [filter, setFilter] = useState(""),
    [search, setSearch] = useState(""),
    [newRecord, setNewRecord] = useState(false);
  const updates = kind === "updates";
  const devices = useQuery((s) => api.devices(token, {}, s), token);
  const q = useQuery<Update[] | Diagnostic[]>(
    (s) =>
      updates
        ? api.updates(token, device ? Number(device) : undefined, s)
        : api.diagnostics(token, device ? Number(device) : undefined, s),
    token + kind + device,
  );
  const rows =
    q.data?.filter(
      (x) =>
        (!filter || ("status" in x ? x.status : x.result) === filter) &&
        [x.deviceName, "version" in x ? x.version : x.details].some((t) =>
          t.toLowerCase().includes(search.toLowerCase()),
        ),
    ) ?? [];
  return (
    <>
      <Heading
        title={updates ? "Software updates" : "Diagnostics"}
        description={
          updates
            ? "Track installed versions and pending software updates."
            : "Review manual device inspections and recorded results."
        }
        action={
          admin ? (
            <button
              className="primary"
              onClick={() => setNewRecord(true)}
              disabled={!devices.data?.length}
            >
              + Record {updates ? "update" : "diagnostic"}
            </button>
          ) : undefined
        }
      />
      <ErrorBox message={q.error || devices.error} />
      {newRecord && devices.data && (
        <HistoryForm
          kind={kind}
          devices={devices.data}
          selected={device}
          onClose={() => setNewRecord(false)}
          onSave={() => {
            setNewRecord(false);
            q.refresh();
            devices.refresh();
          }}
        />
      )}
      <section className="panel">
        <div className="filters compact">
          <Field label="Device">
            <select
              value={device}
              onChange={(e) =>
                setParams(e.target.value ? { device: e.target.value } : {})
              }
            >
              <option value="">All devices</option>
              {devices.data?.map((d) => (
                <option key={d.id} value={d.id}>
                  {d.name}
                </option>
              ))}
            </select>
          </Field>
          <Field label={updates ? "Status" : "Result"}>
            <select value={filter} onChange={(e) => setFilter(e.target.value)}>
              <option value="">All</option>
              {(updates ? statuses : results).map((x) => (
                <option key={x}>{x}</option>
              ))}
            </select>
          </Field>
          <Field label="Search">
            <input
              placeholder="Search records"
              value={search}
              onChange={(e) => setSearch(e.target.value)}
            />
          </Field>
        </div>
        {q.loading && !q.data ? (
          <Loading />
        ) : rows.length ? (
          <div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th>Device</th>
                  {updates && <th>Version</th>}
                  <th>Date</th>
                  <th>{updates ? "Status" : "Result"}</th>
                  <th>{updates ? "Description" : "Details"}</th>
                </tr>
              </thead>
              <tbody>
                {rows.map((x) => (
                  <tr key={x.id}>
                    <td>
                      <Link to={"/devices/" + x.deviceId}>{x.deviceName}</Link>
                    </td>
                    {updates && <td>{"version" in x ? x.version : "—"}</td>}
                    <td>
                      {formatDate(
                        "updateDate" in x ? x.updateDate : x.diagnosticDate,
                      )}
                    </td>
                    <td>
                      <Status value={"status" in x ? x.status : x.result} />
                    </td>
                    <td>
                      {("description" in x ? x.description : x.details) || "—"}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        ) : (
          <Empty message="No matching records." />
        )}
      </section>
    </>
  );
}
