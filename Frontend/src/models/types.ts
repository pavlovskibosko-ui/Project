export type Role = "Admin" | "User";
export interface User {
  id: string;
  email: string;
  role: Role;
}
export interface Session {
  accessToken: string;
  expiresAtUtc: string;
  user: User;
}
export const deviceTypes = ["Phone", "Laptop", "Tablet", "Other"] as const;
export const statuses = ["Updated", "Pending"] as const;
export const results = ["OK", "Warning", "Failed"] as const;
export interface DeviceInput {
  name: string;
  deviceType: string;
  operatingSystem: string;
  processor: string;
  ramGb: number;
  storageGb: number;
  updateStatus: string;
  notes: string;
}
export interface Device extends DeviceInput {
  id: number;
}
export interface Update {
  id: number;
  deviceId: number;
  deviceName: string;
  version: string;
  updateDate: string;
  status: string;
  description: string;
}
export interface Diagnostic {
  id: number;
  deviceId: number;
  deviceName: string;
  diagnosticDate: string;
  result: string;
  details: string;
}
export interface Activity {
  id: number;
  occurredAtUtc: string;
  actor: string;
  kind: string;
  subject: string;
  detail: string;
}
export interface Dashboard {
  total: number;
  updated: number;
  pending: number;
  diagnosticsWarning: number;
  diagnosticsFailed: number;
  recentActivity: Activity[];
}
