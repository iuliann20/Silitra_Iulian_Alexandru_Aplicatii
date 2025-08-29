import { render, screen } from "@testing-library/react";
import { BrowserRouter } from "react-router-dom";
import { PropsWithChildren } from "react";
import AppRoutes from "./AppRoutes";

type Props = PropsWithChildren & {
  isAllowed: boolean | null | undefined;
};

jest.mock("./ProtectedRoute", () => ({ isAllowed, children }: Props) => {
  return isAllowed ? children : <div>Access Denied</div>;
});

jest.mock("./data", () => ({
  routesData: [
    {
      route: "/",
      PageComponent: () => <div>Mock Component</div>,
      isAllowed: true,
    },
  ],
}));

describe("AppRoutes Component", () => {
  it("should render all routes correctly", () => {
    render(
      <BrowserRouter>
        <AppRoutes />
      </BrowserRouter>,
    );

    expect(screen.getByText("Mock Component")).toBeInTheDocument();
  });
});
