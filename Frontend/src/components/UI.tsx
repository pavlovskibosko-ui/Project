import { cloneElement, isValidElement, useId, type ReactNode } from "react";
export function Heading({
  title,
  description,
  action,
}: {
  title: string;
  description: string;
  action?: ReactNode;
}) {
  return (
    <header className="page-heading">
      <div>
        <h1>{title}</h1>
        <p>{description}</p>
      </div>
      {action}
    </header>
  );
}
export function Status({ value }: { value: string }) {
  const tone = ["Updated", "OK", "Admin"].includes(value)
    ? "good"
    : ["Pending", "Warning"].includes(value)
      ? "warn"
      : value === "Failed"
        ? "bad"
        : "neutral";
  return (
    <span className={"status " + tone}>
      <span className="status-dot" />
      {value}
    </span>
  );
}
export function ErrorBox({ message }: { message: string }) {
  return message ? (
    <div role="alert" className="alert">
      {message}
    </div>
  ) : null;
}
export function Loading() {
  return (
    <div className="panel empty" role="status">
      Loading…
    </div>
  );
}
export function Empty({ message }: { message: string }) {
  return <div className="empty">{message}</div>;
}
export function Field({
  label,
  children,
}: {
  label: string;
  children: ReactNode;
}) {
  const id = useId();
  return (
    <div className="field">
      <label htmlFor={id}>{label}</label>
      {isValidElement<{ id?: string }>(children)
        ? cloneElement(children, { id })
        : children}
    </div>
  );
}
export function formatDate(value: string) {
  const d = new Date(value);
  return isNaN(d.getTime())
    ? "—"
    : d.toLocaleString(undefined, { dateStyle: "medium", timeStyle: "short" });
}
export function formatKind(value: string) {
  return value.replace(/([a-z])([A-Z])/g, "$1 $2");
}
