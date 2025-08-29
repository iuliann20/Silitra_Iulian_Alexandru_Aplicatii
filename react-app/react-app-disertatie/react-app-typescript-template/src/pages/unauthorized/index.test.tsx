import { render, screen } from "@testing-library/react";
import UnauthorizedPage from ".";

describe("UnauthorizedPage", () => {
  it("render correctly", () => {
    render(<UnauthorizedPage />);
    expect(screen.getByTestId("unauthorised-page")).toBeInTheDocument();
  });
});
