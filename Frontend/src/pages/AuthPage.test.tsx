import { render, screen } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { MemoryRouter } from "react-router-dom";
import { AuthProvider } from "../context/AuthContext";
import { AuthPage } from "./AuthPage";
import { test, expect, vi, afterEach } from "vitest";
import { api } from "../services/api";
afterEach(() => {
  vi.restoreAllMocks();
  sessionStorage.clear();
});
test("blocks invalid registration before calling API", async () => {
  const register = vi.spyOn(api, "register");
  render(
    <MemoryRouter>
      <AuthProvider>
        <AuthPage register />
      </AuthProvider>
    </MemoryRouter>,
  );
  await userEvent.type(screen.getByLabelText("Email address"), "bad-email");
  await userEvent.type(screen.getByLabelText("Password"), "weak");
  await userEvent.click(screen.getByRole("button", { name: "Create account" }));
  expect(await screen.findByRole("alert")).toHaveTextContent(
    "Enter a valid email",
  );
  expect(register).not.toHaveBeenCalled();
});
