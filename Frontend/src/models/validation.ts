import { deviceTypes, statuses, results, type DeviceInput } from "./types";
export function validateDevice(d: DeviceInput): string[] {
  const errors: string[] = [];
  if (!d.name.trim() || d.name.trim().length > 100)
    errors.push("Name is required (max 100 characters).");
  if (!deviceTypes.some((x) => x === d.deviceType))
    errors.push("Choose a device type.");
  if (!d.operatingSystem.trim() || d.operatingSystem.trim().length > 50)
    errors.push("Operating system is required (max 50 characters).");
  if (d.processor.trim().length > 100)
    errors.push("Processor must be at most 100 characters.");
  if (
    !Number.isFinite(d.ramGb) ||
    d.ramGb < 0 ||
    d.ramGb > 99999.9 ||
    Math.abs(Math.round(d.ramGb * 10) - d.ramGb * 10) > 1e-6
  )
    errors.push("Enter valid RAM with up to one decimal place.");
  if (
    !Number.isInteger(d.storageGb) ||
    d.storageGb < 0 ||
    d.storageGb > 2147483647
  )
    errors.push("Enter whole, non-negative storage GB.");
  if (!statuses.some((x) => x === d.updateStatus))
    errors.push("Choose an update status.");
  if (d.notes.trim().length > 500)
    errors.push("Notes must be at most 500 characters.");
  return errors;
}
export function validateCredentials(
  email: string,
  password: string,
  register: boolean,
): string[] {
  const errors: string[] = [];
  if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email.trim()) || email.length > 254)
    errors.push("Enter a valid email address.");
  if (!password || password.length > 128)
    errors.push("Enter a password (max 128 characters).");
  if (
    register &&
    (password.length < 8 ||
      !/[a-z]/.test(password) ||
      !/[A-Z]/.test(password) ||
      !/[0-9]/.test(password) ||
      !hasSpecial(password))
  )
    errors.push(
      "Use at least 8 characters with uppercase, lowercase, a number and a symbol.",
    );
  return errors;
}
function hasSpecial(password: string) {
  return /[^a-zA-Z0-9]/.test(password);
}
export function validateHistory(
  kind: "updates" | "diagnostics",
  deviceId: number,
  date: string,
  result: string,
  version: string,
  detail: string,
): string[] {
  const errors: string[] = [];
  if (!Number.isInteger(deviceId) || deviceId < 1)
    errors.push("Choose a device.");
  const timestamp = new Date(date).getTime();
  if (
    !date ||
    !Number.isFinite(timestamp) ||
    timestamp > Date.now() + 300000 ||
    new Date(date).getFullYear() < 1900
  )
    errors.push("Choose a valid date that is not in the future.");
  if (kind === "updates") {
    if (!version.trim() || version.trim().length > 50)
      errors.push("Version is required (max 50 characters).");
    if (!statuses.some((x) => x === result))
      errors.push("Choose an update status.");
    if (detail.trim().length > 500)
      errors.push("Description must be at most 500 characters.");
  } else {
    if (!results.some((x) => x === result))
      errors.push("Choose a diagnostic result.");
    if (detail.trim().length > 1000)
      errors.push("Details must be at most 1000 characters.");
  }
  return errors;
}
