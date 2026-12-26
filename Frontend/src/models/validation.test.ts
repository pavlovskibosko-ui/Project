import { describe, it, expect } from "vitest";
import {
  validateCredentials,
  validateDevice,
  validateHistory,
} from "./validation";
import type { DeviceInput } from "./types";
const valid: DeviceInput = {
  name: "Galaxy",
  deviceType: "Phone",
  operatingSystem: "Android",
  processor: "Snapdragon",
  ramGb: 6,
  storageGb: 128,
  updateStatus: "Updated",
  notes: "",
};
describe("device validation", () => {
  it("accepts original inventory shape", () =>
    expect(validateDevice(valid)).toEqual([]));
  it("rejects blank name, negative RAM and status", () =>
    expect(
      validateDevice({
        ...valid,
        name: " ",
        ramGb: -1,
        updateStatus: "Invalid",
      }),
    ).toHaveLength(3));
  it("rejects fractional storage", () =>
    expect(validateDevice({ ...valid, storageGb: 1.5 })).toHaveLength(1));
});
describe("account and history validation", () => {
  it("requires strong registration credentials", () =>
    expect(validateCredentials("not-an-email", "weak", true)).toHaveLength(2));
  it("rejects future diagnostics", () =>
    expect(
      validateHistory(
        "diagnostics",
        1,
        new Date(Date.now() + 3600000).toISOString(),
        "OK",
        "",
        "",
      ),
    ).toHaveLength(1));
  it("requires update version", () =>
    expect(
      validateHistory(
        "updates",
        1,
        new Date(Date.now() - 60000).toISOString(),
        "Updated",
        "",
        "",
      ),
    ).toHaveLength(1));
});
