import React from "react";
import { createRoot } from "react-dom/client";
import {
  BrowserRouter,
  Navigate,
  Route,
  Routes,
  Outlet,
} from "react-router-dom";
import { AuthProvider, useAuth } from "./context/AuthContext";
import { Layout } from "./components/Layout";
import { AuthPage } from "./pages/AuthPage";
import { DashboardPage } from "./pages/DashboardPage";
import { DevicesPage, DeviceDetail } from "./pages/DevicesPage";
import { HistoryPage } from "./pages/HistoryPage";
import { ActivityPage } from "./pages/ActivityPage";
import { UsersPage } from "./pages/UsersPage";
import "./styles.css";
function Protected() {
  return useAuth().session ? <Outlet /> : <Navigate to="/login" replace />;
}
function App() {
  return (
    <BrowserRouter>
      <AuthProvider>
        <Routes>
          <Route path="/login" element={<AuthPage key="login" />} />
          <Route
            path="/register"
            element={<AuthPage register key="register" />}
          />
          <Route element={<Protected />}>
            <Route element={<Layout />}>
              <Route index element={<DashboardPage />} />
              <Route path="devices" element={<DevicesPage />} />
              <Route path="devices/:id" element={<DeviceDetail />} />
              <Route
                path="updates"
                element={<HistoryPage key="updates" kind="updates" />}
              />
              <Route
                path="diagnostics"
                element={<HistoryPage key="diagnostics" kind="diagnostics" />}
              />
              <Route path="activity" element={<ActivityPage />} />
              <Route path="users" element={<UsersPage />} />
            </Route>
          </Route>
          <Route path="*" element={<Navigate to="/" replace />} />
        </Routes>
      </AuthProvider>
    </BrowserRouter>
  );
}
createRoot(document.getElementById("root")!).render(
  <React.StrictMode>
    <App />
  </React.StrictMode>,
);
