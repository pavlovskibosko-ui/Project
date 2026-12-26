import type {
  Activity,
  Dashboard,
  Device,
  DeviceInput,
  Diagnostic,
  Session,
  Update,
  User,
  Role,
} from "../models/types";
export class ApiError extends Error {
  constructor(
    public status: number,
    message: string,
  ) {
    super(message);
    this.name = "ApiError";
  }
}
const base = import.meta.env.VITE_API_BASE || "/api";
async function request<T>(
  path: string,
  token?: string,
  method = "GET",
  body?: unknown,
  signal?: AbortSignal,
): Promise<T> {
  let response: Response;
  try {
    response = await fetch(base + path, {
      method,
      signal,
      headers: {
        Accept: "application/json",
        ...(body !== undefined ? { "Content-Type": "application/json" } : {}),
        ...(token ? { Authorization: "Bearer " + token } : {}),
      },
      body: body !== undefined ? JSON.stringify(body) : undefined,
    });
  } catch (e) {
    if (signal?.aborted) throw e;
    throw new ApiError(
      0,
      "Cannot reach TechManager API. Check that the backend is running.",
    );
  }
  if (!response.ok) {
    const problem = await response.json().catch(() => null);
    const errors = problem?.errors;
    const details = Array.isArray(errors)
      ? errors.join(" ")
      : errors && typeof errors === "object"
        ? Object.values(errors).flat().join(" ")
        : problem?.detail;
    if (response.status === 401 && token)
      window.dispatchEvent(new Event("techmanager:session-expired"));
    throw new ApiError(
      response.status,
      details ||
        problem?.title ||
        (response.status === 403
          ? "You do not have permission to perform this action."
          : "Request failed."),
    );
  }
  if (response.status === 204) return undefined as T;
  return response.json() as Promise<T>;
}
export const api = {
  login: (email: string, password: string) =>
    request<Session>("/auth/login", undefined, "POST", { email, password }),
  register: (email: string, password: string) =>
    request<Session>("/auth/register", undefined, "POST", { email, password }),
  dashboard: (t: string, s?: AbortSignal) =>
    request<Dashboard>("/dashboard", t, "GET", undefined, s),
  devices: (t: string, q: Record<string, string> = {}, s?: AbortSignal) =>
    request<Device[]>(
      "/devices?" + new URLSearchParams(q),
      t,
      "GET",
      undefined,
      s,
    ),
  device: (t: string, id: number, s?: AbortSignal) =>
    request<Device>("/devices/" + id, t, "GET", undefined, s),
  saveDevice: (t: string, d: DeviceInput, id?: number) =>
    request<Device>(
      "/devices" + (id ? "/" + id : ""),
      t,
      id ? "PUT" : "POST",
      d,
    ),
  deleteDevice: (t: string, id: number) =>
    request<void>("/devices/" + id, t, "DELETE"),
  updates: (t: string, id?: number, s?: AbortSignal) =>
    request<Update[]>(
      "/updates" + (id ? "?deviceId=" + id : ""),
      t,
      "GET",
      undefined,
      s,
    ),
  diagnostics: (t: string, id?: number, s?: AbortSignal) =>
    request<Diagnostic[]>(
      "/diagnostics" + (id ? "?deviceId=" + id : ""),
      t,
      "GET",
      undefined,
      s,
    ),
  recordHistory: (
    t: string,
    kind: "updates" | "diagnostics",
    id: number,
    data: unknown,
  ) =>
    request<Update | Diagnostic>(
      "/devices/" + id + "/" + kind,
      t,
      "POST",
      data,
    ),
  activity: (t: string, s?: AbortSignal) =>
    request<Activity[]>("/activity?limit=200", t, "GET", undefined, s),
  users: (t: string, s?: AbortSignal) =>
    request<User[]>("/users", t, "GET", undefined, s),
  role: (t: string, id: string, role: Role) =>
    request<User>("/users/" + encodeURIComponent(id) + "/role", t, "PUT", {
      role,
    }),
};
