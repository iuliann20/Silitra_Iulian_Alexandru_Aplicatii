import { render, screen } from "@testing-library/react";
import { CustomMessage } from "./CustomMessage";

describe("CustomMessage Component", () => {
  test("renders alert with correct message and type", () => {
    render(<CustomMessage message="Test Alert" type="error" />);

    expect(screen.getByRole("alert")).toHaveTextContent("Test Alert");
    expect(screen.getByRole("alert")).toHaveClass("MuiAlert-standardError");
  });
});
