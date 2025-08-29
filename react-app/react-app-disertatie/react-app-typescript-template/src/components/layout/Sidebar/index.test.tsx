import { render, screen } from "@testing-library/react";
import Sidebar from ".";
import { BrowserRouter } from "react-router-dom";

describe("Sidebar", () => {
  it("render correctly", () => {
    render(
      <BrowserRouter>
        <Sidebar />
      </BrowserRouter>,
    );
    expect(screen.getByTestId("sidebar")).toBeInTheDocument();
  });
});
