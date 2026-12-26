import { useState, type FormEvent } from "react";
import { Link, useParams } from "react-router-dom";
import { api } from "../services/api";
import { useAuth } from "../context/AuthContext";
import { useQuery } from "../hooks/useQuery";
import {
  deviceTypes,
  statuses,
  type Device,
  type DeviceInput,
} from "../models/types";
import { validateDevice } from "../models/validation";
import {
  Heading,
  Status,
  ErrorBox,
  Field,
  Empty,
  Loading,
  formatDate,
} from "../components/UI";
const blank: DeviceInput = {
  name: "",
  deviceType: "Phone",
  operatingSystem: "",
  processor: "",
  ramGb: 0,
  storageGb: 0,
  updateStatus: "Pending",
  notes: "",
};
export function DeviceEditor({
  device,
  onSave,
  onClose,
}: {
  device: Device | null;
  onSave: () => void;
  onClose: () => void;
}) {
  const [form, setForm] = useState<DeviceInput>(
      device ? { ...device } : { ...blank },
    ),
    [ram, setRam] = useState(String(device?.ramGb ?? 0)),
    [storage, setStorage] = useState(String(device?.storageGb ?? 0)),
    [error, setError] = useState(""),
    [busy, setBusy] = useState(false);
  const token = useAuth().session!.accessToken;
  const patch = (key: keyof DeviceInput, value: string | number) =>
    setForm((x) => ({ ...x, [key]: value }));
  async function submit(e: FormEvent) {
    e.preventDefault();
    const data = {
      ...form,
      ramGb: ram.trim() ? Number(ram) : NaN,
      storageGb: storage.trim() ? Number(storage) : NaN,
    };
    const errors = validateDevice(data);
    if (errors.length) {
      setError(errors.join(" "));
      return;
    }
    setBusy(true);
    setError("");
    try {
      await api.saveDevice(token, data, device?.id);
      onSave();
    } catch (e) {
      setError((e as Error).message);
    } finally {
      setBusy(false);
    }
  }
  return (
    <section className="panel editor" aria-labelledby="device-editor-title">
      <div className="section-head">
        <h2 id="device-editor-title">
          {device ? "Edit device" : "Add device"}
        </h2>
        <button
          type="button"
          className="secondary"
          onClick={onClose}
          disabled={busy}
        >
          Close
        </button>
      </div>
      <ErrorBox message={error} />
      <form onSubmit={submit} noValidate>
        <div className="form-grid">
          <Field label="Device name">
            <input
              value={form.name}
              onChange={(e) => patch("name", e.target.value)}
              maxLength={100}
            />
          </Field>
          <Field label="Device type">
            <select
              value={form.deviceType}
              onChange={(e) => patch("deviceType", e.target.value)}
            >
              {deviceTypes.map((x) => (
                <option key={x}>{x}</option>
              ))}
            </select>
          </Field>
          <Field label="Operating system">
            <input
              value={form.operatingSystem}
              onChange={(e) => patch("operatingSystem", e.target.value)}
              maxLength={50}
            />
          </Field>
          <Field label="Processor">
            <input
              value={form.processor}
              onChange={(e) => patch("processor", e.target.value)}
              maxLength={100}
            />
          </Field>
          <Field label="RAM (GB)">
            <input
              type="number"
              min="0"
              step="0.1"
              value={ram}
              onChange={(e) => setRam(e.target.value)}
            />
          </Field>
          <Field label="Storage (GB)">
            <input
              type="number"
              min="0"
              step="1"
              value={storage}
              onChange={(e) => setStorage(e.target.value)}
            />
          </Field>
          <Field label="Update status">
            <select
              value={form.updateStatus}
              onChange={(e) => patch("updateStatus", e.target.value)}
            >
              {statuses.map((x) => (
                <option key={x}>{x}</option>
              ))}
            </select>
          </Field>
        </div>
        <Field label="Notes">
          <textarea
            value={form.notes}
            onChange={(e) => patch("notes", e.target.value)}
            rows={3}
            maxLength={500}
          />
        </Field>
        <div className="actions">
          <button className="primary" disabled={busy}>
            {busy ? "Saving…" : "Save device"}
          </button>
          <button
            type="button"
            className="secondary"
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
export function DevicesPage() {
  const { session } = useAuth();
  const token = session!.accessToken,
    admin = session!.user.role === "Admin";
  const [search, setSearch] = useState(""),
    [status, setStatus] = useState(""),
    [os, setOs] = useState(""),
    [type, setType] = useState(""),
    [sort, setSort] = useState("name"),
    [editing, setEditing] = useState<Device | null | undefined>(undefined),
    [error, setError] = useState(""),
    [deleting, setDeleting] = useState<number | null>(null);
  const query = { search, status, os, type, sort },
    {
      data,
      loading,
      error: loadError,
      refresh,
    } = useQuery(
      (s) => api.devices(token, query, s),
      token + JSON.stringify(query),
    );
  async function remove(d: Device) {
    if (
      !window.confirm(
        "Delete " + d.name + " and its linked software and diagnostic records?",
      )
    )
      return;
    setError("");
    setDeleting(d.id);
    try {
      await api.deleteDevice(token, d.id);
      refresh();
    } catch (e) {
      setError((e as Error).message);
    } finally {
      setDeleting(null);
    }
  }
  return (
    <>
      <Heading
        title="Devices"
        description="Browse and maintain hardware and operating system records."
        action={
          admin ? (
            <button className="primary" onClick={() => setEditing(null)}>
              + Add device
            </button>
          ) : undefined
        }
      />
      <ErrorBox message={loadError || error} />
      {editing !== undefined && (
        <DeviceEditor
          key={editing?.id ?? "new"}
          device={editing}
          onClose={() => setEditing(undefined)}
          onSave={() => {
            setEditing(undefined);
            refresh();
          }}
        />
      )}
      <section className="panel inventory-panel">
        <div className="filters">
          <Field label="Search">
            <input
              placeholder="Search device name"
              value={search}
              onChange={(e) => setSearch(e.target.value)}
            />
          </Field>
          <Field label="Status">
            <select value={status} onChange={(e) => setStatus(e.target.value)}>
              <option value="">All statuses</option>
              {statuses.map((x) => (
                <option key={x}>{x}</option>
              ))}
            </select>
          </Field>
          <Field label="Type">
            <select value={type} onChange={(e) => setType(e.target.value)}>
              <option value="">All types</option>
              {deviceTypes.map((x) => (
                <option key={x}>{x}</option>
              ))}
            </select>
          </Field>
          <Field label="Operating system">
            <input
              placeholder="Any OS"
              value={os}
              onChange={(e) => setOs(e.target.value)}
            />
          </Field>
          <Field label="Sort by">
            <select value={sort} onChange={(e) => setSort(e.target.value)}>
              <option value="name">Name A–Z</option>
              <option value="name-desc">Name Z–A</option>
              <option value="status">Update status</option>
              <option value="type">Device type</option>
              <option value="ram-desc">RAM (highest)</option>
            </select>
          </Field>
        </div>
        <div className="table-caption">
          <strong>{data?.length ?? 0} devices</strong>
          {loading && <small role="status">Loading…</small>}
          <button
            className="text-button"
            onClick={() => {
              setSearch("");
              setStatus("");
              setOs("");
              setType("");
              setSort("name");
            }}
          >
            Clear filters
          </button>
        </div>
        {loading && !data ? (
          <Loading />
        ) : data?.length ? (
          <div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th>Device</th>
                  <th>Operating system</th>
                  <th>RAM / Storage</th>
                  <th>Status</th>
                  <th>Actions</th>
                </tr>
              </thead>
              <tbody>
                {data.map((d) => (
                  <tr key={d.id}>
                    <td>
                      <Link className="device-name" to={"/devices/" + d.id}>
                        {d.name}
                      </Link>
                      <small>
                        {d.deviceType} ·{" "}
                        {d.processor || "Processor not recorded"}
                      </small>
                    </td>
                    <td>{d.operatingSystem}</td>
                    <td>
                      {d.ramGb} / {d.storageGb} GB
                    </td>
                    <td>
                      <Status value={d.updateStatus} />
                    </td>
                    <td>
                      <div className="row-actions">
                        <Link to={"/devices/" + d.id}>Details</Link>
                        {admin && (
                          <>
                            <button
                              className="text-button"
                              onClick={() => setEditing(d)}
                            >
                              Edit
                            </button>
                            <button
                              className="text-button danger"
                              disabled={deleting === d.id}
                              onClick={() => remove(d)}
                            >
                              Delete
                            </button>
                          </>
                        )}
                      </div>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        ) : (
          <Empty message="No devices match your filters." />
        )}
      </section>
    </>
  );
}
export function DeviceDetail() {
  const id = Number(useParams().id),
    { session } = useAuth(),
    token = session!.accessToken,
    admin = session!.user.role === "Admin";
  const { data, loading, error, refresh } = useQuery(
    (s) =>
      Promise.all([
        api.device(token, id, s),
        api.updates(token, id, s),
        api.diagnostics(token, id, s),
      ]),
    token + id,
  );
  const [editing, setEditing] = useState(false);
  if (loading && !data) return <Loading />;
  if (!data)
    return (
      <>
        <Link to="/devices">← Devices</Link>
        <ErrorBox message={error || "Device not found"} />
      </>
    );
  const [d, updates, diagnostics] = data;
  return (
    <>
      <Link className="back-link" to="/devices">
        ← All devices
      </Link>
      <Heading
        title={d.name}
        description={d.deviceType + " · " + d.operatingSystem}
        action={
          admin ? (
            <button className="primary" onClick={() => setEditing(true)}>
              Edit device
            </button>
          ) : undefined
        }
      />
      {editing && (
        <DeviceEditor
          device={d}
          onSave={() => {
            setEditing(false);
            refresh();
          }}
          onClose={() => setEditing(false)}
        />
      )}
      <ErrorBox message={error} />
      <section className="panel">
        <div className="section-head">
          <h2>Hardware & system</h2>
          <Status value={d.updateStatus} />
        </div>
        <div className="detail-grid">
          {[
            ["Processor", d.processor || "—"],
            ["RAM", d.ramGb + " GB"],
            ["Storage", d.storageGb + " GB"],
            ["Operating system", d.operatingSystem],
            ["Device type", d.deviceType],
            ["Notes", d.notes || "—"],
          ].map(([label, val]) => (
            <div key={label}>
              <small>{label}</small>
              <strong>{val}</strong>
            </div>
          ))}
        </div>
      </section>
      <section className="panel">
        <div className="section-head">
          <h2>Software history</h2>
          <Link to={"/updates?device=" + d.id}>View / record</Link>
        </div>
        {updates.length ? (
          <div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th>Version</th>
                  <th>Date</th>
                  <th>Status</th>
                  <th>Description</th>
                </tr>
              </thead>
              <tbody>
                {updates.map((x) => (
                  <tr key={x.id}>
                    <td>{x.version}</td>
                    <td>{formatDate(x.updateDate)}</td>
                    <td>
                      <Status value={x.status} />
                    </td>
                    <td>{x.description || "—"}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        ) : (
          <Empty message="No software updates recorded." />
        )}
      </section>
      <section className="panel">
        <div className="section-head">
          <h2>Diagnostic history</h2>
          <Link to={"/diagnostics?device=" + d.id}>View / record</Link>
        </div>
        {diagnostics.length ? (
          <div className="table-wrap">
            <table>
              <thead>
                <tr>
                  <th>Date</th>
                  <th>Result</th>
                  <th>Details</th>
                </tr>
              </thead>
              <tbody>
                {diagnostics.map((x) => (
                  <tr key={x.id}>
                    <td>{formatDate(x.diagnosticDate)}</td>
                    <td>
                      <Status value={x.result} />
                    </td>
                    <td>{x.details || "—"}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        ) : (
          <Empty message="No diagnostics recorded." />
        )}
      </section>
    </>
  );
}
