import { useState, type FormEvent } from "react";
import { Navigate, Link, useNavigate } from "react-router-dom";
import { useAuth } from "../context/AuthContext";
import { api } from "../services/api";
import { validateCredentials } from "../models/validation";
import { ErrorBox, Field } from "../components/UI";
export function AuthPage({ register = false }: { register?: boolean }) {
  const { session, setSession } = useAuth();
  const nav = useNavigate();
  const [email, setEmail] = useState(""),
    [password, setPassword] = useState(""),
    [error, setError] = useState(""),
    [busy, setBusy] = useState(false);
  if (session) return <Navigate to="/" replace />;
  async function submit(e: FormEvent) {
    e.preventDefault();
    const errors = validateCredentials(email, password, register);
    if (errors.length) {
      setError(errors.join(" "));
      return;
    }
    setBusy(true);
    setError("");
    try {
      setSession(
        await (register ? api.register : api.login)(email.trim(), password),
      );
      nav("/", { replace: true });
    } catch (e) {
      setError((e as Error).message);
    } finally {
      setBusy(false);
    }
  }
  return (
    <div className="auth-shell">
      <section className="auth-brand">
        <div className="brand auth-brand-logo">
          <span className="brand-mark">T</span>TechManager
        </div>
        <div>
          <h1>
            Know your devices.
            <br />
            Keep them up to date.
          </h1>
          <p>
            Manage hardware, software updates and diagnostic history in one
            place.
          </p>
          <div className="auth-visual">
            <div className="visual-row">
              <span className="visual-icon">▤</span>
              <span>Device inventory</span>
              <span className="visual-check">✓</span>
            </div>
            <div className="visual-row">
              <span className="visual-icon">↻</span>
              <span>Software updates</span>
              <span className="visual-check">✓</span>
            </div>
            <div className="visual-row">
              <span className="visual-icon">⌁</span>
              <span>Diagnostic records</span>
              <span className="visual-check">✓</span>
            </div>
          </div>
        </div>
        <small>TechManager · Software Design and Testing</small>
      </section>
      <main className="auth-main">
        <form className="auth-form" onSubmit={submit} noValidate>
          <h2>{register ? "Create your account" : "Welcome back"}</h2>
          <p>
            {register
              ? "Register to view the shared inventory."
              : "Sign in to manage your inventory."}
          </p>
          <ErrorBox message={error} />
          <Field label="Email address">
            <input
              type="email"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              autoComplete="email"
              placeholder="name@example.com"
            />
          </Field>
          <Field label="Password">
            <input
              type="password"
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              autoComplete={register ? "new-password" : "current-password"}
              placeholder={register ? "At least 8 characters" : "Your password"}
            />
          </Field>
          {register && (
            <small className="muted">
              Use uppercase, lowercase, a number and a symbol.
            </small>
          )}
          <button className="primary full" disabled={busy}>
            {busy ? "Please wait…" : register ? "Create account" : "Sign in"}
          </button>
          <p className="switch-link">
            {register ? "Already registered?" : "New to TechManager?"}{" "}
            <Link to={register ? "/login" : "/register"}>
              {register ? "Sign in" : "Create account"}
            </Link>
          </p>
        </form>
      </main>
    </div>
  );
}
