import { render, screen } from "@testing-library/react";
import { expect, test } from "vitest";
import { Status } from "./UI";
test("displays diagnostic alerts with accessible text", () => {
  render(<Status value="Failed" />);
  expect(screen.getByText("Failed")).toHaveClass("bad");
});
