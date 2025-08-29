import { render, screen } from "@testing-library/react";
import ProtectedRoute from "./ProtectedRoute";

jest.mock("../pages/unauthorized", () => () => <div>Unauthorized Page</div>);

describe("ProtectedRoute", () => {
  it("renders the children when isAllowed is true", () => {
    render(
      <ProtectedRoute isAllowed={true}>
        <div>Child Component</div>
      </ProtectedRoute>,
    );

    expect(screen.getByText("Child Component")).toBeInTheDocument();
    expect(screen.queryByText("Unauthorized Page")).not.toBeInTheDocument();
  });

  it("renders the UnauthorizedPage when isAllowed is false", async () => {
    render(<ProtectedRoute isAllowed={false} />);

    expect(await screen.findByText("Unauthorized Page")).toBeInTheDocument();
  });

  it("renders the UnauthorizedPage when isAllowed is null", async () => {
    render(<ProtectedRoute isAllowed={null} />);

    expect(await screen.findByText("Unauthorized Page")).toBeInTheDocument();
  });

  it("renders the UnauthorizedPage when isAllowed is undefined", async () => {
    render(<ProtectedRoute isAllowed={undefined} />);

    expect(await screen.findByText("Unauthorized Page")).toBeInTheDocument();
  });
});
