import {
  createContext,
  useContext,
  useEffect,
  useState,
  type ReactNode,
} from "react";
import type { Session } from "../models/types";
const storageKey = "techmanager.session";
function initialSession(): Session | null {
  try {
    const raw = sessionStorage.getItem(storageKey);
    if (!raw) return null;
    const session = JSON.parse(raw) as Session;
    return session.accessToken &&
      session.user &&
      new Date(session.expiresAtUtc).getTime() > Date.now()
      ? session
      : null;
  } catch {
    return null;
  }
}
const AuthContext = createContext<{
  session: Session | null;
  setSession: (s: Session | null) => void;
  logout: () => void;
} | null>(null);
export function AuthProvider({ children }: { children: ReactNode }) {
  const [session, setValue] = useState<Session | null>(initialSession);
  const setSession = (s: Session | null) => {
    setValue(s);
    try {
      s
        ? sessionStorage.setItem(storageKey, JSON.stringify(s))
        : sessionStorage.removeItem(storageKey);
    } catch {
      /* storage disabled */
    }
  };
  useEffect(() => {
    const expire = () => setSession(null);
    window.addEventListener("techmanager:session-expired", expire);
    const timer = session
      ? window.setTimeout(
          expire,
          Math.max(0, new Date(session.expiresAtUtc).getTime() - Date.now()),
        )
      : undefined;
    return () => {
      window.removeEventListener("techmanager:session-expired", expire);
      window.clearTimeout(timer);
    };
  }, [session]);
  return (
    <AuthContext.Provider
      value={{ session, setSession, logout: () => setSession(null) }}
    >
      {children}
    </AuthContext.Provider>
  );
}
export function useAuth() {
  const ctx = useContext(AuthContext);
  if (!ctx) throw new Error("AuthProvider required");
  return ctx;
}
