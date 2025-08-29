import { render, screen, fireEvent, act } from "@testing-library/react";
import { BrowserRouter } from "react-router-dom";
import { SidebarButtons } from "./SidebarButtons";

const mockedUsedNavigate = jest.fn();
jest.mock("react-router-dom", () => {
  const actual = jest.requireActual("react-router-dom");
  return {
    ...actual,
    useNavigate: () => mockedUsedNavigate,
  };
});

describe("SidebarButtons", () => {
  it("navigates on first button click", () => {
    render(
      <BrowserRouter>
        <SidebarButtons shrink={false} />
      </BrowserRouter>,
    );
    act(() => fireEvent.click(screen.getByTestId("button-0")));
    expect(mockedUsedNavigate).toHaveBeenCalled();
  });
});
